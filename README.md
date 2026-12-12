[![Donate](https://img.shields.io/badge/-%E2%99%A5%20Donate-%23ff69b4)](https://hmlendea.go.ro/funding)
[![Build Status](https://github.com/hmlendea/nuciweb.geolocation/actions/workflows/dotnet.yml/badge.svg)](https://github.com/hmlendea/nuciweb.geolocation/actions/workflows/dotnet.yml)
[![Security Scan](https://github.com/hmlendea/nuciweb.geolocation/actions/workflows/security.yml/badge.svg)](https://github.com/hmlendea/nuciweb.geolocation/actions/workflows/security.yml)
[![NuGet](https://img.shields.io/nuget/v/NuciWeb.Geolocation)](https://nuget.org/packages/NuciWeb.Geolocation)
[![License](https://img.shields.io/github/license/hmlendea/nuciweb.geolocation)](https://github.com/hmlendea/nuciweb.geolocation/blob/master/LICENSE)

# NuciWeb.Geolocation

NuciWeb.Geolocation is a .NET 10 library that retrieves the country information that a geolocation provider reports for an IP address.

## 📑 Table of Contents

- [Capabilities](#capabilities)
- [Usage](#usage)
  - [Examples](#examples)
    - [Supply the Settings](#supply-the-settings)
    - [Supply an HTTP Client](#supply-an-http-client)
- [Known Limitations](#known-limitations)
- [Installation](#installation)
  - [Package Manager Installation](#package-manager-installation)
  - [Manual Installation](#manual-installation)
- [Compatibility](#compatibility)
- [Integrations](#integrations)
- [Extensibility](#extensibility)
- [Privacy and Data](#privacy-and-data)
- [Development](#development)
  - [Requirements](#requirements)
  - [Setup](#setup)
  - [Build](#build)
  - [Test](#test)
  - [Continuous Integration](#continuous-integration)
  - [Dependencies](#dependencies)
- [GitHub Actions](#github-actions)
- [Project Structure](#project-structure)
  - [Projects and Packages](#projects-and-packages)
- [Architecture](#architecture)
- [Documentation](#documentation)
- [Code of Conduct](#code-of-conduct)
- [Contributing](#contributing)
- [Security](#security)
- [Support](#support)
- [Project Engagement](#project-engagement)
- [License](#license)

## ✨ Capabilities

- Retrieve the status, ISO country code, and country name that a provider reports for an IP address
- Report whether the provider returned a successful lookup through the `IsSuccessful` indicator
- Target the default `ip-api.com` endpoint or any compatible provider and field set
- Accept a caller-supplied `HttpClient` so that connection pooling, proxying, and handlers remain under the consumer's control
- Propagate cancellation through every lookup

## 🚀 Usage

Look up an IP address with the default settings:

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

### Examples

#### Supply the Settings

```csharp
using NuciWeb.Geolocation;

GeolocationSettings settings = new()
{
  ApiUrl = "http://ip-api.com/json/",
  Fields = "status,countryCode,country"
};

GeolocationLookup lookup = new(settings);
```

The base address and the requested fields are the only provider-specific values the library requires. Each lookup appends the address to the base address and sends the field list as the `fields` query parameter.

#### Supply an HTTP Client

```csharp
using System.Net.Http;

using NuciWeb.HTTP;
using NuciWeb.Geolocation;

HttpClient httpClient = HttpClientCreator.Create();
GeolocationLookup lookup = new(new GeolocationSettings(), httpClient);
```

Supplying the client keeps connection reuse, proxy configuration, and substitution in tests under the consumer's control. Without it, the lookup creates its own client through `HttpClientCreator.Create()`.

## ⚠️ Known Limitations

- Each call performs one HTTP request and the library keeps no cache
- A non-success response from the provider raises `HttpRequestException` rather than returning an unsuccessful result
- The default provider is queried over plain HTTP, so the address leaves the process unencrypted unless the settings are changed
- Provider fields other than `status`, `countryCode`, and `country` are not represented by the result type
- No rate limiting is applied, so consumers remain responsible for adhering to the provider's usage terms

## 📦 Installation

[![Obtain it from NuGet](https://raw.githubusercontent.com/hmlendea/readme-assets/master/badges/stores/nuget.png)](https://nuget.org/packages/NuciWeb.Geolocation)
[![Obtain it from GitHub](https://raw.githubusercontent.com/hmlendea/readme-assets/master/badges/stores/github.png)](https://github.com/hmlendea/nuciweb.geolocation/releases)

### Package Manager Installation

```bash
dotnet add package NuciWeb.Geolocation
```

Or, via the `Package Manager Console`:
```powershell
Install-Package NuciWeb.Geolocation
```

### Manual Installation

Release assets also contain the `.nupkg` package. Download it from the [latest GitHub release](https://github.com/hmlendea/nuciweb.geolocation/releases/latest), place it in a local package-source directory, and reference that directory from the consuming project:

```bash
dotnet add package NuciWeb.Geolocation --source /path/to/package-source
```

## 🧩 Compatibility

| Component | Supported Versions | Notes |
|-----------|--------------------|-------|
| .NET | 10.0 or later | The package targets `net10.0`. |
| NuciWeb.HTTP | 1.7.3 or later | Supplies the `HttpClient` used when none is injected. |

## 🔌 Integrations

| Integration | Compatibility | Purpose | Required |
|-------------|---------------|---------|----------|
| ip-api.com | JSON API over HTTP or HTTPS | Reports the status, country code, and country name of an address | Only as the default provider; any compatible endpoint may be substituted |
| NuciWeb.HTTP | .NET library | Supplies the `HttpClient` used when none is injected | Only for the constructors that create their own client |

## 🧱 Extensibility

The provider contract is content-based rather than type-based: point `GeolocationSettings.ApiUrl` at a compatible endpoint and set `Fields` to the fields it supports. Implement `IGeolocationLookup` when different transport, caching, or provider semantics are required.

| Extension Point | Contract | Purpose |
|-----------------|----------|---------|
| `GeolocationSettings` | Base address and field list | Retarget the lookup without changing code |
| `GeolocationLookup(GeolocationSettings, HttpClient)` | `HttpClient` instance | Control connection handling, proxying, and substitution in tests |
| `IGeolocationLookup` | `Task<GeolocationResult> GetGeolocation(...)` | Replace the implementation entirely |

## 🛡️ Privacy and Data

NuciWeb.Geolocation sends the looked-up address to the configured provider and keeps no local state.

For the detailed description of how the library handles privacy and personal data, see the [Privacy Statement](./PRIVACY.md).

| Data | Purpose | Storage | Retention | Optional |
|------|---------|---------|-----------|----------|
| IP address | Identifies the address whose country is requested | Not stored by the library; transmitted to the configured provider | Not retained; a new request is made per call unless the consumer injects a caching client | No; it is the lookup input |
| Provider response | Supplies the status, country code, and country name | Held in the `GeolocationResult` returned to the caller | Determined by the consumer | No; it is the lookup output |

## 🛠️ Development

### Requirements

- [.NET 10.0 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Git](https://git-scm.com/)

### Setup

```bash
git clone https://github.com/hmlendea/nuciweb.geolocation.git
cd nuciweb.geolocation
dotnet restore NuciWeb.Geolocation.slnx
```

### Build

```bash
dotnet build NuciWeb.Geolocation.slnx --no-restore
```

### Test

```bash
dotnet test NuciWeb.Geolocation.slnx
```

### Continuous Integration

The `.NET` workflow restores dependencies, compiles the solution, and executes all tests for pushes and pull requests targeting `master`. The setup, compilation, and test commands above reproduce those checks locally.

### Dependencies

| Package | Version | Scope | Purpose |
|---------|---------|-------|---------|
| `NuciWeb.HTTP` | 1.7.3 | Runtime | Creates the default `HttpClient` used for provider requests |
| `Microsoft.CodeAnalysis.CSharp` | 5.9.0 | Development | Parses repository sources for the architecture tests |
| `Microsoft.NET.Test.Sdk` | 18.10.1 | Development | Runs the test projects |
| `NUnit` | 5.0.0 | Development | Test framework |
| `NUnit3TestAdapter` | 6.3.1 | Development | Test adapter |
| `TngTech.ArchUnitNET.NUnit` | 0.13.5 | Development | Evaluates the dependency rules |

## ⚙️ GitHub Actions

| Workflow | Purpose | What it does |
|----------|---------|--------------|
| [ .NET ](https://github.com/hmlendea/nuciweb.geolocation/blob/master/.github/workflows/dotnet.yml) | Continuous integration | Restores dependencies, builds the solution, and runs tests for pushes and pull requests targeting `master`. |
| [ GitHub Release ](https://github.com/hmlendea/nuciweb.geolocation/blob/master/.github/workflows/github-release.yml) | GitHub package releases | Creates the NuGet package, uploads it to the published GitHub release, and appends its SHA256 checksum to the release notes. |
| [ NuGet.org Release ](https://github.com/hmlendea/nuciweb.geolocation/blob/master/.github/workflows/nuget-release.yml) | NuGet.org publishing | Creates and publishes the NuGet package for published GitHub releases using OIDC. |
| [ Security ](https://github.com/hmlendea/nuciweb.geolocation/blob/master/.github/workflows/security.yml) | Security scanning | Checks vulnerable dependencies and runs CodeQL analysis for pushes, pull requests, and a weekly schedule. |

## 🗂️ Project Structure

The solution separates the distributable library from its unit, integration, and architecture test projects.

### Projects and Packages

| Project | Type | Purpose |
|---------|------|---------|
| `NuciWeb.Geolocation/NuciWeb.Geolocation.csproj` | .NET library | Implements the public geolocation lookup API |
| `NuciWeb.Geolocation.UnitTests/NuciWeb.Geolocation.UnitTests.csproj` | NUnit unit test project | Verifies request composition, deserialisation, and failure handling |
| `NuciWeb.Geolocation.IntegrationTests/NuciWeb.Geolocation.IntegrationTests.csproj` | NUnit integration test project | Verifies lookups against a loopback HTTP server |
| `NuciWeb.Geolocation.ArchitectureTests/NuciWeb.Geolocation.ArchitectureTests.csproj` | NUnit architecture test project | Verifies dependencies, project structure, and source conventions |

## 🏗️ Architecture

NuciWeb.Geolocation is a single-purpose library that composes a provider request, retrieves the response, and exposes it as a typed result through a narrow abstraction.

See the [Architecture Documentation](./ARCHITECTURE.md) for the system context, principal components, runtime processes, ownership boundaries, dependencies, constraints, and extension points.

## 📚 Documentation

The repository documentation provides a comprehensive, evidence-based guide to the public API, behaviour, architecture, flows, testing, and maintenance of NuciWeb.Geolocation.

| Resource | Description |
|----------|-------------|
| [docs/INDEX.md](./docs/INDEX.md) | Master documentation catalogue and navigation aids |
| [docs/quick-start.md](./docs/quick-start.md) | Getting started with installation and the first lookup |
| [docs/api-reference/INDEX.md](./docs/api-reference/INDEX.md) | Public API type and member reference |
| [docs/architecture.md](./docs/architecture.md) | Detailed architecture complementing `ARCHITECTURE.md` |
| [docs/flows/geolocation-lookup.md](./docs/flows/geolocation-lookup.md) | End-to-end lookup execution flow |
| [docs/testing.md](./docs/testing.md) | Test strategy, suites, and coverage gaps |
| [docs/change-guide.md](./docs/change-guide.md) | Safe modification guide for common changes |

## 📜 Code of Conduct

See the [Code of Conduct](CODE_OF_CONDUCT.md) for the standards of conduct expected in all project spaces.

## 🤝 Contributing

You are welcome to submit any suggestion, feedback, or modification to this project.

When doing so, please:
- Maintain cross-platform compatibility
- Preserve the existing public contract unless a breaking change is intentional
- Submit focused pull requests that conform to the existing code style
- Maintain your branch synchronised with `master`
- Revise the documentation when functionality changes
- Properly test all modifications, including edge cases and error conditions
- Include tests for additional or modified functionality
- Raise a new [issue](https://github.com/hmlendea/nuciweb.geolocation/issues) for problems or suggestions

See the [Contributing Guidelines](./CONTRIBUTING.md) for details on how to report issues, suggest enhancements, and submit changes.

## 🔒 Security

NuciWeb.Geolocation treats the looked-up address as the only sensitive input, keeps no local state, and contacts only the provider configured by the caller.

For information on reporting security vulnerabilities, see the [Security Policy](./SECURITY.md).

## 💬 Support

For support, please [open an issue](https://github.com/hmlendea/nuciweb.geolocation/issues).

## 💝 Project Engagement

Discovered a problem with NuciWeb.Geolocation or have a suggestion for it? [Open an issue](https://github.com/hmlendea/nuciweb.geolocation/issues)!

If you find this project useful, consider [funding it](https://hmlendea.go.ro/funding) or starring ⭐️ it on GitHub!

[![Donate](https://raw.githubusercontent.com/hmlendea/readme-assets/master/donate_generic.png)](https://hmlendea.go.ro/funding)

## 📄 License

This project is being distributed under the `GNU General Public License version 3` or later.
See [LICENSE](./LICENSE) for additional information.