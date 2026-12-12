# Data Model

**Last Reviewed:** 2026-12-12

NuciWeb.Geolocation holds no database, no schema, and no persistent storage. Its "data model" is the small set of in-memory objects that cross its boundary. This document enumerates them and how they relate.

## Entities

```mermaid
classDiagram
    class IGeolocationLookup {
        <<interface>>
        +GetGeolocation(ipAddress) Task~GeolocationResult~
        +GetGeolocation(ipAddress, token) Task~GeolocationResult~
    }
    class GeolocationLookup {
        -GeolocationSettings settings
        -HttpClient httpClient
        +GeolocationLookup()
        +GeolocationLookup(settings)
        +GeolocationLookup(settings, httpClient)
        +GetGeolocation(ipAddress) Task~GeolocationResult~
        +GetGeolocation(ipAddress, token) Task~GeolocationResult~
    }
    class GeolocationSettings {
        +string ApiUrl
        +string Fields
    }
    class GeolocationResult {
        +string Status
        +string CountryCode
        +string Country
        +bool IsSuccessful
    }
    GeolocationLookup ..|> IGeolocationLookup
    GeolocationLookup --> GeolocationSettings : reads
    GeolocationLookup --> GeolocationResult : produces
```

## Relationships

| From | To | Multiplicity | Nature |
|------|----|--------------|--------|
| `GeolocationLookup` | `GeolocationSettings` | 1 to 1 | Captured at construction; read on each call. |
| `GeolocationLookup` | `HttpClient` | 1 to 1 | Injected or created at construction; used per call. |
| `GeolocationLookup` | `GeolocationResult` | 1 to 0..1 | Produced per successful call; absent when an exception is thrown. |
| Consumer | `GeolocationResult` | 1 to 1 | Owns the returned result and its lifetime. |

## Field-level mapping

| `GeolocationResult` member | Provider JSON field | Type |
|----------------------------|---------------------|------|
| `Status` | `status` | string |
| `CountryCode` | `countryCode` | string |
| `Country` | `country` | string |
| `IsSuccessful` | derived from `status` | bool |

## Data categories

See the root [PRIVACY.md](../PRIVACY.md) for the privacy classification. In summary:

| Category | Example | Persisted by the library |
|----------|---------|--------------------------|
| Lookup input | IP address | No |
| Lookup output | status, country code, country | No |

## Persistence

None. There is no store, ORM, migration, cache, or file. The `GeolocationResult` lives only as long as the caller keeps the reference.

## Related documentation

- [components/integration-models.md](./components/integration-models.md)
- [state-and-persistence.md](./state-and-persistence.md)
- [api-reference/geolocation-result.md](./api-reference/geolocation-result.md)
