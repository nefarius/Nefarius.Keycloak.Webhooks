# WebhookPayloadFormat

Namespace: Nefarius.Keycloak.Webhooks.Client.Models

Describes a webhook payload format installed on the server.

```csharp
public sealed class WebhookPayloadFormat
```

Inheritance [Object](https://learn.microsoft.com/dotnet/api/system.object) → [WebhookPayloadFormat](./nefarius.keycloak.webhooks.client.models.webhookpayloadformat.md)<br>
Attributes [NullableContextAttribute](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.nullablecontextattribute), [NullableAttribute](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.nullableattribute)

## Properties

### <a id="properties-helptext"/>**HelpText**

Gets or sets the server-provided description of the format.

```csharp
public string? HelpText { get; set; }
```

#### Property Value

[String](https://learn.microsoft.com/dotnet/api/system.string)<br>

### <a id="properties-id"/>**Id**

Gets or sets the identifier used by [WebhookSubscription.PayloadFormat](./nefarius.keycloak.webhooks.client.models.webhooksubscription.md#payloadformat).

```csharp
public string? Id { get; set; }
```

#### Property Value

[String](https://learn.microsoft.com/dotnet/api/system.string)<br>

### <a id="properties-maxbatchbytes"/>**MaxBatchBytes**

Gets or sets the maximum batch body size in bytes, or `null` for no format-specific limit.

```csharp
public Nullable<Int32> MaxBatchBytes { get; set; }
```

#### Property Value

[Nullable](https://learn.microsoft.com/dotnet/api/system.nullable-1)<[Int32](https://learn.microsoft.com/dotnet/api/system.int32)><br>

### <a id="properties-maxbatchsize"/>**MaxBatchSize**

Gets or sets the maximum events per request, or `null` if batching is unsupported.

```csharp
public Nullable<Int32> MaxBatchSize { get; set; }
```

#### Property Value

[Nullable](https://learn.microsoft.com/dotnet/api/system.nullable-1)<[Int32](https://learn.microsoft.com/dotnet/api/system.int32)><br>

### <a id="properties-properties"/>**Properties**

Gets or sets the configuration properties read by the format.

```csharp
public IReadOnlyList<WebhookConfigProperty> Properties { get; set; }
```

#### Property Value

[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[WebhookConfigProperty](./nefarius.keycloak.webhooks.client.models.webhookconfigproperty.md)><br>

## Constructors

### <a id="constructors-.ctor"/>**WebhookPayloadFormat()**

```csharp
public WebhookPayloadFormat()
```
