using System.Net;
using System.Text;
using System.Text.Json;

using Nefarius.Keycloak.Webhooks.Client;
using Nefarius.Keycloak.Webhooks.Client.Models;

namespace Nefarius.Keycloak.Webhooks.Tests;

public sealed class ClientTests
{
    [Fact]
    public async Task ClientCoversEveryUpstreamRouteAndPreservesBasePath()
    {
        RoutingHandler handler = new();
        using HttpClient http = new(handler)
        {
            BaseAddress = new Uri("https://id.example/auth/")
        };
        KeycloakWebhooksClient client = new(http);
        WebhookSubscription webhook = new()
        {
            Enabled = true,
            Url = "https://receiver.example/hook",
            AuthType = WebhookAuthenticationTypes.Hmac,
            Secret = "secret",
            EventTypes = new HashSet<string> { "*" }
        };

        await client.GetWebhooksAsync("realm name", new PaginationOptions { First = 1, Max = 10 });
        await client.GetPayloadFormatsAsync("realm name");
        Assert.Equal(2, await client.CountWebhooksAsync("realm name", "needle"));
        await client.CreateWebhookAsync("realm name", webhook);
        await client.GetWebhookAsync("realm name", "hook/id");
        await client.UpdateWebhookAsync("realm name", "hook/id", webhook);
        await client.DeleteWebhookAsync("realm name", "hook/id");
        await client.GetWebhookSecretAsync("realm name", "hook/id");
        await client.GetWebhookSendsAsync("realm name", "hook/id", new PaginationOptions { Max = 5 });
        await client.GetWebhookSendAsync("realm name", "hook/id", "send/id");
        await client.ResendWebhookAsync("realm name", "hook/id", "send/id");
        await client.GetPayloadBySourceEventAsync("realm name", KeycloakEventSource.Admin, "event/id");
        await client.GetWebhookSendsBySourceEventAsync("realm name", KeycloakEventSource.User, "event/id");
        await client.PublishCustomEventAsync(
            "realm name",
            new CustomWebhookEvent
            {
                Type = "billing.invoice-issued",
                Uid = "custom-event",
                Details = new Dictionary<string, string> { ["id"] = "42" }
            });

        Assert.Equal(14, handler.Requests.Count);
        string[] expectedRequests =
        {
            "GET /auth/realms/realm%20name/webhooks?first=1&max=10",
            "GET /auth/realms/realm%20name/webhooks/formats",
            "GET /auth/realms/realm%20name/webhooks/count?search=needle",
            "POST /auth/realms/realm%20name/webhooks",
            "GET /auth/realms/realm%20name/webhooks/hook%2Fid",
            "PUT /auth/realms/realm%20name/webhooks/hook%2Fid",
            "DELETE /auth/realms/realm%20name/webhooks/hook%2Fid",
            "GET /auth/realms/realm%20name/webhooks/hook%2Fid/secret",
            "GET /auth/realms/realm%20name/webhooks/hook%2Fid/sends?max=5",
            "GET /auth/realms/realm%20name/webhooks/hook%2Fid/sends/send%2Fid",
            "POST /auth/realms/realm%20name/webhooks/hook%2Fid/sends/send%2Fid/resend",
            "GET /auth/realms/realm%20name/webhooks/payload/admin/event%2Fid",
            "GET /auth/realms/realm%20name/webhooks/sends/user/event%2Fid",
            "POST /auth/realms/realm%20name/events"
        };
        string[] actualRequests = handler.Requests
            .Select(request => $"{request.Method.Method} {request.Uri.PathAndQuery}")
            .ToArray();
        Assert.Equal(expectedRequests.Order(), actualRequests.Order());

        RecordedRequest customEventRequest = Assert.Single(
            handler.Requests,
            request => request.Method == HttpMethod.Post &&
                       request.Uri.AbsolutePath.EndsWith("/events", StringComparison.Ordinal));
        Assert.Contains("\"type\":\"billing.invoice-issued\"", customEventRequest.Body);
        Assert.Contains("\"uid\":\"custom-event\"", customEventRequest.Body);
        Assert.DoesNotContain("\"id\":\"custom-event\"", customEventRequest.Body);
    }

