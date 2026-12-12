# Error Handling

**Last Reviewed:** 2026-12-12

The library has a small, deliberately simple error model: it validates input, propagates transport and status failures without wrapping them, and raises one custom-condition exception when the provider body is empty. It never swallows an exception and never retries.

## Exception taxonomy

| Exception | Origin | Condition | Recommended caller response |
|-----------|--------|-----------|----------------------------|
| `ArgumentNullException` | `ArgumentException.ThrowIfNullOrWhiteSpace` | `ipAddress` is `null` | Fix the call site; the lookup was never attempted. |
| `ArgumentException` | `ArgumentException.ThrowIfNullOrWhiteSpace` | `ipAddress` is empty or whitespace | Fix the call site; the lookup was never attempted. |
| `ArgumentNullException` | `ArgumentNullException.ThrowIfNull` | Null `settings` or `HttpClient` at construction | Fix the composition. |
| `HttpRequestException` | `HttpClient.GetAsync` | DNS, connection, timeout, TLS, or transport error | Retry with backoff, or degrade. |
| `HttpRequestException` | `EnsureSuccessStatusCode` | Provider returned a non-2xx status | Retry, or degrade; inspect `StatusCode`. |
| `InvalidOperationException` | Explicit guard | Body deserialised to `null` | Retry, or treat the country as unknown. |
| `OperationCanceledException` / `TaskCanceledException` | Token signalled | Caller cancelled, or a timeout via token | Do not treat as a provider failure. |

## Where each exception originates

```mermaid
flowchart TD
    A["GetGeolocation(ipAddress)"] --> B{"ipAddress valid?"}
    B -->|no| E1["ArgumentException"]
    B -->|yes| C["GetAsync(url)"]
    C -->|transport failure| E2["HttpRequestException"]
    C -->|response| D{"status 2xx?"}
    D -->|no| E3["HttpRequestException"]
    D -->|yes| F["Read + Deserialize"]
    F --> G{"result null?"}
    G -->|yes| E4["InvalidOperationException"]
    G -->|no| H["return GeolocationResult"]
```

## Error-handling principles in the codebase

- **Fail fast on input.** Validation precedes network access, so invalid input never reaches the provider.
- **Preserve the original cause.** Non-success statuses are surfaced via `EnsureSuccessStatusCode`, which retains the status code and reason on the thrown `HttpRequestException`.
- **Bare rethrow.** The architecture tests require a caught exception to be rethrown with `throw;` rather than `throw exception;`. The library itself catches nothing, but the rule applies to any future change.
- **No swallowed exceptions.** Any empty `catch` must carry an explanatory comment — the `LoopbackHttpServer` test double follows this rule.
- **No double failure.** A single call raises at most one exception because each step either throws or continues.

## Exception messages

Messages are fixed strings where the library raises its own exception:

```text
The geolocation provider returned an empty response.
```

No sensitive data (address, provider, credentials) is included in the message.

## Distinguishing failure from a negative result

An exception means no usable answer. A returned `GeolocationResult` with `IsSuccessful == false` means the provider answered with a non-success status. Do not conflate them; see [behaviour/result-inspection.md](./behaviour/result-inspection.md).

## Related documentation

- [behaviour/failure-and-cancellation.md](./behaviour/failure-and-cancellation.md)
- [logging.md](./logging.md)
- [api-reference/igeolocation-lookup.md](./api-reference/igeolocation-lookup.md)
