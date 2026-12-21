using Nefarius.Keycloak.Webhooks.Events;
using Nefarius.Keycloak.Webhooks.Models;

namespace Nefarius.Keycloak.Webhooks;

/// <summary>
///     Abstract base that implements <see cref="IKeycloakWebhookEventHandler" /> with no-op defaults.
///     Subclass and override only the event methods you care about, then call
///     <see cref="DispatchAsync(WebhookBaseEvent,CancellationToken)" /> (or the JSON overload) to route
///     an incoming event to the appropriate virtual method.
/// </summary>
public abstract class KeycloakWebhookDispatcher : IKeycloakWebhookEventHandler
{
    /// <inheritdoc />
    public virtual Task OnUserEventAsync(UserWebhookEvent evt, CancellationToken ct = default)
        => Task.CompletedTask;

    /// <inheritdoc />
    public virtual Task OnAdminEventAsync(AdminWebhookEvent evt, CancellationToken ct = default)
        => Task.CompletedTask;

    /// <inheritdoc />
    public virtual Task OnCustomEventAsync(CustomWebhookEvent evt, CancellationToken ct = default)
        => Task.CompletedTask;

    /// <inheritdoc />
    public virtual Task OnAccessUserRegisteredAsync(AccessUserRegisteredEvent evt, CancellationToken ct = default)
        => Task.CompletedTask;

    /// <inheritdoc />
    public virtual Task OnAccessUserVerifiedEmailAsync(AccessUserVerifiedEmailEvent evt, CancellationToken ct = default)
        => Task.CompletedTask;

    /// <inheritdoc />
    public virtual Task OnAccessUserVerifyEmailSentAsync(AccessUserVerifyEmailSentEvent evt, CancellationToken ct = default)
        => Task.CompletedTask;

    /// <inheritdoc />
    public virtual Task OnAdminUserCreatedAsync(AdminUserCreatedEvent evt, CancellationToken ct = default)
        => Task.CompletedTask;

    /// <inheritdoc />
    public virtual Task OnAdminUserUpdatedAsync(AdminUserUpdatedEvent evt, CancellationToken ct = default)
        => Task.CompletedTask;

    /// <inheritdoc />
    public virtual Task OnAdminUserDeletedAsync(AdminUserDeletedEvent evt, CancellationToken ct = default)
        => Task.CompletedTask;

    /// <inheritdoc />
    public virtual Task OnAdminRealmRoleMappingCreatedAsync(AdminRealmRoleMappingCreatedEvent evt, CancellationToken ct = default)
        => Task.CompletedTask;

    /// <inheritdoc />
    public virtual Task OnAdminRealmRoleMappingDeletedAsync(AdminRealmRoleMappingDeletedEvent evt, CancellationToken ct = default)
        => Task.CompletedTask;

    /// <inheritdoc />
    public virtual Task OnUnknownEventAsync(string? eventType, CancellationToken ct = default)
        => Task.CompletedTask;

    // ── Dispatch helpers ──────────────────────────────────────────────────────

    /// <summary>Parses the entire delivery before dispatching its events sequentially.</summary>
    /// <param name="json">A single webhook event or an array of events.</param>
    /// <param name="ct">Cancellation token checked between events and passed to each handler.</param>
    /// <returns>A task that completes after all handlers complete, or immediately for an empty array.</returns>
    /// <exception cref="System.Text.Json.JsonException">The payload contains malformed JSON or an invalid event.</exception>
    public async Task DispatchBatchAsync(string json, CancellationToken ct = default)
    {
        foreach (WebhookBaseEvent evt in KeycloakWebhookParser.ParseBatch(json))
        {
            ct.ThrowIfCancellationRequested();
            await DispatchAsync(evt, ct).ConfigureAwait(false);
        }
    }

    /// <summary>
    ///     Parses <paramref name="json" /> and routes the result to the appropriate <c>On*Async</c> method.
    /// </summary>
    public Task DispatchAsync(string json, CancellationToken ct = default)
    {
        WebhookBaseEvent? evt = KeycloakWebhookParser.Parse(json);
        return DispatchAsync(evt, ct);
    }

    /// <summary>
    ///     Parses <paramref name="raw" /> and routes the result to the appropriate <c>On*Async</c> method.
    /// </summary>
    public Task DispatchAsync(KeycloakWebhookRequest raw, CancellationToken ct = default)
    {
        WebhookBaseEvent? evt = KeycloakWebhookParser.Parse(raw);
        return DispatchAsync(evt, ct);
    }

    /// <summary>
    ///     Routes an already-typed <paramref name="evt" /> (or <c>null</c> for unknown) to the appropriate
    ///     <c>On*Async</c> method.
    /// </summary>
    public Task DispatchAsync(WebhookBaseEvent? evt, CancellationToken ct = default)
    {
        return evt switch
        {
            AccessUserRegisteredEvent e => OnAccessUserRegisteredAsync(e, ct),
            AccessUserVerifiedEmailEvent e => OnAccessUserVerifiedEmailAsync(e, ct),
            AccessUserVerifyEmailSentEvent e => OnAccessUserVerifyEmailSentAsync(e, ct),
            AdminUserCreatedEvent e => OnAdminUserCreatedAsync(e, ct),
            AdminUserUpdatedEvent e => OnAdminUserUpdatedAsync(e, ct),
            AdminUserDeletedEvent e => OnAdminUserDeletedAsync(e, ct),
            AdminRealmRoleMappingCreatedEvent e => OnAdminRealmRoleMappingCreatedAsync(e, ct),
            AdminRealmRoleMappingDeletedEvent e => OnAdminRealmRoleMappingDeletedAsync(e, ct),
            UserWebhookEvent e => OnUserEventAsync(e, ct),
            AdminWebhookEvent e => OnAdminEventAsync(e, ct),
            CustomWebhookEvent e => OnCustomEventAsync(e, ct),
            null => OnUnknownEventAsync(null, ct),
            _ => OnUnknownEventAsync(evt.Type, ct)
        };
    }
}