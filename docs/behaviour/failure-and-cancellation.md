# Failure and Cancellation

**Last Reviewed:** 2026-12-12

This document describes how a lookup behaves when it cannot produce a result and how cancellation is propagated. It complements the exception reference in [Error Handling](../error-handling.md).

## Failure behaviour

The library never returns a "best effort" result on failure. When a lookup cannot obtain a usable provider response, it raises an exception and produces no `GeolocationResult`.

| Failure | Exception | Trigger | Recovery owner |
|---------|-----------|---------|----------------|
| Invalid input | `ArgumentException` / `ArgumentNullException` | null, empty, or whitespace address | Caller validates the address |
| Transport | `HttpRequestException` | DNS failure, refused connection, timeout | Caller retries or degrades |
| Status | `HttpRequestException` | non-2xx provider status | Caller retries or degrades |
| Empty body | `InvalidOperationException` | body deserialised to `null` | Caller retries or treats as unknown |
| Cancellation | `OperationCanceledException` (`TaskCanceledException`) | token cancelled | Caller initiated the cancellation |

## No recovery inside the library

- **No retries:** a single failure propagates immediately.
- **No fallback provider:** the configured `ApiUrl` is the only endpoint contacted.
- **No default country:** the library never substitutes a country on failure.
- **No swallowing:** exceptions are not caught inside `GetGeolocation`; they pass straight to the caller.

## Cancellation

Cancellation flows through both awaited operations:

1. `httpClient.GetAsync(url, cancellationToken)` cancels the request.
2. `response.Content.ReadAsStringAsync(cancellationToken)` cancels the body read.

The token default is `CancellationToken.None` via the `GetGeolocation(string)` overload, so callers that do not supply a token cannot cancel an in-flight lookup.

## Failure versus non-success

A provider answering with HTTP 200 and a non-`success` status is **not** a failure path — it returns a result with `IsSuccessful == false`. Only transport, status, validation, empty-body, and cancellation conditions raise exceptions. See [Result Inspection](./result-inspection.md) for the distinction.

## Related documentation

- [Error Handling](../error-handling.md) — full exception taxonomy and handling guidance
- [Country Lookup](./country-lookup.md) — the primary behaviour
- [Concurrency and Scheduling](../concurrency-and-scheduling.md) — cancellation semantics
