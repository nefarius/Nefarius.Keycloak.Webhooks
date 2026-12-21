namespace Nefarius.Keycloak.Webhooks.Client.Models;

/// <summary>Built-in identifiers for <see cref="WebhookSubscription.PayloadFormat"/>.</summary>
public static class WebhookPayloadFormats
{
    /// <summary>Native webhook event JSON.</summary>
    public const string Default = "default";

    /// <summary>Microsoft Sentinel payload format.</summary>
    public const string AzureSentinel = "azure-sentinel";

    /// <summary>Datadog payload format.</summary>
    public const string Datadog = "datadog";

    /// <summary>Google Security Operations payload format.</summary>
    public const string GoogleSecOps = "google-secops";

    /// <summary>Splunk HTTP Event Collector payload format.</summary>
    public const string SplunkHec = "splunk-hec";
}
