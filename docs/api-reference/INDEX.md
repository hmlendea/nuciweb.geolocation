# API Reference Index

**Last Reviewed:** 2026-12-12

NuciWeb.Geolocation is a .NET class library, so its public API surface is a set of types and members rather than HTTP endpoints. This index summarises the entire public surface and links to the per-type reference pages.

## Public type surface

The architecture tests assert that the production assembly exposes exactly these public types, all in the `NuciWeb.Geolocation` namespace:

| Type | Kind | Reference |
|------|------|-----------|
| `IGeolocationLookup` | Interface | [igeolocation-lookup.md](./igeolocation-lookup.md) |
| `GeolocationLookup` | Sealed class | [geolocation-lookup.md](./geolocation-lookup.md) |
| `GeolocationResult` | Sealed class | [geolocation-result.md](./geolocation-result.md) |
| `GeolocationSettings` | Sealed class | [geolocation-settings.md](./geolocation-settings.md) |

## Member summary

| Member | Signature | Kind | Reference |
|--------|-----------|------|-----------|
| `GeolocationLookup()` | constructor | Service | [geolocation-lookup.md](./geolocation-lookup.md#geolocationlookup) |
| `GeolocationLookup(GeolocationSettings)` | constructor | Service | [geolocation-lookup.md](./geolocation-lookup.md#geolocationlookupgeolocationsettings-settings) |
| `GeolocationLookup(GeolocationSettings, HttpClient)` | constructor | Service | [geolocation-lookup.md](./geolocation-lookup.md#geolocationlookupgeolocationsettings-settings-httpclient-httpclient) |
| `GetGeolocation(string)` | method | Service | [geolocation-lookup.md](./geolocation-lookup.md#getgeolocationstring-ipaddress) |
| `GetGeolocation(string, CancellationToken)` | method | Service | [geolocation-lookup.md](./geolocation-lookup.md#getgeolocationstring-ipaddress-cancellationtoken-cancellationtoken) |
| `Status` | property | Data | [geolocation-result.md](./geolocation-result.md) |
| `CountryCode` | property | Data | [geolocation-result.md](./geolocation-result.md) |
| `Country` | property | Data | [geolocation-result.md](./geolocation-result.md) |
| `IsSuccessful` | property | Data | [geolocation-result.md](./geolocation-result.md) |
| `ApiUrl` | property | Settings | [geolocation-settings.md](./geolocation-settings.md) |
| `Fields` | property | Settings | [geolocation-settings.md](./geolocation-settings.md) |

## Authentication and authorisation

None. The library performs no authentication, carries no credentials, and enforces no access control. Any authentication required by the provider is the responsibility of the supplied `HttpClient` (through handlers or default headers).

## Versioning strategy

The package follows version-based distribution (`PackageLicenseExpression`, NuGet publication). Compatibility contracts are recorded in [../invariants.md](../invariants.md) and the root [ARCHITECTURE.md](../../ARCHITECTURE.md). No formal Semantic Versioning guarantee is documented; treat interface and property renames as breaking.

## Rate limiting and throttling

None. The library applies no rate limiting and no backpressure. Consumers issuing many lookups are responsible for pacing and for the provider's usage terms.

## Related documentation

- [Geolocation Lookup flow](../flows/geolocation-lookup.md) — end-to-end execution
- [Integration Models](../components/integration-models.md) — the data types
- [Data Model](../data-model.md) — data categories
- [Configuration](../configuration.md) — settings and defaults
