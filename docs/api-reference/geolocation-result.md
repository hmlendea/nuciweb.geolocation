# GeolocationResult

Namespace: `NuciWeb.Geolocation`

A sealed data type carrying the provider response across the API boundary. Populated by `System.Text.Json` during deserialisation.

## Properties

### `Status`

```csharp
public string Status { get; set; }
```

- **Type:** `string`
- **Default:** `string.Empty`
- **Description:** The status reported by the geolocation provider. Deserialised from the provider's `status` field.

### `CountryCode`

```csharp
public string CountryCode { get; set; }
```

- **Type:** `string`
- **Default:** `string.Empty`
- **Description:** The ISO country code. Deserialised from the provider's `countryCode` field.

### `Country`

```csharp
public string Country { get; set; }
```

- **Type:** `string`
- **Default:** `string.Empty`
- **Description:** The country name. Deserialised from the provider's `country` field.

### `IsSuccessful`

```csharp
public bool IsSuccessful { get; }
```

- **Type:** `bool` (get-only, computed)
- **Description:** `true` when `Status` equals the literal `success` using `StringComparison.OrdinalIgnoreCase`; otherwise `false`.
- **Note:** This is the only logic in the type. It is derived, so it cannot be set independently of `Status`.

## Serialisation contract

The type is deserialised with `JsonSerializerDefaults.Web`, so matching is case-insensitive and camelCase. Unknown provider fields are ignored. A JSON body that is `null` causes the lookup to throw `InvalidOperationException` rather than returning a null result — see [Error Handling](../error-handling.md).

## Example response

```json
{
  "status": "success",
  "countryCode": "RO",
  "country": "Romania"
}
```

## Behaviour and flows

- [Result Inspection](../behaviour/result-inspection.md)
- [Integration Models](../components/integration-models.md)
