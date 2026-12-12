# Application Services

**Last Reviewed:** 2026-12-12

The library exposes a single application service, `NuciWeb.Geolocation.GeolocationLookup`, which owns every behavioural decision in the repository. This document explains what it owns, how it is invoked, and what it deliberately does not do.

## `NuciWeb.Geolocation.GeolocationLookup`

**Purpose:** Translate an IP address into the country information a geolocation provider reports for it.

**Scope:** Request composition, HTTP invocation, response deserialisation, and argument validation.

**Boundary (what it does not own):** Caching, retries, rate limiting, provider fallback, country policy, and logging.

**Location:** `NuciWeb.Geolocation/GeolocationLookup.cs`.

**Lifetime:** Instance-scoped. A consumer creates one instance, which captures its `GeolocationSettings` and `HttpClient` for the instance lifetime. The class holds no mutable per-call state, so one instance may serve concurrent callers.

### Construction

The class exposes three public constructors:

| Constructor | Behaviour |
|-------------|-----------|
| `GeolocationLookup()` | Uses a default `GeolocationSettings` and a client created through `NuciWeb.HTTP.HttpClientCreator.Create()`. |
| `GeolocationLookup(GeolocationSettings)` | Uses the supplied settings and a client created through `HttpClientCreator.Create()`. |
| `GeolocationLookup(GeolocationSettings, HttpClient)` | Uses the supplied settings and the supplied client; performs no client creation. |

The two-argument constructor calls `ArgumentNullException.ThrowIfNull` for both parameters, so a null settings object or client fails fast at construction. The chaining is:

```text
GeolocationLookup()
  -> GeolocationLookup(new GeolocationSettings())
       -> GeolocationLookup(settings, HttpClientCreator.Create())
```

The parameterless and single-argument constructors therefore always create via `NuciWeb.HTTP`; only the two-argument constructor permits full transport substitution.

### `GetGeolocation(string ipAddress)`

A convenience overload that delegates to the cancellable overload with `CancellationToken.None`.

### `GetGeolocation(string ipAddress, CancellationToken cancellationToken)`

The sole operation. Execution sequence:

1. `ArgumentException.ThrowIfNullOrWhiteSpace(ipAddress)` — a null, empty, or whitespace address throws `ArgumentException` (derived `ArgumentNullException` for a null value) before any network activity.
2. `BuildUrl(ipAddress)` composes the request URL (see [Integration Models](./integration-models.md)).
3. `httpClient.GetAsync(url, cancellationToken)` sends the request. Cancellation propagates through the token.
4. `response.EnsureSuccessStatusCode()` converts a non-success status into `HttpRequestException`.
5. `response.Content.ReadAsStringAsync(cancellationToken)` reads the body.
6. `JsonSerializer.Deserialize<GeolocationResult>(json, SerializerOptions)` maps the body using `JsonSerializerDefaults.Web`.
7. A `null` deserialisation result throws `InvalidOperationException`; otherwise the result is returned.

`ConfigureAwait(false)` is applied to both awaited calls, so the continuation does not capture the caller's synchronisation context — appropriate for a library that performs no UI work.

### Private helper: `BuildUrl`

```text
$"{settings.ApiUrl}{Uri.EscapeDataString(ipAddress)}?fields={settings.Fields}"
```

The address is escaped with `Uri.EscapeDataString` so that IPv6 literals and unexpected characters cannot break the URL shape. The field list is appended verbatim; it is not escaped because it is a consumer-supplied constant rather than untrusted input.

### `SerializerOptions`

A single `static readonly JsonSerializerOptions` instance initialised with `JsonSerializerDefaults.Web`. Web defaults make property matching case-insensitive and use camelCase naming, which is why the provider's `status`, `countryCode`, and `country` fields map to the `Status`, `CountryCode`, and `Country` properties without attributes. It is allocated once for the process lifetime rather than per call.

## Invocation paths

| Caller intent | Entry point | Followed by |
|---------------|-------------|-------------|
| Default provider, default client | `new GeolocationLookup()` | `GetGeolocation(ipAddress)` |
| Alternate provider or fields | `new GeolocationLookup(settings)` | `GetGeolocation(ipAddress)` |
| Controlled transport or testing | `new GeolocationLookup(settings, httpClient)` | `GetGeolocation(ipAddress)` |
| Cancellation-aware caller | any constructor | `GetGeolocation(ipAddress, token)` |

## Dependants

Nothing inside the production assembly depends on `GeolocationLookup` except `IGeolocationLookup`, which it implements. Consumers depend on the interface or the concrete type. The architecture tests assert that the assembly exposes exactly this type set and that all production types reside in the `NuciWeb.Geolocation` namespace.

## Related documentation

- [Integration Models](./integration-models.md) — the data and transport models the service uses
- [Host and Composition](./host-and-composition.md) — how the service is constructed and wired
- [Geolocation Lookup flow](../flows/geolocation-lookup.md) — the end-to-end trace
- [Error Handling](../error-handling.md) — the failure taxonomy
