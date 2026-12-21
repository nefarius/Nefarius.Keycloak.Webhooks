namespace Nefarius.Keycloak.Webhooks.Client.Models;

/// <summary>Common keys and special values for <see cref="WebhookSubscription.Config"/>.</summary>
public static class WebhookConfigKeys
{
    /// <summary>Placeholder returned for secrets. Send it back to retain the stored value.</summary>
    public const string SecretMask = "**********";

    /// <summary>Prefix to prepend to each static HTTP header name.</summary>
    public const string HeaderPrefix = "header.";

    /// <summary>URL of the OAuth 2.0 token endpoint.</summary>
    public const string OAuth2TokenUrl = "oauth2.tokenUrl";

    /// <summary>OAuth 2.0 client identifier.</summary>
    public const string OAuth2ClientId = "oauth2.clientId";

    /// <summary>OAuth 2.0 client secret.</summary>
    public const string OAuth2ClientSecret = "oauth2.clientSecret";

    /// <summary>Optional scope requested from the token endpoint.</summary>
    public const string OAuth2Scope = "oauth2.scope";

    /// <summary>Whether to batch events for delivery.</summary>
    public const string BatchEnabled = "batch.enabled";

    /// <summary>Maximum number of events in a batch.</summary>
    public const string BatchMaxEvents = "batch.maxEvents";

    /// <summary>Maximum batch body size in bytes.</summary>
    public const string BatchMaxBytes = "batch.maxBytes";

    /// <summary>Maximum wait in milliseconds before sending a batch.</summary>
    public const string BatchMaxWaitMs = "batch.maxWaitMs";

    /// <summary>Maximum number of events queued for batching.</summary>
    public const string BatchMaxQueued = "batch.maxQueued";
}
