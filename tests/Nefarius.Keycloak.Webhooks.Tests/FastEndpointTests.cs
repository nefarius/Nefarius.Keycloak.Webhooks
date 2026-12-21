using System.Net;
using System.Security.Cryptography;
using System.Text;

using FastEndpoints;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

using Nefarius.Keycloak.Webhooks.Authentication;
using Nefarius.Keycloak.Webhooks.FastEndpoints;

namespace Nefarius.Keycloak.Webhooks.Tests;

public sealed class FastEndpointTests
{
    private const string Batch = """[ {"type":"access.LOGIN"}, {"type":"billing.invoice-issued"} ]""";
    private const string ChangedBatch = """[ {"type":"access.LOGIN"}, {"type":"billing.invoice-paid"} ]""";

    [Theory]
    [InlineData(Batch, true, HttpStatusCode.OK)]
    [InlineData(ChangedBatch, true, HttpStatusCode.Unauthorized)]
    [InlineData(Batch, false, HttpStatusCode.BadRequest)]
    public async Task EndpointChecksFullBatchHmacAndBatchPolicy(string body, bool allowBatch, HttpStatusCode status)
    {
        await using WebApplication app = await CreateApplicationAsync(
            configure: options => options.AllowBatchedPayloads = allowBatch);
        using HttpClient client = app.GetTestClient();
        byte[] digest = HMACSHA256.HashData("secret"u8, Encoding.UTF8.GetBytes(Batch));
        using HttpRequestMessage request = CreateRequest(body, Convert.ToHexStringLower(digest));
        using HttpResponseMessage response = await client.SendAsync(request);
        Assert.Equal(status, response.StatusCode);
    }

    [Theory]
    [InlineData(Batch, HttpStatusCode.OK)]
    [InlineData(ChangedBatch, HttpStatusCode.Unauthorized)]
    public async Task EndpointChecksBearerTokenAgainstFullBatch(string body, HttpStatusCode status)
    {
        var (token, jwt, handler) = WebhookCompatibilityTests.CreateBearerDelivery(Encoding.UTF8.GetBytes(Batch));
        using HttpClient jwksClient = new(handler);
        await using WebApplication app = await CreateApplicationAsync(configure: options =>
        {
            options.AuthenticationMode = KeycloakWebhookAuthenticationMode.Bearer;
            options.Jwt = jwt;
        }, jwksClient: jwksClient);
        using HttpClient client = app.GetTestClient();
        using HttpRequestMessage request = CreateRequest(body);
        request.Headers.Authorization = new("Bearer", token);
        using HttpResponseMessage response = await client.SendAsync(request);
        Assert.Equal(status, response.StatusCode);
    }

    [Theory]
    [InlineData("Secret", HttpStatusCode.OK)]
    [InlineData(null, HttpStatusCode.Unauthorized)]
    [InlineData("secret", HttpStatusCode.Unauthorized)]
    public async Task EndpointRequiresAllConfiguredHeaders(string? key, HttpStatusCode status)
    {
        await using WebApplication app = await CreateApplicationAsync(configure: options =>
        {
            options.AuthenticationMode = KeycloakWebhookAuthenticationMode.Headers;
            options.ExpectedHeaders["X-Tenant"] = "acme";
            options.ExpectedHeaders["X-Key"] = "Secret";
        });
        using HttpClient client = app.GetTestClient();
        using HttpRequestMessage request = CreateRequest("""{"type":"access.LOGIN"}""");
        request.Headers.Add("X-Tenant", "acme");
        if (key is not null)
        {
            request.Headers.Add("x-key", key);
        }

        using HttpResponseMessage response = await client.SendAsync(request);
        Assert.Equal(status, response.StatusCode);
    }

