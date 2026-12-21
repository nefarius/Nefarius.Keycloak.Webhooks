# WebhookConfigKeys

Namespace: Nefarius.Keycloak.Webhooks.Client.Models

Common keys and special values for [WebhookSubscription.Config](./nefarius.keycloak.webhooks.client.models.webhooksubscription.md#config).

```csharp
public static class WebhookConfigKeys
```

Inheritance [Object](https://learn.microsoft.com/dotnet/api/system.object) → [WebhookConfigKeys](./nefarius.keycloak.webhooks.client.models.webhookconfigkeys.md)<br>
Attributes [NullableContextAttribute](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.nullablecontextattribute), [NullableAttribute](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.nullableattribute)

## Fields

### <a id="fields-batchenabled"/>**BatchEnabled**

Whether to batch events for delivery.

```csharp
public static string BatchEnabled;
```

### <a id="fields-batchmaxbytes"/>**BatchMaxBytes**

Maximum batch body size in bytes.

```csharp
public static string BatchMaxBytes;
```

### <a id="fields-batchmaxevents"/>**BatchMaxEvents**

Maximum number of events in a batch.

```csharp
public static string BatchMaxEvents;
```

### <a id="fields-batchmaxqueued"/>**BatchMaxQueued**

Maximum number of events queued for batching.

```csharp
public static string BatchMaxQueued;
```

### <a id="fields-batchmaxwaitms"/>**BatchMaxWaitMs**

Maximum wait in milliseconds before sending a batch.

```csharp
public static string BatchMaxWaitMs;
```

### <a id="fields-headerprefix"/>**HeaderPrefix**

Prefix to prepend to each static HTTP header name.

```csharp
public static string HeaderPrefix;
```

### <a id="fields-oauth2clientid"/>**OAuth2ClientId**

OAuth 2.0 client identifier.

```csharp
public static string OAuth2ClientId;
```

### <a id="fields-oauth2clientsecret"/>**OAuth2ClientSecret**

OAuth 2.0 client secret.

```csharp
public static string OAuth2ClientSecret;
```

### <a id="fields-oauth2scope"/>**OAuth2Scope**

Optional scope requested from the token endpoint.

```csharp
public static string OAuth2Scope;
```

### <a id="fields-oauth2tokenurl"/>**OAuth2TokenUrl**

URL of the OAuth 2.0 token endpoint.

```csharp
public static string OAuth2TokenUrl;
```

### <a id="fields-secretmask"/>**SecretMask**

Placeholder returned for secrets. Send it back to retain the stored value.

```csharp
public static string SecretMask;
```
