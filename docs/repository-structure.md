# Repository Structure

**Last Reviewed:** 2026-12-12

## Source Tree Layout

```
nuciweb.geolocation/
├── .github/
│   ├── FUNDING.yml                 # Funding configuration
│   └── workflows/
│       ├── dotnet.yml              # Continuous integration
│       ├── github-release.yml      # GitHub package releases
│       ├── nuget-release.yml       # NuGet.org publishing
│       └── security.yml            # Security scanning
├── docs/
│   ├── INDEX.md                    # Documentation index
│   ├── architecture.md             # Detailed architecture
│   ├── repository-overview.md      # Purpose, scope, entry points
│   └── repository-structure.md     # This file
├── NuciWeb.Geolocation/                    # Main library project
│   ├── GeolocationLookup.cs                # Lookup implementation
│   ├── IGeolocationLookup.cs               # Lookup contract
│   ├── GeolocationResult.cs                # Result model
│   ├── GeolocationSettings.cs              # Settings model
│   └── NuciWeb.Geolocation.csproj          # Project file (net10.0)
├── NuciWeb.Geolocation.UnitTests/          # Unit test project
│   ├── GeolocationLookupTests.cs           # Lookup unit tests
│   └── NuciWeb.Geolocation.UnitTests.csproj
├── NuciWeb.Geolocation.IntegrationTests/   # Integration test project
│   ├── GeolocationLookupIntegrationTests.cs
│   ├── LoopbackHttpServer.cs
│   └── NuciWeb.Geolocation.IntegrationTests.csproj
├── NuciWeb.Geolocation.ArchitectureTests/  # Architecture test project
│   └── NuciWeb.Geolocation.ArchitectureTests.csproj
├── NuciWeb.Geolocation.slnx                # SDK-style solution file
├── README.md                               # Project overview and usage
├── ARCHITECTURE.md                         # High-level architecture
├── SECURITY.md                             # Security policy
├── PRIVACY.md                              # Privacy policy
├── CONTRIBUTING.md                         # Contribution guidelines
├── CODE_OF_CONDUCT.md                      # Community conduct
├── LICENSE                                 # GPL-3.0-or-later licence
└── .gitignore                              # Git ignore rules
```

## Module Organisation

### NuciWeb.Geolocation (Main Library)

| File | Type | Responsibility |
|------|------|----------------|
| `GeolocationLookup.cs` | Sealed class | Public API: composes requests, performs lookups, maps responses |
| `IGeolocationLookup.cs` | Interface | Abstraction: lookup contract |
| `GeolocationResult.cs` | Sealed class | Data: status, country code, country name, success state |
| `GeolocationSettings.cs` | Sealed class | Configuration: provider base address and field list |

**Namespace:** `NuciWeb.Geolocation` for all types

### NuciWeb.Geolocation.UnitTests (Test Project)

| File | Type | Responsibility |
|------|------|----------------|
| `GeolocationLookupTests.cs` | Test class | Request composition, deserialisation, and failure handling |

**Namespace:** `NuciWeb.Geolocation.UnitTests`

### NuciWeb.Geolocation.IntegrationTests (Test Project)

| File | Type | Responsibility |
|------|------|----------------|
| `GeolocationLookupIntegrationTests.cs` | Test class | Lookups against a loopback HTTP server |
| `LoopbackHttpServer.cs` | Test double | Minimal loopback provider |

**Namespace:** `NuciWeb.Geolocation.IntegrationTests`

### NuciWeb.Geolocation.ArchitectureTests (Test Project)

| File | Type | Responsibility |
|------|------|----------------|
| `GeolocationArchitectureTests.cs` | Test class | Public type surface and dependency boundaries |
| `ProductionArchitecture.cs` | Helper | Loads the production assembly for ArchUnit.NET |
| Additional fixtures | Test classes | Source, project, and solution convention enforcement |

**Namespace:** `NuciWeb.Geolocation.ArchitectureTests`

## Project Files

### NuciWeb.Geolocation.csproj

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <RootNamespace>NuciWeb.Geolocation</RootNamespace>
    <LangVersion>latest</LangVersion>
    <Nullable>enable</Nullable>
    <IsPackable>true</IsPackable>
    <Description>IP geolocation lookup wrapper</Description>
    <ImplicitUsings>disable</ImplicitUsings>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="NuciWeb.HTTP" Version="1.7.3" />
  </ItemGroup>
</Project>
```

### NuciWeb.Geolocation.slnx

```xml
<Solution>
  <Project Path="NuciWeb.Geolocation/NuciWeb.Geolocation.csproj" />
  <Project Path="NuciWeb.Geolocation.ArchitectureTests/NuciWeb.Geolocation.ArchitectureTests.csproj" />
  <Project Path="NuciWeb.Geolocation.IntegrationTests/NuciWeb.Geolocation.IntegrationTests.csproj" />
  <Project Path="NuciWeb.Geolocation.UnitTests/NuciWeb.Geolocation.UnitTests.csproj" />
</Solution>
```

## Naming Conventions

| Element | Convention |
|---------|------------|
| Project directories | PascalCase (`NuciWeb.Geolocation`) |
| Source files | PascalCase matching type name (`GeolocationLookup.cs`) |
| Test files | `{TypeName}Tests.cs` |
| Documentation files | kebab-case (`repository-overview.md`) |
| Namespaces | PascalCase matching project (`NuciWeb.Geolocation`) |

## Build Artifacts (Ignored)

```
bin/
obj/
*.nupkg
*.snupkg
```

## Related Documentation

- [Repository Overview](./repository-overview.md) — purpose, scope, entry points
- [Architecture](./architecture.md) — detailed architecture