    [Fact]
    public async Task EndpointRejectsBadSignatureAndAcknowledgesValidPayload()
    {
        const string Body = """{"uid":"delivery","type":"billing.invoice-issued","details":{"id":"42"}}""";
        await using WebApplication app = await CreateApplicationAsync();
        HttpClient client = app.GetTestClient();

        using HttpRequestMessage badRequest = CreateRequest(Body, "invalid");
        using HttpResponseMessage badResponse = await client.SendAsync(badRequest);
        Assert.Equal(HttpStatusCode.Unauthorized, badResponse.StatusCode);

        string signature;
        using (HMACSHA256 hmac = new(Encoding.UTF8.GetBytes("secret")))
        {
            signature = Convert.ToHexString(hmac.ComputeHash(Encoding.UTF8.GetBytes(Body))).ToLowerInvariant();
        }

        using HttpRequestMessage validRequest = CreateRequest(Body, signature);
        using HttpResponseMessage validResponse = await client.SendAsync(validRequest);
        Assert.Equal(HttpStatusCode.OK, validResponse.StatusCode);
    }

    [Fact]
    public async Task EndpointRejectsMalformedPayloadWithoutAcknowledgingIt()
    {
        const string Body = "{";
        await using WebApplication app = await CreateApplicationAsync();
        HttpClient client = app.GetTestClient();
        string signature;
        using (HMACSHA256 hmac = new(Encoding.UTF8.GetBytes("secret")))
        {
            signature = Convert.ToHexString(hmac.ComputeHash(Encoding.UTF8.GetBytes(Body))).ToLowerInvariant();
        }

        using HttpRequestMessage request = CreateRequest(Body, signature);
        using HttpResponseMessage response = await client.SendAsync(request);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task EndpointRejectsOversizedChunkedPayloadDuringStreaming()
    {
        await using WebApplication app = await CreateApplicationAsync(maxRequestBodySize: 16);
        HttpClient client = app.GetTestClient();
        using HttpRequestMessage request = new(HttpMethod.Post, "/api/webhooks/one")
        {
            Content = new UnknownLengthContent(new byte[32])
        };

        using HttpResponseMessage response = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.RequestEntityTooLarge, response.StatusCode);
    }

    [Fact]
    public void InvalidBearerConfigurationFailsAtStartup()
    {
        WebApplicationBuilder builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Services.AddKeycloakWebhooks(options =>
        {
            options.AuthenticationMode = KeycloakWebhookAuthenticationMode.Bearer;
            options.Jwt.Issuer = "not-an-absolute-uri";
            options.Jwt.Audience = "receiver";
        });
        builder.Services.AddFastEndpoints(options =>
            options.Assemblies = new[] { typeof(KeycloakWebhookEndpoint).Assembly });
        using WebApplication app = builder.Build();
        Assert.Throws<OptionsValidationException>(() => app.UseFastEndpoints());
    }

    private static HttpRequestMessage CreateRequest(string body, string? signature = null)
    {
        HttpRequestMessage request = new(HttpMethod.Post, "/api/webhooks/one")
        {
            Content = new StringContent(body, Encoding.UTF8, "application/json")
        };
        if (signature is not null)
        {
            request.Headers.Add("X-Keycloak-Signature", signature);
        }

        return request;
    }

    private static async Task<WebApplication> CreateApplicationAsync(
        long maxRequestBodySize = 1024 * 1024,
        Action<KeycloakWebhookOptions>? configure = null,
        HttpClient? jwksClient = null)
    {
        WebApplicationBuilder builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Services.AddKeycloakWebhooks(options =>
        {
            options.AuthenticationMode = KeycloakWebhookAuthenticationMode.HmacSha256;
            options.HmacSecret = "secret";
            options.MaxRequestBodySize = maxRequestBodySize;
            configure?.Invoke(options);
        });
        if (jwksClient is not null)
        {
            builder.Services.AddSingleton(new KeycloakWebhookAuthenticator(jwksClient));
        }

        builder.Services.AddFastEndpoints(options =>
            options.Assemblies = new[] { typeof(KeycloakWebhookEndpoint).Assembly });
        WebApplication app = builder.Build();
        app.UseFastEndpoints();
        await app.StartAsync();
        return app;
    }

    private sealed class UnknownLengthContent(byte[] content) : HttpContent
    {
        protected override async Task SerializeToStreamAsync(
            Stream stream,
            TransportContext? context)
        {
            await stream.WriteAsync(content.AsMemory(0, content.Length / 2));
            await stream.WriteAsync(content.AsMemory(content.Length / 2));
        }

        protected override bool TryComputeLength(out long length)
        {
            length = 0;
            return false;
        }
    }
}