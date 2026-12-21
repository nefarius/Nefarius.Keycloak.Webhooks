# KeycloakWebhookParser

Namespace: Nefarius.Keycloak.Webhooks

Parses raw Keycloak webhook payloads into strongly-typed [WebhookBaseEvent](./nefarius.keycloak.webhooks.events.webhookbaseevent.md) instances.

```csharp
public static class KeycloakWebhookParser
```

Inheritance [Object](https://learn.microsoft.com/dotnet/api/system.object) → [KeycloakWebhookParser](./nefarius.keycloak.webhooks.keycloakwebhookparser.md)<br>
Attributes [NullableContextAttribute](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.nullablecontextattribute), [NullableAttribute](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.nullableattribute)

## Methods

### <a id="methods-<parsebatch>g__requireevent|2_0"/>**&lt;ParseBatch&gt;g__RequireEvent|2_0(JsonElement, ref &lt;&gt;c__DisplayClass2_0)**

```csharp
internal static WebhookBaseEvent <ParseBatch>g__RequireEvent|2_0(JsonElement element, ref <>c__DisplayClass2_0 )
```

#### Parameters

`element` [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)<br>

`` [&lt;&gt;c__DisplayClass2_0&](./nefarius.keycloak.webhooks.keycloakwebhookparser.<>c__displayclass2_0&.md)<br>

#### Returns

[WebhookBaseEvent](./nefarius.keycloak.webhooks.events.webhookbaseevent.md)

### <a id="methods-parse"/>**Parse(String, JsonSerializerOptions)**

Parses a raw JSON string into a strongly-typed webhook event.

```csharp
public static WebhookBaseEvent Parse(string json, JsonSerializerOptions options)
```

#### Parameters

`json` [String](https://learn.microsoft.com/dotnet/api/system.string)<br>
The JSON body received from Keycloak.

`options` [JsonSerializerOptions](https://learn.microsoft.com/dotnet/api/system.text.json.jsonserializeroptions)<br>
Optional custom serialiser options; defaults to case-insensitive property matching.

#### Returns

A typed event, or `null` if the event type is not recognised.

### <a id="methods-parse"/>**Parse(KeycloakWebhookRequest)**

Maps an already-deserialised [KeycloakWebhookRequest](./nefarius.keycloak.webhooks.models.keycloakwebhookrequest.md) to a strongly-typed event.

```csharp
public static WebhookBaseEvent Parse(KeycloakWebhookRequest raw)
```

#### Parameters

`raw` [KeycloakWebhookRequest](./nefarius.keycloak.webhooks.models.keycloakwebhookrequest.md)<br>
The deserialised raw request.

#### Returns

A typed event, or `null` if the event type is not recognised.

### <a id="methods-parsebatch"/>**ParseBatch(String, JsonSerializerOptions)**

Parses a single event or a JSON array of default-format events.

```csharp
public static IReadOnlyList<WebhookBaseEvent> ParseBatch(string json, JsonSerializerOptions options)
```

#### Parameters

`json` [String](https://learn.microsoft.com/dotnet/api/system.string)<br>
The complete webhook request body.

`options` [JsonSerializerOptions](https://learn.microsoft.com/dotnet/api/system.text.json.jsonserializeroptions)<br>
Optional serializer settings; property matching defaults to case-insensitive.

#### Returns

Events in delivery order, each with its own raw payload. An empty array yields no events.

#### Exceptions

[JsonException](https://learn.microsoft.com/dotnet/api/system.text.json.jsonexception)<br>
The JSON is malformed or an element is not an identifiable event.