    [Fact]
    public async Task PayloadFormatDiscoveryPreservesPropertyMetadataAndNullableLimits()
    {
        RoutingHandler handler = new()
        {
            Formats = """
                [
                  {
                    "id":"default", "helpText":"Native JSON", "maxBatchSize":100, "maxBatchBytes":65536,
                    "properties":[
                      {
                        "name":"mode", "label":"Mode", "helpText":"Select a mode", "type":"List",
                        "defaultValue":"a", "options":["a","b"], "required":true, "readOnly":true
                      },
                      {"name":"token", "secret":true},
                      {"name":"enabled", "defaultValue":false}
                    ]
                  },
                  {"id":"custom", "properties":[], "maxBatchSize":null}
                ]
                """
        };
        using HttpClient http = new(handler) { BaseAddress = new Uri("https://id.example/") };
        KeycloakWebhooksClient client = new(http);

        IReadOnlyList<WebhookPayloadFormat> formats = await client.GetPayloadFormatsAsync("acme");

        Assert.Equal(2, formats.Count);
        WebhookPayloadFormat format = formats[0];
        Assert.Equal(WebhookPayloadFormats.Default, format.Id);
        Assert.Equal("Native JSON", format.HelpText);
        Assert.Equal(100, format.MaxBatchSize);
        Assert.Equal(65536, format.MaxBatchBytes);
        Assert.NotNull(format.Properties);
        WebhookConfigProperty mode = format.Properties[0];
        Assert.Equal("mode", mode.Name);
        Assert.Equal("Mode", mode.Label);
        Assert.Equal("Select a mode", mode.HelpText);
        Assert.Equal("List", mode.Type);
        Assert.Equal("a", mode.DefaultValue?.GetString());
        Assert.Equal(new[] { "a", "b" }, mode.Options);
        Assert.True(mode.Required);
        Assert.True(mode.ReadOnly);
        Assert.True(format.Properties[1].Secret);
        Assert.False(format.Properties[2].DefaultValue?.GetBoolean());
        Assert.Equal("custom", formats[1].Id);
        Assert.Null(formats[1].MaxBatchSize);
        Assert.Null(formats[1].MaxBatchBytes);
    }

    [Fact]
    public async Task CustomOptionsKeepKeycloakTimestampsWithoutMutatingCallerOptions()
    {
        RoutingHandler handler = new() { Subscription = """{"createdAt":1234}""" };
        using HttpClient http = new(handler) { BaseAddress = new Uri("https://id.example/") };
        JsonSerializerOptions options = new(JsonSerializerDefaults.Web);
        options.MakeReadOnly(populateMissingResolver: true);
        KeycloakWebhooksClient client = new(http, options);

        Assert.Equal(DateTimeOffset.FromUnixTimeMilliseconds(1234),
            (await client.GetWebhookAsync("acme", "hook")).CreatedAt);
        Assert.Equal(DateTimeOffset.FromUnixTimeMilliseconds(5678),
            (await client.GetWebhookSendAsync("acme", "hook", "send")).SentAt);
        Assert.Empty(options.Converters);
    }

    [Fact]
    public async Task CallerTimestampConverterTakesPrecedence()
    {
        RoutingHandler handler = new() { Subscription = """{"createdAt":1234}""" };
        using HttpClient http = new(handler) { BaseAddress = new Uri("https://id.example/") };
        JsonSerializerOptions options = new(JsonSerializerDefaults.Web);
        options.Converters.Add(new UnixSecondsConverter());
        KeycloakWebhooksClient client = new(http, options);

        Assert.Equal(DateTimeOffset.FromUnixTimeSeconds(1234),
            (await client.GetWebhookAsync("acme", "hook")).CreatedAt);
        Assert.Single(options.Converters);
    }

