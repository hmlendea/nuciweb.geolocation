# State and Persistence

**Last Reviewed:** 2026-12-12

NuciWeb.Geolocation is stateless in the persistent sense: it writes nothing to disk and keeps no cache. The only state it holds is the settings and client captured by an instance. This document records that state and makes the absence of persistence explicit.

## Instance state

| State | Owner | Representation | Lifecycle | Mutable after construction |
|-------|-------|----------------|-----------|-----------------------------|
| `settings` | `GeolocationLookup` | Reference to a `GeolocationSettings` object | Instance lifetime | The reference is fixed; the object's properties are technically mutable but the library never writes them. |
| `httpClient` | `GeolocationLookup`, or the consumer when injected | Reference to an `HttpClient` | Instance lifetime (created) or consumer lifetime (injected) | No |
| `SerializerOptions` | `GeolocationLookup` | `static readonly JsonSerializerOptions` | Process lifetime | No |

## Per-call state

Each lookup is self-contained. The transient objects created per call are the request URL (a `string`), the `HttpResponseMessage` (disposed via `using`), and the deserialised `GeolocationResult` (returned to the caller). Nothing is retained between calls.

## No persistence

| Store | Present |
|-------|---------|
| Database | No |
| File system | No |
| In-memory cache | No |
| Distributed cache | No |
| Message queue | No |
| Session state | No |

## Consequence

- No migrations, backups, or retention policies apply to the library itself.
- Repeating a lookup always issues a new request; there is no memoisation.
- A consumer that wants caching must inject an `HttpClient` with a caching handler, or wrap the lookup.

## Related documentation

- [data-model.md](./data-model.md)
- [components/application-services.md](./components/application-services.md)
- [concurrency-and-scheduling.md](./concurrency-and-scheduling.md)
