# NuciWeb.Geolocation Architecture

This document describes the current architecture of NuciWeb.Geolocation, a lightweight .NET library that retrieves the country information that a geolocation provider reports for an IP address. It covers the shipped library and its accompanying test projects, and it records the implemented design rather than a target design.

## 📑 Table of Contents

- [Purpose](#purpose)
- [System Context](#system-context)
- [Architectural Style](#architectural-style)
- [Runtime Process](#runtime-process)
- [Components](#components)
- [Data Architecture](#data-architecture)
- [Interfaces and Integrations](#interfaces-and-integrations)
- [Key Processes](#key-processes)
  - [Geolocation Lookup](#geolocation-lookup)
- [Cross-Cutting Concerns](#cross-cutting-concerns)
  - [Security and Privacy](#security-and-privacy)
  - [Error Handling](#error-handling)
  - [Observability](#observability)
  - [Configuration](#configuration)
  - [Concurrency and Resource Use](#concurrency-and-resource-use)
- [Dependency Direction and Rules](#dependency-direction-and-rules)
- [External Dependencies](#external-dependencies)
- [Deployment and Operations](#deployment-and-operations)
- [Compatibility Contracts](#compatibility-contracts)
- [Testing and Verification](#testing-and-verification)
- [Design Constraints](#design-constraints)
- [Source Map](#source-map)
- [Related Documentation](#related-documentation)

## 🎯 Purpose

NuciWeb.Geolocation has a single responsibility: translate an IP address into the country information reported by a geolocation provider. It composes a provider request, performs one HTTP call, deserialises the response, and exposes the result through a narrow abstraction that consuming applications can depend on.

The library is distributed as the `NuciWeb.Geolocation` NuGet package, targets .NET 10.0, and is intended for .NET developers who need provider-backed country detection without reimplementing request composition and response mapping. It deliberately excludes caching, rate limiting, retries, and policy decisions such as which countries to allow, leaving those concerns to the consuming application.

## 🌐 System Context

NuciWeb.Geolocation sits between a consuming application and a geolocation provider. The application supplies the address and, optionally, an `HttpClient`; the library forms a request, calls the provider, and returns a typed result.

```mermaid
graph LR
    A[Consuming Application] -->|GetGeolocation(ipAddress)| B[NuciWeb.Geolocation]
    B -->|HttpClient from NuciWeb.HTTP| C[NuciWeb.HTTP]
    B -->|GET /json/{address}?fields=...| D[Geolocation Provider]
    D -->|JSON status, countryCode, country| B
    B -->|GeolocationResult| A
```

The principal external boundaries are:

- **Consuming Application:** Supplies the IP address, the `GeolocationSettings`, and optionally an `HttpClient`; consumes the `GeolocationResult` and owns all subsequent policy decisions.
- **NuciWeb.HTTP:** Supplies the default `HttpClient` through `HttpClientCreator.Create()` when the consumer does not inject one.
- **Geolocation Provider (ip-api.com by default):** Receives the address and the requested field list and returns a JSON body from which the status, country code, and country name are read.

## 🏗️ Architectural Style

NuciWeb.Geolocation is a **utility library** organised as a single stateful service behind a narrow interface. The design favours composition and explicit injection over global state.

```mermaid
graph TB
    subgraph API["Public API Layer"]
        GL["GeolocationLookup<br/>(sealed service)"]
        GR["GeolocationResult<br/>(result model)"]
        GS["GeolocationSettings<br/>(settings)"]
    end

    subgraph Abstractions["Abstraction Layer"]
        IGL["IGeolocationLookup<br/>(interface)"]
    end

    subgraph External["External Dependencies"]
        HTTP["NuciWeb.HTTP<br/>HttpClientCreator"]
        SYS["System.Net.Http<br/>HttpClient"]
        JSON["System.Text.Json<br/>JsonSerializer"]
    end

    GL -->|implements| IGL
    GL -->|uses| GR
    GL -->|reads| GS
    GL -->|creates default client| HTTP
    GL -->|sends request| SYS
    GL -->|deserialises| JSON
```

The principal architecture boundaries are:

- **Public API Boundary:** `GeolocationLookup` is the only entry point; `GeolocationResult` and `GeolocationSettings` carry data across it.
- **Abstraction Boundary:** `IGeolocationLookup` decouples the consumer from the concrete implementation, permitting substitution in tests and alternative implementations.
- **External Boundary:** All transport is delegated to `System.Net.Http.HttpClient`, with the default instance created through `NuciWeb.HTTP`.

## 🔄 Runtime Process

A lookup is a short, single-request process. Construction resolves settings and acquires an `HttpClient`, and each call composes a URL, performs the request, and maps the response.

```mermaid
flowchart TD
    A["Consumer constructs<br/>GeolocationLookup(settings, httpClient)"]
    B{HttpClient supplied?}
    C["Use injected client"]
    D["Create via HttpClientCreator.Create()"]
    E["Consumer calls<br/>GetGeolocation(ipAddress)"]
    F["Validate the address<br/>ThrowIfNullOrWhiteSpace"]
    G["Build URL:<br/>ApiUrl + escaped address + ?fields="]
    H["httpClient.GetAsync(url)"]
    I{"Response successful?"}
    J["Throw HttpRequestException<br/>via EnsureSuccessStatusCode"]
    K["Read JSON body"]
    L["Deserialize to GeolocationResult"]
    M{"Result null?"}
    N["Throw InvalidOperationException"]
    O["Return GeolocationResult"]

    A --> B
    B -->|yes| C
    B -->|no| D
    C --> E
    D --> E
    E --> F
    F --> G
    G --> H
    H --> I
    I -->|no| J
    I -->|yes| K
    K --> L
    L --> M
    M -->|yes| N
    M -->|no| O
```

The principal runtime sequence is:

1. The consumer constructs `GeolocationLookup` with settings and, optionally, an `HttpClient`; when no client is supplied, the constructor creates one through `HttpClientCreator.Create()`.
2. The consumer calls `GetGeolocation(ipAddress)`, optionally supplying a cancellation token.
3. The address is validated, the request URL is composed from the base address, the escaped address, and the field list, and the request is sent.
4. A non-success response raises `HttpRequestException`; a successful response body is deserialised, and a null result raises `InvalidOperationException`.
5. The `GeolocationResult` is returned to the caller.

## 🧩 Components

| Component | Responsibility | Principal Dependencies | Lifetime or Ownership |
|-----------|----------------|------------------------|-----------------------|
| `GeolocationLookup` | Composes provider requests, performs the lookup, and maps the response to a typed result | `HttpClient`, `GeolocationSettings`, `System.Text.Json`, `NuciWeb.HTTP` | Instance; created per consumer, holds the settings and client for its lifetime |
| `IGeolocationLookup` | Defines the lookup contract so consumers and tests depend on an abstraction | None | Owned by implementations |
| `GeolocationResult` | Carries the provider status, country code, and country name across the API boundary | None | Instance; created per lookup and owned by the caller |
| `GeolocationSettings` | Supplies the provider base address and the requested field list | None | Instance; supplied at construction |

## 💾 Data Architecture

The library holds no persistent state. The only state it owns is the settings and the HTTP client captured by an instance; every other value is transient within a call.

```mermaid
graph LR
    A["IP address (input)"] --> B["URL composition"]
    C["GeolocationSettings"] --> B
    B --> D["HTTP request"]
    D --> E["JSON response body"]
    E --> F["Deserialisation"]
    F --> G["GeolocationResult (output)"]
```

| Data or Store | Owner | Representation and Storage | Lifecycle or Consistency |
|---------------|-------|----------------------------|--------------------------|
| `GeolocationSettings` | `GeolocationLookup` | In-memory object captured at construction; base address and field list | Fixed for the lifetime of the instance |
| `HttpClient` | Consumer, or `NuciWeb.HTTP` when not injected | In-memory reference; the library neither pools nor disposes a client it did not create | Lifetimes to the instance, or to the consumer when injected |
| `GeolocationResult` | Caller | In-memory object deserialised from the provider response | Created per call; no caching or invalidation |

## 🔌 Interfaces and Integrations

| Interface or Integration | Direction | Contract | Owner | Failure Semantics |
|--------------------------|-----------|----------|-------|-------------------|
| `IGeolocationLookup` | Inbound | `Task<GeolocationResult> GetGeolocation(string)` and a cancellation-token overload | `GeolocationLookup` | Propagates validation, transport, and deserialisation failures to the caller |
| Geolocation provider (ip-api.com by default) | Outbound | HTTP GET to `{ApiUrl}{address}?fields={Fields}`; JSON response | `GeolocationLookup` | Non-success status raises `HttpRequestException`; the library performs no retry or fallback |
| `HttpClientCreator` (`NuciWeb.HTTP`) | Inbound | Static factory returning a configured `HttpClient` | `NuciWeb.HTTP` | Exceptions propagate to the caller |

## 🔀 Key Processes

### Geolocation Lookup

```mermaid
sequenceDiagram
    participant Consumer
    participant Lookup as GeolocationLookup
    participant Client as HttpClient
    participant Provider as Geolocation Provider

    Consumer->>Lookup: GetGeolocation(ipAddress, cancellationToken)
    Lookup->>Lookup: Validate the address
    Lookup->>Lookup: Compose the request URL
    Lookup->>Client: GetAsync(url, cancellationToken)
    Client->>Provider: HTTP GET
    Provider-->>Client: JSON response
    Client-->>Lookup: HttpResponseMessage
    Lookup->>Lookup: EnsureSuccessStatusCode
    Lookup->>Lookup: Deserialise to GeolocationResult
    Lookup-->>Consumer: GeolocationResult
```

The lookup is synchronous in intent and asynchronous in implementation. Validation happens before any network call, so a null or blank address fails fast. The response is deserialised with web-default options so that camelCase provider fields map to the properties without attributes. When the response succeeds but deserialises to null, the lookup raises `InvalidOperationException` rather than returning a misleading result.

## 🧵 Cross-Cutting Concerns

### Security and Privacy

The library treats the looked-up address as its only sensitive input. It stores no credentials, reads no secrets, and performs no logging. All transport security is governed by the `HttpClient` the consumer supplies; the default provider is queried over plain HTTP, so consumers that require confidentiality must supply an encrypted endpoint. No policy decisions about permitted or denied countries are made here.

### Error Handling

Failures originate at three points. Argument validation raises `ArgumentException` for a null or blank address. Transport and status failures surface as `HttpRequestException` through `EnsureSuccessStatusCode`, preserving the underlying cause. A null deserialisation result raises `InvalidOperationException`. The library never swallows an exception and never retries, leaving recovery to the caller.

### Observability

No logs, metrics, traces, or health signals are emitted. Consumers that require visibility inject an `HttpClient` with logging handlers or wrap the lookup, because the library offers no diagnostic surface of its own.

### Configuration

| Configuration Area | Source | Responsibility | Supersede or Secret Policy |
|--------------------|--------|----------------|----------------------------|
| Provider base address | `GeolocationSettings.ApiUrl` | Selects the endpoint contacted for each lookup | Supplied at construction; no configuration file or environment source is read |
| Requested fields | `GeolocationSettings.Fields` | Selects the response fields the provider returns | Supplied at construction; no secret handling applies |
| HTTP client | Constructor argument, or `HttpClientCreator.Create()` | Governs transport, proxies, handlers, and timeouts | The injected client supersedes the default |

### Concurrency and Resource Use

`GeolocationLookup` holds only immutable settings and a shared `HttpClient` reference, so concurrent calls do not contend on shared mutable state. The library creates a client only when none is injected, and it disposes only the message and response it creates per call; ownership of an injected client remains with the consumer. There is no backpressure or throttling, so callers that issue many lookups are responsible for pacing and for the provider's usage limits.

## 🧭 Dependency Direction and Rules

```mermaid
graph TD
    Consumer["Consuming Application"]
    IGL["IGeolocationLookup"]
    GL["GeolocationLookup"]
    GR["GeolocationResult"]
    GS["GeolocationSettings"]
    HTTP["NuciWeb.HTTP"]
    Framework["System.Net.Http<br/>System.Text.Json"]

    Consumer -->|depends on| IGL
    Consumer -->|reads| GR
    Consumer -->|supplies| GS
    Consumer -->|may inject| Framework
    GL -->|implements| IGL
    GL -->|produces| GR
    GL -->|reads| GS
    GL -->|creates default client| HTTP
    GL -->|uses| Framework
```

The principal dependency rules are:

- **Acyclic Graph:** All dependencies flow inward to the library; no production type depends on a test type.
- **Abstraction-First API:** Consumers depend on `IGeolocationLookup` and the data types, not on transport details.
- **Sealed Implementation:** `GeolocationLookup` is sealed to signal that extension happens through `IGeolocationLookup` rather than inheritance.
- **Inversion of Control:** The `HttpClient` is injected where control is required and otherwise acquired through `NuciWeb.HTTP`.
- **Prohibited Coupling:** The production assembly must not reference test frameworks, and the production project must not reference a test project.

## 📦 External Dependencies

| Dependency | Responsibility | Integration Boundary | Architectural Consequence |
|------------|----------------|----------------------|---------------------------|
| `NuciWeb.HTTP` | Supplies the default `HttpClient` | `GeolocationLookup` constructors that create their own client | Pins the transport to the shared HTTP conventions of the NuciWeb family; consumers may inject their own client instead |
| `System.Net.Http` (`HttpClient`) | Performs the provider request | `GeolocationLookup.GetGeolocation` | Transport behaviour, proxying, and timeouts are governed by the consumer-supplied client |
| `System.Text.Json` (`JsonSerializer`) | Deserialises the provider response | `GeolocationLookup.GetGeolocation` | Response mapping depends on the provider's camelCase field names |

## 🚀 Deployment and Operations

| Concern | Current Design | Architectural Consequence |
|---------|----------------|---------------------------|
| **Package Model** | NuGet package targeting .NET 10.0; no application host | The library is embedded in the consumer; versioning is semantic |
| **Persistent State** | None | No migration, backup, or recovery obligations |
| **Process Topology** | Single in-process library | No background services or long-lived processes |
| **Configuration** | Constructor-supplied settings and client | No configuration file, environment variable, or secret store is read |
| **Scaling** | Not applicable; the library operates within the consumer's process | Connection reuse and pacing are the consumer's responsibility |
| **Startup and Shutdown** | Lazy; construction acquires the client and each call is independent | No shutdown cleanup is required |
| **Observability** | None | Consumers supply their own diagnostics |
| **Failure Recovery** | Failures propagate to the caller | Retry, circuit-breaking, and fallback are consumer concerns |

## 🛡️ Compatibility Contracts

| Contract | Owner | Invariant | Verification | Change Policy |
|----------|-------|-----------|--------------|---------------|
| `IGeolocationLookup` members | `NuciWeb.Geolocation` | Method names, parameters, and return types remain stable | Unit and architecture tests | A breaking change requires a major version increment |
| `GeolocationResult` property names | `NuciWeb.Geolocation` | `Status`, `CountryCode`, `Country`, and `IsSuccessful` remain stable | Unit tests | Added properties are compatible; renames and removals are breaking |
| Request URL shape | `NuciWeb.Geolocation` | Base address, escaped address, and `fields` query parameter | Unit test asserting the composed URI | A change in shape requires provider-settings review |
| Serialisation field mapping | `NuciWeb.Geolocation` | camelCase provider fields map to result properties | Unit test deserialising a representative response | A provider field rename is a breaking change for the mapping |

## ✅ Testing and Verification

The solution separates unit, integration, and architecture verification.

- `NuciWeb.Geolocation.UnitTests` verifies request composition, response deserialisation, and failure handling with a substitute `HttpClient` handler.
- `NuciWeb.Geolocation.IntegrationTests` verifies a lookup against a loopback HTTP server, exercising the real transport stack without external network access.
- `NuciWeb.Geolocation.ArchitectureTests` verifies the public type surface, dependency boundaries, project and solution conventions, and source-file conventions through Roslyn analysis and ArchUnit.NET.

Material coverage gaps:

- The architecture tests verify structural conventions, not runtime behaviour, so provider-specific JSON quirks and network conditions rely on the unit and integration tests.
- No tests assert behaviour against the live default provider, because those tests would depend on an external service.

Execute the principal automated verification with:

```bash
dotnet test NuciWeb.Geolocation.slnx
```

## ⚠️ Design Constraints

- **Single provider, single request:** Every lookup performs exactly one HTTP request and keeps no cache, so callers that repeat lookups incur repeated network cost.
- **Fail-open by omission:** The library reports provider failures as exceptions rather than as an unsuccessful result, so callers that prefer a default country on failure must handle the exception themselves.
- **Plain-HTTP default:** The default provider is queried over HTTP, so confidentiality depends on the consumer overriding `ApiUrl`.
- **No policy:** Allowed and denied country decisions, registration exemptions, and anonymisation checks belong to the consumer, keeping this library narrowly scoped.
- **CamelCase coupling:** Response mapping assumes the provider's field names follow camelCase web defaults.

## 🗺️ Source Map

| Area | Path |
|------|------|
| Library project | `NuciWeb.Geolocation/` |
| Unit tests | `NuciWeb.Geolocation.UnitTests/` |
| Integration tests | `NuciWeb.Geolocation.IntegrationTests/` |
| Architecture tests | `NuciWeb.Geolocation.ArchitectureTests/` |
| Solution | `NuciWeb.Geolocation.slnx` |

## 📚 Related Documentation

- [docs/architecture.md](docs/architecture.md) — detailed architecture complementing this document.
- [docs/repository-overview.md](docs/repository-overview.md) — purpose, scope, and entry points.
- [docs/repository-structure.md](docs/repository-structure.md) — source tree layout and naming conventions.
- [SECURITY.md](SECURITY.md) — vulnerability reporting and supported versions.
- [PRIVACY.md](PRIVACY.md) — data handling and external processing.