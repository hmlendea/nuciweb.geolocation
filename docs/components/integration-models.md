# Integration Models

**Last Reviewed:** 2026-12-12

This document covers the data types that cross the library boundary — `GeolocationResult` and `GeolocationSettings` — and the external types the library integrates with. None of these types contain behaviour beyond a single derived property.

## `NuciWeb.Geolocation.GeolocationResult`

A sealed data type that carries the provider response across the API boundary.

| Member | Type | Kind | Behaviour |
|--------|------|------|-----------|
| `Status` | `string` | Auto-property | Defaults to `string.Empty`. Mirrors the provider's `status` field. |
| `CountryCode` | `string` | Auto-property | Defaults to `string.Empty`. Mirrors the provider's `countryCode` field. |
| `Country` | `string` | Auto-property | Defaults to `string.Empty`. Mirrors the provider's `country` field. |
| `IsSuccessful` | `bool` | Computed property (get-only) | `true` when `Status` equals `success` using `StringComparison.OrdinalIgnoreCase`; otherwise `false`. |

Key points:

- `IsSuccessful` is the only logic in the type. It is case-insensitive because the private constant `SuccessfulStatus` is compared with `OrdinalIgnoreCase`, tolerating casing differences from providers.
- The property defaults are non-null empty strings, so a deserialised object never exposes `null` for the three string members even when the provider omits a field.
- The type is mutable (`get; set;`) because `System.Text.Json` populates it during deserialisation. Consumers that use the type as an immutable result should treat it as read-only by convention.

Field-count note: only `status`, `countryCode`, and `country` are represented. Requesting additional fields via `GeolocationSettings.Fields` returns them over the wire but the result type cannot surface them, because deserialisation ignores unknown members by default.

## `NuciWeb.Geolocation.GeolocationSettings`

A sealed settings type supplying the two provider-specific values the library needs.

| Member | Type | Default | Purpose |
|--------|------|---------|---------|
| `ApiUrl` | `string` | `http://ip-api.com/json/` | Base address the lookup appends the escaped address to. |
| `Fields` | `string` | `status,countryCode,country` | Comma-separated provider fields requested as the `fields` query parameter. |

The defaults target `ip-api.com`. Because `ApiUrl` is concatenated directly with the escaped address, it must end with a trailing slash for the composed URL to be correct; the default value ends with `/`.

## `NuciWeb.Geolocation.IGeolocationLookup`

The consumer-facing contract. See [api-reference/igeolocation-lookup.md](../api-reference/igeolocation-lookup.md) for the full member reference. The interface exists so consumers and tests depend on an abstraction rather than the sealed implementation.

## External types

| Type | Namespace | Role |
|------|-----------|------|
| `HttpClient` | `System.Net.Http` | Performs the provider request. Optionally supplied by the consumer. |
| `JsonSerializer` / `JsonSerializerOptions` | `System.Text.Json` | Deserialises the provider response with web defaults. |
| `HttpClientCreator` | `NuciWeb.HTTP` | Static factory creating the default `HttpClient` when none is injected. |
| `CancellationToken` | `System.Threading` | Propagates cancellation through `GetAsync` and body reading. |

## Provider response contract (default `ip-api.com`)

The default provider returns a JSON object. The library reads three camelCase fields:

```json
{
  "status": "success",
  "countryCode": "RO",
  "country": "Romania"
}
```

- `status`: reported state; the library treats the literal `success` (case-insensitive) as successful.
- `countryCode`: ISO country code string.
- `country`: country name string.

Any additional fields the provider returns are ignored during deserialisation. A provider that returns a JSON array or scalar instead of an object would leave `Status` unpopulated and `IsSuccessful` `false`; the library does not validate the response shape.

## Related documentation

- [Application Services](./application-services.md) — the service that consumes these models
- [Data Model](../data-model.md) — data categories and relationships
- [Integrations](../integrations.md) — the external systems involved
