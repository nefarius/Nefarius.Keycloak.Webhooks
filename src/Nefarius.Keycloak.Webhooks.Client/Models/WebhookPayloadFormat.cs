namespace Nefarius.Keycloak.Webhooks.Client.Models;

/// <summary>Describes a webhook payload format installed on the server.</summary>
public sealed class WebhookPayloadFormat
{
    /// <summary>Gets or sets the identifier used by <see cref="WebhookSubscription.PayloadFormat"/>.</summary>
    public string? Id { get; set; }

    /// <summary>Gets or sets the server-provided description of the format.</summary>
    public string? HelpText { get; set; }

    /// <summary>Gets or sets the configuration properties read by the format.</summary>
    public IReadOnlyList<WebhookConfigProperty>? Properties { get; set; }

    /// <summary>Gets or sets the maximum events per request, or <see langword="null"/> if batching is unsupported.</summary>
    public int? MaxBatchSize { get; set; }

    /// <summary>Gets or sets the maximum batch body size in bytes, or <see langword="null"/> for no format-specific limit.</summary>
    public int? MaxBatchBytes { get; set; }
}
