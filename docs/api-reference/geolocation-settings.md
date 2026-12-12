# GeolocationSettings

Namespace: `NuciWeb.Geolocation`

A sealed settings type supplying the provider-specific values the library needs. Supplied at construction; never read from a configuration file or environment variable.

## Properties

### `ApiUrl`

```csharp
public string ApiUrl { get; set; }
```

- **Type:** `string`
- **Default:** `http://ip-api.com/json/`
- **Description:** The base address of the geolocation provider. The lookup appends `Uri.EscapeDataString(ipAddress)` and the `fields` query parameter directly, so the value must end with a trailing slash for the composed URL to be correct.
- **Security note:** the default is plain HTTP; consumers requiring confidentiality must override it with an HTTPS endpoint. See [Security](../security.md).

### `Fields`

```csharp
public string Fields { get; set; }
```

- **Type:** `string`
- **Default:** `status,countryCode,country`
- **Description:** A comma-separated list of provider fields requested as the `fields` query parameter. Requesting fields that `GeolocationResult` does not represent has no effect on the returned object, because unknown fields are ignored during deserialisation.

## Usage

```csharp
GeolocationSettings settings = new()
{
    ApiUrl = "https://ip-api.com/json/",
    Fields = "status,countryCode,country"
};
```

## Related documentation

- [Configuration](../configuration.md)
- [Integration Models](../components/integration-models.md)
- [Integrations](../integrations.md)
- [Security](../security.md)
