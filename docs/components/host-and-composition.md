# Host and Composition

**Last Reviewed:** 2026-12-12

NuciWeb.Geolocation has no host, no composition root, and no dependency-injection container. Composition is performed by the consumer, and the library offers only constructor-based assembly. This document records how the library is composed and how the test projects construct it.

## No host

The library is a class library (`<IsPackable>true</IsPackable>`, no `OutputType`), so it produces an assembly rather than an executable. There is no `Program` entry point, no generic host, and no top-level statements — the architecture tests assert that no file uses top-level statements.

## Composition surface

Assembly happens entirely through the constructors of `GeolocationLookup` (see [Application Services](./application-services.md)). The consumer chooses one of three composition strategies:

```mermaid
graph TB
    subgraph Consumer["Consumer composition"]
        A1["new GeolocationLookup()"]
        A2["new GeolocationLookup(settings)"]
        A3["new GeolocationLookup(settings, httpClient)"]
    end
    HTTP["NuciWeb.HTTP.HttpClientCreator.Create()"]
    A1 --> HTTP
    A2 --> HTTP
    A3 -->|injected| CLIENT["Consumer HttpClient"]
```

| Strategy | Settings origin | Client origin | Use when |
|----------|-----------------|---------------|----------|
| Zero-argument | Library default | `HttpClientCreator.Create()` | Prototyping or default provider. |
| Settings-only | Consumer-supplied | `HttpClientCreator.Create()` | Alternate provider or field set, default transport. |
| Full | Consumer-supplied | Consumer-supplied | Connection pooling, proxies, handlers, caching, or test substitution. |

## Default client creation

When a constructor creates its own client, it delegates to `NuciWeb.HTTP.HttpClientCreator.Create()`. This shared factory applies the NuciWeb family's HTTP conventions (user agent and related defaults). The library never disposes a client it created; because the client is held for the instance lifetime, the consumer controls disposal indirectly by disposing the lookup's lifetime scope.

## Consumer responsibility

| Concern | Owner | Note |
|---------|-------|------|
| Lifetime of `GeolocationLookup` | Consumer | The library registers no hosted service. |
| Lifetime and disposal of an injected `HttpClient` | Consumer | The library disposes only per-call messages and responses. |
| Service registration (DI) | Consumer | The library ships no extension methods such as `AddGeolocation`. |
| Configuration binding | Consumer | Settings are plain objects, not bound from configuration files. |

## Test composition

The test projects compose the library directly:

- Unit tests inject a substitute `HttpMessageHandler` (`RecordingHandler`) through a `new HttpClient(handler)`, capturing the outgoing `RequestUri` and returning canned bodies without network access.
- Integration tests compose a real `HttpClient` against a `LoopbackHttpServer` that listens on `127.0.0.1` on an ephemeral port and returns a canned HTTP response.

Both approaches confirm that constructor injection is the single seam for transport substitution.

## Related documentation

- [Application Services](./application-services.md) — the constructors in detail
- [Configuration](../configuration.md) — settings and defaults
- [Testing](../testing.md) — composition in the test projects
