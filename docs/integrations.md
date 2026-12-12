# Integrations

**Last Reviewed:** 2026-12-12

NuciWeb.Geolocation integrates with one external service by default and with one sibling NuciWeb library for transport. Both are replaceable.

## Outbound integration: geolocation provider

| Aspect | Detail |
|--------|--------|
| Default provider | `ip-api.com` |
| Protocol | HTTP GET (default plain HTTP; HTTPS when `ApiUrl` is overridden) |
| Request | `GET {ApiUrl}{EscapeDataString(ipAddress)}?fields={Fields}` |
| Response | JSON object with `status`, `countryCode`, `country` |
| Configuration | `GeolocationSettings.ApiUrl`, `GeolocationSettings.Fields` |
| Authentication | None by default; add via an injected `HttpClient` if required |
| Failure semantics | Non-success status → `HttpRequestException`; no retry, no fallback |

### Compatible providers

Any endpoint that:
1. accepts `{base}{address}?fields={fields}`, and
2. returns a JSON object with `status`, `countryCode`, and `country` fields (camelCase by web-default matching),

is a drop-in replacement through `ApiUrl`. The library performs no provider-specific branching.

## Inbound integration: `NuciWeb.HTTP`

| Aspect | Detail |
|--------|--------|
| Package | `NuciWeb.HTTP` 1.7.3 |
| Type used | `HttpClientCreator.Create()` |
| Direction | Inbound (the library calls it) |
| Configuration | None; the factory supplies the NuciWeb family defaults |
| Replaced by | Injecting an `HttpClient` through the two-argument constructor |

## Transport boundary

All network behaviour — timeouts, proxies, handlers, default headers, connection pooling, retries at the handler level, and logging — is governed by the `HttpClient`. The library contributes none of it. This is the single most important integration seam.

## Related documentation

- [dependencies.md](./dependencies.md)
- [configuration.md](./configuration.md)
- [components/integration-models.md](./components/integration-models.md)
- [security.md](./security.md)
