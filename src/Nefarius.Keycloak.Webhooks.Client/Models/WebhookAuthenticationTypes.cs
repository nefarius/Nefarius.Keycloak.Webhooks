namespace Nefarius.Keycloak.Webhooks.Client.Models;

/// <summary>
/// Authentication type values accepted by the ext-event-webhook API.
/// </summary>
public static class WebhookAuthenticationTypes
{
    /// <summary>
    /// Sends webhook payloads without authentication.
    /// </summary>
    public const string None = "none";

    /// <summary>
    /// Signs webhook payloads with a shared-secret HMAC.
    /// </summary>
    public const string Hmac = "hmac";

    /// <summary>
    /// Authenticates webhook payloads with a realm-signed bearer JWT.
    /// </summary>
    public const string Bearer = "bearer";

    /// <summary>Authenticates deliveries with static HTTP headers.</summary>
    public const string Headers = "headers";

    /// <summary>Obtains a bearer token using the OAuth 2.0 client credentials grant.</summary>
    public const string OAuth2ClientCredentials = "oauth2-client-credentials";
}