    private sealed class UnixSecondsConverter : System.Text.Json.Serialization.JsonConverter<DateTimeOffset>
    {
        public override DateTimeOffset Read(ref Utf8JsonReader reader, Type type, JsonSerializerOptions options)
            => DateTimeOffset.FromUnixTimeSeconds(reader.GetInt64());

        public override void Write(Utf8JsonWriter writer, DateTimeOffset value, JsonSerializerOptions options)
            => writer.WriteNumberValue(value.ToUnixTimeSeconds());
    }

    [Fact]
    public async Task SubscriptionUpdateRoundTripsPayloadFormatAndMaskedConfiguration()
    {
        RoutingHandler handler = new()
        {
            Subscription = """
                {
                  "createdAt":1797868285360,
                  "payloadFormat":"default",
                  "config":{
                    "batch.enabled":"true", "batch.maxEvents":"20", "batch.maxBytes":"65536",
                    "batch.maxWaitMs":"500", "batch.maxQueued":"100", "header.X-Tenant":"acme",
                    "oauth2.tokenUrl":"https://id.example/token", "oauth2.clientId":"receiver",
                    "oauth2.clientSecret":"**********", "oauth2.scope":"write"
                  }
                }
                """
        };
        using HttpClient http = new(handler) { BaseAddress = new Uri("https://id.example/") };
        KeycloakWebhooksClient client = new(http);

        WebhookSubscription subscription = await client.GetWebhookAsync("acme", "hook");
        Assert.Equal(DateTimeOffset.FromUnixTimeMilliseconds(1797868285360), subscription.CreatedAt);
        Assert.Equal(WebhookPayloadFormats.Default, subscription.PayloadFormat);
        Assert.NotNull(subscription.Config);
        Assert.Equal("true", subscription.Config[WebhookConfigKeys.BatchEnabled]);
        Assert.Equal("acme", subscription.Config[WebhookConfigKeys.HeaderPrefix + "X-Tenant"]);
        Assert.Equal(WebhookConfigKeys.SecretMask, subscription.Config[WebhookConfigKeys.OAuth2ClientSecret]);

        await client.UpdateWebhookAsync("acme", "hook", subscription);

        RecordedRequest update = Assert.Single(handler.Requests, request => request.Method == HttpMethod.Put);
        using JsonDocument sent = JsonDocument.Parse(update.Body!);
        using JsonDocument received = JsonDocument.Parse(handler.Subscription);
        Assert.Equal("default", sent.RootElement.GetProperty("payloadFormat").GetString());
        Assert.Equal(1797868285360, sent.RootElement.GetProperty("createdAt").GetInt64());
        Assert.True(JsonElement.DeepEquals(received.RootElement.GetProperty("config"), sent.RootElement.GetProperty("config")));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public async Task UpdateDistinguishesUnchangedFormatFromReset(string? payloadFormat)
    {
        RoutingHandler handler = new();
        using HttpClient http = new(handler) { BaseAddress = new Uri("https://id.example/") };
        KeycloakWebhooksClient client = new(http);

        await client.UpdateWebhookAsync("acme", "hook", new WebhookSubscription { PayloadFormat = payloadFormat });

        using JsonDocument sent = JsonDocument.Parse(Assert.Single(handler.Requests).Body!);
        bool present = sent.RootElement.TryGetProperty("payloadFormat", out JsonElement value);
        Assert.Equal(payloadFormat is not null, present);
        if (present)
        {
            Assert.Equal("", value.GetString());
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task SaveSurfacesUrlValidationFailure(bool update)
    {
        const string error = """{"errorMessage":"Invalid webhook URL"}""";
        using HttpClient http = new(new ErrorHandler(HttpStatusCode.BadRequest, error))
        {
            BaseAddress = new Uri("https://id.example/")
        };
        KeycloakWebhooksClient client = new(http);
        WebhookSubscription subscription = new() { Url = "not a URL" };

        KeycloakWebhooksApiException exception = await Assert.ThrowsAsync<KeycloakWebhooksApiException>(
            () => update
                ? client.UpdateWebhookAsync("acme", "hook", subscription)
                : client.CreateWebhookAsync("acme", subscription));

        Assert.Equal(HttpStatusCode.BadRequest, exception.StatusCode);
        Assert.Equal(error, exception.ResponseBody);
    }

    [Fact]
    public async Task ClientPreservesNonSuccessResponseDetails()
    {
        using HttpClient http = new(new ErrorHandler())
        {
            BaseAddress = new Uri("https://id.example/")
        };
        KeycloakWebhooksClient client = new(http);

        KeycloakWebhooksApiException exception = await Assert.ThrowsAsync<KeycloakWebhooksApiException>(
            () => client.PublishCustomEventAsync(
                "acme",
                new CustomWebhookEvent { Type = "access.LOGIN" }));

        Assert.Equal(HttpStatusCode.Conflict, exception.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, ((HttpRequestException)exception).StatusCode);
        Assert.Equal("Reserved event type.", exception.ResponseBody);
        Assert.Equal("test", exception.ResponseHeaders["X-Test"].Single());
    }

    private sealed class RoutingHandler : HttpMessageHandler
    {
        public List<RecordedRequest> Requests { get; } = new();
        public string Formats { get; init; } = "[]";
        public string Subscription { get; init; } = "{}";

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            string? body = request.Content is null
                ? null
                : await request.Content.ReadAsStringAsync(cancellationToken);
            Requests.Add(new RecordedRequest(request.Method, request.RequestUri!, body));
            string path = request.RequestUri!.AbsolutePath;
            HttpStatusCode status = request.Method == HttpMethod.Post
                ? HttpStatusCode.Accepted
                : request.Method is { Method: "PUT" } or { Method: "DELETE" }
                    ? HttpStatusCode.NoContent
                    : HttpStatusCode.OK;
            string json = path.EndsWith("/count", StringComparison.Ordinal) ? "2" :
                path.EndsWith("/webhooks/formats", StringComparison.Ordinal) ? Formats :
                path.EndsWith("/webhooks/hook", StringComparison.Ordinal) ? Subscription :
                path.EndsWith("/secret", StringComparison.Ordinal) ? """{"type":"secret","value":"x"}""" :
                path.Contains("/payload/", StringComparison.Ordinal) ? "{}" :
                path.Contains("/webhooks/sends/", StringComparison.Ordinal) ? "[]" :
                path.EndsWith("/sends", StringComparison.Ordinal) ? "[]" :
                path.Contains("/sends/", StringComparison.Ordinal) ? """{"sent_at":5678}""" :
                path.EndsWith("/webhooks", StringComparison.Ordinal) && request.Method == HttpMethod.Get ? "[]" :
                "{}";
            HttpResponseMessage response = new(status)
            {
                Content = status == HttpStatusCode.NoContent
                    ? null
                    : new StringContent(json, Encoding.UTF8, "application/json")
            };
            if (request.Method == HttpMethod.Post && path.EndsWith("/webhooks", StringComparison.Ordinal))
            {
                response.StatusCode = HttpStatusCode.Created;
                response.Headers.Location = new Uri("/auth/realms/realm%20name/webhooks/new", UriKind.Relative);
            }

            return response;
        }
    }

    private sealed class ErrorHandler(
        HttpStatusCode status = HttpStatusCode.Conflict,
        string body = "Reserved event type.") : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            HttpResponseMessage response = new(status)
            {
                Content = new StringContent(body)
            };
            response.Headers.Add("X-Test", "test");
            return Task.FromResult(response);
        }
    }

    private sealed record RecordedRequest(HttpMethod Method, Uri Uri, string? Body);
}