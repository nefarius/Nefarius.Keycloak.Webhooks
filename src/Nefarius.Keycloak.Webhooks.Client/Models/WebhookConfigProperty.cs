using System.Text.Json;

namespace Nefarius.Keycloak.Webhooks.Client.Models;

/// <summary>Describes a Keycloak configuration property exposed by a webhook payload format.</summary>
public sealed class WebhookConfigProperty
{
    /// <summary>Gets or sets the key used in <see cref="WebhookSubscription.Config"/>.</summary>
    public string? Name { get; set; }

    /// <summary>Gets or sets the display label.</summary>
    public string? Label { get; set; }

    /// <summary>Gets or sets the description of the property.</summary>
    public string? HelpText { get; set; }

    /// <summary>Gets or sets the Keycloak configuration property type.</summary>
    public string? Type { get; set; }

    /// <summary>Gets or sets the default value in its original JSON type.</summary>
    public JsonElement? DefaultValue { get; set; }

    /// <summary>Gets or sets the available choices for a selection property.</summary>
    public IReadOnlyList<string>? Options { get; set; }

    /// <summary>Gets or sets whether the value is secret.</summary>
    public bool Secret { get; set; }

    /// <summary>Gets or sets whether the property is required.</summary>
    public bool Required { get; set; }

    /// <summary>Gets or sets whether the property is read-only.</summary>
    public bool ReadOnly { get; set; }
}
