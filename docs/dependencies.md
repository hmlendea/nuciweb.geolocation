# Dependencies

**Last Reviewed:** 2026-12-12

This document records the external and internal dependencies of NuciWeb.Geolocation and its test projects, grouped by scope.

## Runtime dependency (production)

| Package | Version | Scope | Purpose | Boundary |
|---------|---------|-------|---------|----------|
| `NuciWeb.HTTP` | 1.7.3 | Runtime | Supplies `HttpClientCreator.Create()` for the default client. | `GeolocationLookup` constructors that create their own client. |

The production project references exactly one NuGet package. All other production types come from the .NET base class library.

## Framework dependencies (production)

| Namespace | Types used | Purpose |
|-----------|-----------|---------|
| `System.Net.Http` | `HttpClient`, `HttpResponseMessage` | Transport. |
| `System.Text.Json` | `JsonSerializer`, `JsonSerializerOptions` | Response deserialisation. |
| `System.Threading` | `CancellationToken` | Cancellation. |
| `System` | `Uri`, `ArgumentNullException`, `ArgumentException`, `InvalidOperationException`, `StringComparison` | Validation, URL escaping, comparisons, exceptions. |

## Development dependencies (test projects)

| Package | Version | Scope | Project(s) | Purpose |
|---------|---------|-------|------------|---------|
| `Microsoft.CodeAnalysis.CSharp` | 5.9.0 | Development | ArchitectureTests | Parses repository sources for convention checks. |
| `Microsoft.NET.Test.Sdk` | 18.10.1 | Development | All test projects | Test host. |
| `NUnit` | 5.0.0 | Development | All test projects | Test framework. |
| `NUnit3TestAdapter` | 6.3.1 | Development | All test projects | Test adapter. |
| `TngTech.ArchUnitNET.NUnit` | 0.13.5 | Development | ArchitectureTests | Dependency rules for the production assembly. |

The unit and integration test projects additionally use `<FrameworkReference Include="Microsoft.AspNetCore.App" />` for the ASP.NET Core shared framework.

## Internal dependencies

```mermaid
graph TD
    LIB["NuciWeb.Geolocation"]
    UT["NuciWeb.Geolocation.UnitTests"]
    IT["NuciWeb.Geolocation.IntegrationTests"]
    AT["NuciWeb.Geolocation.ArchitectureTests"]
    UT -->|ProjectReference| LIB
    IT -->|ProjectReference| LIB
    AT -->|ProjectReference| LIB
```

Every test project references the production project. The production project references no test project, and the architecture tests enforce that rule. No production type depends on a test type.

## Dependency-direction rules (enforced)

- Production must not reference a test project.
- Production must not declare `InternalsVisibleTo`.
- `PackageReference` entries must be alphabetised within each project file.
- Production types must reside in the `NuciWeb.Geolocation` namespace.

## Update guidance

`NuciWeb.HTTP` is a pinned runtime dependency; raising its version may change the default client's behaviour (handlers, user agent). Test-only packages may be updated freely, provided the architecture tests continue to pass. See the `update-nuget-packages` skill and [build-and-deployment.md](./build-and-deployment.md).

## Related documentation

- [integrations.md](./integrations.md)
- [configuration.md](./configuration.md)
- [build-and-deployment.md](./build-and-deployment.md)
