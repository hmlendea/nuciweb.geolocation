# GeolocationLookup

Namespace: `NuciWeb.Geolocation`

The concrete implementation of `IGeolocationLookup`. Sealed, with no inheritance extension point; extend through the interface or through settings.

## `GeolocationLookup()`

```csharp
public GeolocationLookup();
```

- **Purpose:** Construct with default settings and a client created through `NuciWeb.HTTP.HttpClientCreator.Create()`.
- **Equivalent to:** `new GeolocationLookup(new GeolocationSettings())`.

## `GeolocationLookup(GeolocationSettings settings)`

```csharp
public GeolocationLookup(GeolocationSettings settings);
```

- **Purpose:** Construct with the supplied settings and a client created through `HttpClientCreator.Create()`.
- **Parameters:** `settings` (`GeolocationSettings`) — the provider base address and field list.
- **Exceptions:** none directly; a null `settings` fails in the chained two-argument constructor with `ArgumentNullException`.

## `GeolocationLookup(GeolocationSettings settings, HttpClient httpClient)`

```csharp
public GeolocationLookup(GeolocationSettings settings, HttpClient httpClient);
```

- **Purpose:** Construct with the supplied settings and the supplied client; no client is created.
- **Parameters:**
  - `settings` (`GeolocationSettings`) — the provider base address and field list.
  - `httpClient` (`HttpClient`) — the client used for every lookup.
- **Exceptions:** `ArgumentNullException` when either argument is `null`.

## `GetGeolocation(string ipAddress)`

```csharp
public Task<GeolocationResult> GetGeolocation(string ipAddress);
```

- **Purpose:** Perform a lookup with no cancellation token.
- **Returns:** `Task<GeolocationResult>`.

## `GetGeolocation(string ipAddress, CancellationToken cancellationToken)`

```csharp
public async Task<GeolocationResult> GetGeolocation(
    string ipAddress,
    CancellationToken cancellationToken);
```

- **Purpose:** Perform a lookup, honouring cancellation.
- **Behaviour:** validate → compose URL → `GetAsync` → `EnsureSuccessStatusCode` → read body → deserialise → null guard → return.
- **Returns:** `Task<GeolocationResult>`.

## Request composition

```text
{settings.ApiUrl}{Uri.EscapeDataString(ipAddress)}?fields={settings.Fields}
```

No body, headers, or authentication are added. See [Integration Models](../components/integration-models.md).

## Exceptions

See [IGeolocationLookup](./igeolocation-lookup.md#exceptions) and [Error Handling](../error-handling.md).

## Behaviour and flows

- [Country Lookup](../behaviour/country-lookup.md)
- [Geolocation Lookup flow](../flows/geolocation-lookup.md)
- [Application Services](../components/application-services.md)
