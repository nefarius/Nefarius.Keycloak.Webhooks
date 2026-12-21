# WebhookConfigProperty

Namespace: Nefarius.Keycloak.Webhooks.Client.Models

Describes a Keycloak configuration property exposed by a webhook payload format.

```csharp
public sealed class WebhookConfigProperty
```

Inheritance [Object](https://learn.microsoft.com/dotnet/api/system.object) → [WebhookConfigProperty](./nefarius.keycloak.webhooks.client.models.webhookconfigproperty.md)<br>
Attributes [NullableContextAttribute](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.nullablecontextattribute), [NullableAttribute](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.nullableattribute)

## Properties

### <a id="properties-defaultvalue"/>**DefaultValue**

Gets or sets the default value in its original JSON type.

```csharp
public Nullable<JsonElement> DefaultValue { get; set; }
```

#### Property Value

[Nullable](https://learn.microsoft.com/dotnet/api/system.nullable-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)><br>

### <a id="properties-helptext"/>**HelpText**

Gets or sets the description of the property.

```csharp
public string? HelpText { get; set; }
```

#### Property Value

[String](https://learn.microsoft.com/dotnet/api/system.string)<br>

### <a id="properties-label"/>**Label**

Gets or sets the display label.

```csharp
public string? Label { get; set; }
```

#### Property Value

[String](https://learn.microsoft.com/dotnet/api/system.string)<br>

### <a id="properties-name"/>**Name**

Gets or sets the key used in [WebhookSubscription.Config](./nefarius.keycloak.webhooks.client.models.webhooksubscription.md#config).

```csharp
public string? Name { get; set; }
```

#### Property Value

[String](https://learn.microsoft.com/dotnet/api/system.string)<br>

### <a id="properties-options"/>**Options**

Gets or sets the available choices for a selection property.

```csharp
public IReadOnlyList<String> Options { get; set; }
```

#### Property Value

[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[String](https://learn.microsoft.com/dotnet/api/system.string)><br>

### <a id="properties-readonly"/>**ReadOnly**

Gets or sets whether the property is read-only.

```csharp
public bool ReadOnly { get; set; }
```

#### Property Value

[Boolean](https://learn.microsoft.com/dotnet/api/system.boolean)<br>

### <a id="properties-required"/>**Required**

Gets or sets whether the property is required.

```csharp
public bool Required { get; set; }
```

#### Property Value

[Boolean](https://learn.microsoft.com/dotnet/api/system.boolean)<br>

### <a id="properties-secret"/>**Secret**

Gets or sets whether the value is secret.

```csharp
public bool Secret { get; set; }
```

#### Property Value

[Boolean](https://learn.microsoft.com/dotnet/api/system.boolean)<br>

### <a id="properties-type"/>**Type**

Gets or sets the Keycloak configuration property type.

```csharp
public string? Type { get; set; }
```

#### Property Value

[String](https://learn.microsoft.com/dotnet/api/system.string)<br>

## Constructors

### <a id="constructors-.ctor"/>**WebhookConfigProperty()**

```csharp
public WebhookConfigProperty()
```
