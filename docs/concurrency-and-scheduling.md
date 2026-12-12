# Concurrency and Scheduling

**Last Reviewed:** 2026-12-12

NuciWeb.Geolocation performs no scheduling, spawns no threads, and holds no locks. Its concurrency story is simply "each lookup is an independent asynchronous call". This document records that model and the sharing rules a consumer must follow.

## Threading model

| Concern | Design |
|---------|--------|
| Scheduling | None. No timers, `Task.Run`, background services, or queues. |
| Synchronisation | None. No `lock`, `SemaphoreSlim`, or other synchronisation primitives. |
| Async | Every lookup is `async` and awaits `GetAsync` and the body read with `ConfigureAwait(false)`. |
| Mutable shared state | None. The instance holds only immutable references. |

## Sharing an instance

`GeolocationLookup` is safe to share across concurrent callers:

- The `settings` and `httpClient` fields are assigned once at construction and never reassigned.
- Per-call data (URL, response, result) lives entirely on the stack or in the returned object.
- `HttpClient` is designed for concurrent use, so concurrent `GetAsync` calls from one instance are supported.

## `ConfigureAwait(false)`

Both awaited operations use `ConfigureAwait(false)`. As a library, the lookup does not need to resume on the caller's synchronisation context, so this avoids deadlocks in synchronisation-context-bound callers (for example, a UI thread) and reduces marshalling overhead.

## Cancellation

Cancellation is cooperative and flows through the supplied `CancellationToken` into `HttpClient.GetAsync` and `ReadAsStringAsync`. The `GetGeolocation(string)` overload uses `CancellationToken.None`, so a lookup started through that overload cannot be cancelled.

## Resource ownership

| Resource | Created by | Disposed by |
|----------|------------|-------------|
| `HttpResponseMessage` (per call) | `HttpClient` | The library, via `using`. |
| `HttpClient` (when injected) | Consumer | Consumer. |
| `HttpClient` (when created) | `HttpClientCreator.Create()` | Not disposed by the library; held for the instance lifetime. |

The library never disposes a client it did not create.

## Backpressure

None. The library applies no throttling, rate limiting, or queueing, so a caller that issues many lookups concurrently does so at its own pace and at the provider's discretion. Consumers concerned with pacing or the provider's usage limits must implement them at the client or call-site level.

## Related documentation

- [components/application-services.md](./components/application-services.md)
- [flows/geolocation-lookup.md](./flows/geolocation-lookup.md)
- [state-and-persistence.md](./state-and-persistence.md)
