# API Usage Examples

**Last Reviewed:** 2026-12-12

Concrete examples of using the NuciWeb.Geolocation API. All examples target `net10.0` and use the `NuciWeb.Geolocation` namespace.

## Basic lookup

```csharp
using System;

using NuciWeb.Geolocation;

GeolocationLookup lookup = new();
GeolocationResult result = await lookup.GetGeolocation("192.0.2.1");

if (result.IsSuccessful)
{
    Console.WriteLine($"{result.CountryCode} ({result.Country})");
}
```

Expected provider response for this call:

```json
{
  "status": "success",
  "countryCode": "RO",
  "country": "Romania"
}
```

## Depend on the interface

```csharp
IGeolocationLookup lookup = new GeolocationLookup();
GeolocationResult result = await lookup.GetGeolocation("192.0.2.1");
```

## Point at an HTTPS provider

```csharp
GeolocationSettings settings = new()
{
    ApiUrl = "https://ip-api.com/json/",
    Fields = "status,countryCode,country"
};

GeolocationLookup lookup = new(settings);
GeolocationResult result = await lookup.GetGeolocation("192.0.2.1");
```

## Supply an HTTP client with a timeout

```csharp
using System;
using System.Net.Http;

using NuciWeb.Geolocation;

HttpClient httpClient = new()
{
    Timeout = TimeSpan.FromSeconds(5)
};

GeolocationLookup lookup = new(new GeolocationSettings(), httpClient);
```

## Cancel a lookup

```csharp
using System.Threading;

using NuciWeb.Geolocation;

using CancellationTokenSource cts = new(TimeSpan.FromSeconds(2));

try
{
    GeolocationResult result = await lookup.GetGeolocation("192.0.2.1", cts.Token);
}
catch (OperationCanceledException)
{
    // The lookup was cancelled before it completed.
}
```

## Handle failures

```csharp
using System.Net.Http;

using NuciWeb.Geolocation;

try
{
    GeolocationResult result = await lookup.GetGeolocation(address);

    if (!result.IsSuccessful)
    {
        // The provider answered with a non-success status.
    }
}
catch (ArgumentException)
{
    // The address was null, empty, or whitespace.
}
catch (HttpRequestException)
{
    // Transport failure or a non-2xx provider status.
}
catch (InvalidOperationException)
{
    // The provider returned an empty body.
}
```

## Compose with framework dependency injection

The library ships no `IServiceCollection` extension, so register it manually:

```csharp
using System.Net.Http;

using Microsoft.Extensions.DependencyInjection;

using NuciWeb.Geolocation;

services.AddSingleton(new GeolocationSettings
{
    ApiUrl = "https://ip-api.com/json/",
    Fields = "status,countryCode,country"
});

services.AddHttpClient<IGeolocationLookup, GeolocationLookup>((provider, client) =>
{
    client.Timeout = TimeSpan.FromSeconds(5);
});
```

Because `GeolocationLookup` takes an `HttpClient` in its fullest constructor, `IHttpClientFactory` can supply a managed client.

## Related documentation

- [quick-start.md](./quick-start.md)
- [api-reference/INDEX.md](./api-reference/INDEX.md)
- [flows/geolocation-lookup.md](./flows/geolocation-lookup.md)
- [error-handling.md](./error-handling.md)
