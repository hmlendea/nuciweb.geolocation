# Architecture

**Last Reviewed:** 2026-12-12
**Complements:** [ARCHITECTURE.md](../ARCHITECTURE.md)

## Repository Purpose

NuciWeb.Geolocation is a utility library for .NET 10 applications that retrieves the country information that a geolocation provider reports for an IP address. It provides:

- A single lookup service behind an `IGeolocationLookup` abstraction
- Configurable provider base address and requested field list
- A typed `GeolocationResult` exposing status, country code, country name, and success state
- Optional injection of an `HttpClient` for transport control

The library is consumed as a NuGet package (`NuciWeb.Geolocation`) and targets .NET 10.0.

## Architectural Decomposition

The library follows a **utility library** architectural style with three boundaries:

```mermaid
graph TB
    subgraph API["Public API Layer"]
        GL["GeolocationLookup<br/>Composes, requests, maps"]
        GR["GeolocationResult<br/>Lookup outcome"]
        GS["GeolocationSettings<br/>Base address, fields"]
    end

    subgraph Abstractions["Abstraction Layer"]
        IGL["IGeolocationLookup<br/>Lookup contract"]
    end

    subgraph External["External Dependencies"]
        HTTP["NuciWeb.HTTP<br/>HttpClientCreator"]
        SYS["System.Net.Http<br/>HttpClient"]
        JSON["System.Text.Json<br/>JsonSerializer"]
    end

    GL -->|implements| IGL
    GL -->|produces| GR
    GL -->|reads| GS
    GL -->|creates default client| HTTP
    GL -->|uses| SYS
    GL -->|deserialises| JSON
```

## Principal Capabilities

| Capability | Entry Point | Implementation | External Integration |
|------------|-------------|----------------|----------------------|
| Country lookup | `GeolocationLookup.GetGeolocation(string)` | URL composition and JSON mapping | ip-api.com by default |
| Cancellable lookup | `GetGeolocation(string, CancellationToken)` | Token forwarded to `GetAsync` | Provider request |
| Transport control | `GeolocationLookup(GeolocationSettings, HttpClient)` | Caller-supplied client | Any compatible provider |
| Provider targeting | `GeolocationSettings` | Base address and field list | Any compatible provider |

## Component Relationships

- **Single entry point:** `GeolocationLookup` is the only public service; the data types cross the boundary but contain no logic beyond `IsSuccessful`.
- **Inversion of Control:** `IGeolocationLookup` is the consumer-facing contract, and `HttpClient` is optionally injected.
- **Sealed implementation:** `GeolocationLookup` is sealed; extension occurs through the interface or through settings rather than inheritance.
- **No cross-component state:** The library keeps no cache, no static state, and no logging.

## Dependency Direction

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
    GL -->|implements| IGL
    GL -->|produces| GR
    GL -->|reads| GS
    GL -->|creates default client| HTTP
    GL -->|uses| Framework
```

## Runtime Topology

- **Single-process:** The library executes inside the consuming application.
- **No background services:** Every lookup is a method call that completes or fails.
- **Lazy initialisation:** Construction acquires the client; each lookup is independent.
- **No shutdown cleanup:** No timers, caches, or disposable state persist across calls.

## Major State

| State | Owner | Storage | Lifecycle |
|-------|-------|---------|-----------|
| Settings | `GeolocationLookup` | Instance field | Instance lifetime |
| HTTP client | `GeolocationLookup`, or the consumer | Instance field or consumer-owned reference | Instance lifetime when created internally |
| Lookup result | Caller | Returned `GeolocationResult` | Caller-defined |

## Major Integrations

| Integration | Direction | Protocol | Data |
|-------------|-----------|----------|------|
| ip-api.com (default) | Outbound | HTTP/HTTPS GET with a `fields` query parameter | IP address and requested fields |
| NuciWeb.HTTP | Inbound | Static factory | Configured `HttpClient` |

## System-Wide Invariants

1. **No persistent state:** Nothing is written to disk.
2. **No caching:** Every lookup performs a request.
3. **No retries:** Failures propagate immediately.
4. **CamelCase mapping:** Response fields map through web-default serialisation.
5. **No telemetry:** No usage data is collected or transmitted.
6. **No secrets:** No credentials or tokens are embedded or transmitted.

## Complementary Documentation

- [Root ARCHITECTURE.md](../ARCHITECTURE.md) — high-level architecture overview
- [repository-overview.md](./repository-overview.md) — purpose, scope, and entry points
- [repository-structure.md](./repository-structure.md) — source tree layout