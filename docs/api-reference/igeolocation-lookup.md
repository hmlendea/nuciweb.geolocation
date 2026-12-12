# IGeolocationLookup

Namespace: `NuciWeb.Geolocation`

The consumer-facing contract for geolocation lookups. Implemented by `GeolocationLookup`; consumers depend on this interface to decouple from the transport.

## Members

### `GetGeolocation(string ipAddress)`

```csharp
Task<GeolocationResult> GetGeolocation(string ipAddress);
```

- **Purpose:** Retrieve the geolocation information of an IP address using the default cancellation behaviour.
- **Parameters:** `ipAddress` (`string`) — the address to look up.
- **Returns:** `Task<GeolocationResult>` — the reported geolocation information.
- **Implementation note:** the concrete implementation delegates to the cancellable overload with `CancellationToken.None`.

### `GetGeolocation(string ipAddress, CancellationToken cancellationToken)`

```csharp
Task<GeolocationResult> GetGeolocation(string ipAddress, CancellationToken cancellationToken);
```

- **Purpose:** Retrieve the geolocation information of an IP address, honouring cancellation.
- **Parameters:**
  - `ipAddress` (`string`) — the address to look up.
  - `cancellationToken` (`CancellationToken`) — cancels the lookup.
- **Returns:** `Task<GeolocationResult>` — the reported geolocation information.

## Exceptions

| Exception | Condition |
|-----------|-----------|
| `ArgumentNullException` | `ipAddress` is `null`. |
| `ArgumentException` | `ipAddress` is empty or whitespace. |
| `HttpRequestException` | Transport failure or non-success provider status. |
| `InvalidOperationException` | The provider body deserialised to `null`. |
| `OperationCanceledException` | The cancellation token was signalled. |

## Behaviour

See [../behaviour/country-lookup.md](../behaviour/country-lookup.md) and the [Geolocation Lookup flow](../flows/geolocation-lookup.md).

## Error scenarios

Documented in [../error-handling.md](../error-handling.md).

## Implementation

`NuciWeb.Geolocation.GeolocationLookup` — see [geolocation-lookup.md](./geolocation-lookup.md).
