# Repository Overview

**Last Reviewed:** 2026-12-12

## Purpose

NuciWeb.Geolocation is a .NET 10 library that retrieves the country information that a geolocation provider reports for an IP address. It is distributed as a NuGet package and consumed by other .NET applications.

## Scope

### In Scope

- Provider-backed country lookup for an IP address
- Configurable provider base address and requested field list
- Typed result exposing status, country code, country name, and success state
- Optional injection of an `HttpClient`
- Cancellation support
- Unit, integration, and architecture test projects

### Out of Scope

- Persistent storage, caching, or rate limiting
- Retries, circuit-breaking, or fallback providers
- Allowed or denied country policy
- Anonymisation-service detection
- Logging, metrics, or tracing infrastructure
- Configuration files or environment variable binding
- Background services or daemon processes
- Authentication or authorisation logic
- Web server or hosting capabilities

## Entry Points

### Public API (Service)

| Class | Namespace | Purpose |
|-------|-----------|---------|
| `GeolocationLookup` | `NuciWeb.Geolocation` | Performs geolocation lookups against the configured provider |

### Abstraction

| Interface | Namespace | Purpose |
|-------|-----------|---------|
| `IGeolocationLookup` | `NuciWeb.Geolocation` | Contract for geolocation lookups |

### Data Types

| Class | Namespace | Purpose |
|-------|-----------|---------|
| `GeolocationResult` | `NuciWeb.Geolocation` | Carries the status, country code, country name, and success state |
| `GeolocationSettings` | `NuciWeb.Geolocation` | Supplies the provider base address and field list |

## Project Structure

```
nuciweb.geolocation/
├── NuciWeb.Geolocation/                          # Main library project
│   ├── GeolocationLookup.cs                      # Lookup implementation
│   ├── IGeolocationLookup.cs                     # Lookup contract
│   ├── GeolocationResult.cs                      # Result model
│   ├── GeolocationSettings.cs                    # Settings model
│   └── NuciWeb.Geolocation.csproj                # Project file (net10.0)
├── NuciWeb.Geolocation.UnitTests/                # Unit test project
│   └── GeolocationLookupTests.cs                 # Lookup unit tests
├── NuciWeb.Geolocation.IntegrationTests/         # Integration test project
│   ├── GeolocationLookupIntegrationTests.cs      # Loopback lookup tests
│   └── LoopbackHttpServer.cs                     # Loopback provider stub
├── NuciWeb.Geolocation.ArchitectureTests/        # Architecture test project
├── NuciWeb.Geolocation.slnx                      # SDK-style solution file
├── README.md                                     # Project overview and usage
├── ARCHITECTURE.md                               # High-level architecture
├── SECURITY.md                                   # Security policy
├── PRIVACY.md                                    # Privacy policy
├── CONTRIBUTING.md                               # Contribution guidelines
├── CODE_OF_CONDUCT.md                            # Community conduct
├── LICENSE                                       # GPL-3.0-or-later licence
└── docs/                                         # Detailed documentation
```

## Target Framework

- **Primary:** .NET 10.0 (`net10.0`)
- **Nullable:** Enabled (`<Nullable>enable</Nullable>`)
- **Implicit Usings:** Disabled (`<ImplicitUsings>disable</ImplicitUsings>`)
- **Language Version:** Latest

## Distribution

- **NuGet Package:** `NuciWeb.Geolocation`
- **Repository:** https://github.com/hmlendea/nuciweb.geolocation
- **Licence:** GPL-3.0-or-later

## Key Dependencies

| Dependency | Version | Purpose |
|------------|---------|---------|
| `NuciWeb.HTTP` | 1.7.3 | Creates the default `HttpClient` |
| `Microsoft.CodeAnalysis.CSharp` | 5.9.0 | Source parsing for architecture tests |
| `Microsoft.NET.Test.Sdk` | 18.10.1 | Test runner |
| `NUnit` | 5.0.0 | Test framework |
| `NUnit3TestAdapter` | 6.3.1 | Test adapter |
| `TngTech.ArchUnitNET.NUnit` | 0.13.5 | Dependency rules for architecture tests |

## Build and Test Commands

```bash
# Restore dependencies
dotnet restore NuciWeb.Geolocation.slnx

# Build the solution
dotnet build NuciWeb.Geolocation.slnx -p:EnableSourceControlManagerQueries=false

# Run all tests
dotnet test NuciWeb.Geolocation.slnx -p:EnableSourceControlManagerQueries=false

# Run with coverage
dotnet test NuciWeb.Geolocation.slnx --collect:"XPlat Code Coverage" -p:EnableSourceControlManagerQueries=false
```

The `EnableSourceControlManagerQueries=false` property works around the current SDK git-task failure caused by the repository's unsupported `objectformat` extension.

## Related Documentation

- [Architecture](./architecture.md) — detailed architecture
- [Repository Structure](./repository-structure.md) — source tree layout
- [Root ARCHITECTURE.md](../ARCHITECTURE.md) — high-level architecture