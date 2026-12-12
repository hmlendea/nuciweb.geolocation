# Quick Start

**Last Reviewed:** 2026-12-12

Get from zero to a working lookup in a few minutes.

## Prerequisites

- [.NET 10.0 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- A project that targets `net10.0` or later

## Install

```bash
dotnet add package NuciWeb.Geolocation
```

## Look up an address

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

That is the whole library: construct, call, read.

## Point at a different provider

```csharp
GeolocationSettings settings = new()
{
    ApiUrl = "https://ip-api.com/json/",
    Fields = "status,countryCode,country"
};

GeolocationLookup lookup = new(settings);
```

## Supply your own HTTP client

Use this when you need connection pooling, a proxy, custom handlers, or test substitution:

```csharp
using System.Net.Http;

using NuciWeb.Geolocation;

HttpClient httpClient = new();
GeolocationLookup lookup = new(new GeolocationSettings(), httpClient);
```

## Next steps

| Goal | Read |
|------|------|
| Understand a full lookup | [flows/geolocation-lookup.md](./flows/geolocation-lookup.md) |
| Browse the API surface | [api-reference/INDEX.md](./api-reference/INDEX.md) |
| Handle failures | [error-handling.md](./error-handling.md) |
| Understand the architecture | [architecture.md](./architecture.md) |
