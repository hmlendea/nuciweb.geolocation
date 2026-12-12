# Geolocation Lookup

**Last Reviewed:** 2026-12-12

This is the only end-to-end execution flow in the repository. It traces a single lookup from the consumer call to the returned result, including alternate branches and failures.

## Participants

| Participant | Role |
|-------------|------|
| Consumer application | Supplies the address and, optionally, the client; consumes the result. |
| `GeolocationLookup` | Validates, composes the request, invokes HTTP, maps the response. |
| `HttpClient` | Performs the HTTP GET; supplied by the consumer or created through `NuciWeb.HTTP`. |
| Geolocation provider (`ip-api.com` by default) | Returns the JSON status and country fields. |

## Sequence

```mermaid
sequenceDiagram
    participant Consumer
    participant Lookup as GeolocationLookup
    participant Client as HttpClient
    participant Provider as Geolocation Provider

    Consumer->>Lookup: GetGeolocation(ipAddress, cancellationToken)
    Lookup->>Lookup: ThrowIfNullOrWhiteSpace(ipAddress)
    Note over Lookup: throws ArgumentException on null/blank
    Lookup->>Lookup: BuildUrl(ipAddress)
    Note over Lookup: ApiUrl + EscapeDataString(address) + ?fields=
    Lookup->>Client: GetAsync(url, cancellationToken)
    Client->>Provider: HTTP GET
    Provider-->>Client: HTTP response
    Client-->>Lookup: HttpResponseMessage
    Lookup->>Lookup: EnsureSuccessStatusCode()
    Note over Lookup: throws HttpRequestException on non-success
    Lookup->>Client: ReadAsStringAsync(cancellationToken)
    Client-->>Lookup: JSON body
    Lookup->>Lookup: Deserialize<GeolocationResult>(json)
    Note over Lookup: throws InvalidOperationException on null
    Lookup-->>Consumer: GeolocationResult
```

## Step-by-step

1. **Validate.** `ArgumentException.ThrowIfNullOrWhiteSpace(ipAddress)` runs before any network call. A null value throws `ArgumentNullException`; an empty or whitespace value throws `ArgumentException`. No request is sent.
2. **Compose the URL.** `BuildUrl` produces `{ApiUrl}{EscapeDataString(ipAddress)}?fields={Fields}`. See [Integration Models](../components/integration-models.md) for the default values.
3. **Send.** `httpClient.GetAsync(url, cancellationToken)` issues the GET. The token cancels the request and the await.
4. **Check status.** `EnsureSuccessStatusCode()` throws `HttpRequestException` for any non-2xx status. The library does not retry.
5. **Read the body.** `ReadAsStringAsync(cancellationToken)` reads the response content.
6. **Deserialise.** `JsonSerializer.Deserialize<GeolocationResult>(json, SerializerOptions)` maps camelCase fields to the result properties. Unknown fields are ignored.
7. **Guard the result.** A `null` result throws `InvalidOperationException` rather than returning a misleading object.
8. **Return.** The populated `GeolocationResult` is returned; the caller inspects `IsSuccessful`, `CountryCode`, and `Country`.

## Branch analysis

| Branch | Condition | Outcome |
|--------|-----------|---------|
| Blank address | null/empty/whitespace | `ArgumentException` before network access. |
| Cancellation | token cancelled | `OperationCanceledException`/`TaskCanceledException` from `GetAsync`. |
| Transport failure | DNS, connection refused, timeout | `HttpRequestException` from `GetAsync`. |
| Non-success status | 3xx/4xx/5xx | `HttpRequestException` from `EnsureSuccessStatusCode`. |
| Empty body deserialised to null | provider returns `null` JSON | `InvalidOperationException`. |
| Success | 2xx with a JSON object | `GeolocationResult` returned. |
| Provider reports failure status | `status != success` | Result returned with `IsSuccessful == false`; no exception. |

Note the last two rows: a provider that answers with HTTP 200 but reports `"status":"fail"` is **not** an error to the library. It returns a result whose `IsSuccessful` is `false`, and the caller must decide what that means.

## Side effects

- One outbound HTTP GET per call.
- The provider observes the requested address and field list.
- No local state is written; the only per-call disposable objects are the `HttpResponseMessage` (via `using`) and the content stream it owns.

## Idempotency and repetition

The flow is read-only from the library's perspective. Repeating `GetGeolocation` for the same address issues a new request; nothing is cached, so results may differ if the provider's data changes between calls.

## Related documentation

- [Application Services](../components/application-services.md) — implementation detail
- [Error Handling](../error-handling.md) — exception taxonomy
- [Concurrency and Scheduling](../concurrency-and-scheduling.md) — cancellation and shared-instance behaviour
