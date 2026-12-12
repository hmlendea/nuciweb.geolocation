# Security

**Last Reviewed:** 2026-12-12

This document complements the root [SECURITY.md](../SECURITY.md). It covers the library's security model, its threats, and the mitigations the library does and does not provide.

## Security model

NuciWeb.Geolocation is a thin transport wrapper. Its security posture is dominated by two facts:

1. The looked-up IP address is the only sensitive value it handles.
2. All transport security is delegated to the `HttpClient` the consumer supplies (or accepts as the default).

## Assets and threats

| Asset | Threat | Mitigation in library | Residual risk |
|-------|--------|-----------------------|---------------|
| IP address (personal data) | Interception in transit | None by default (plain HTTP) | Consumer must override `ApiUrl` with HTTPS. |
| IP address | Disclosure to a third-party provider | None by default | Consumer selects a trusted provider. |
| Provider response | Spoofing or tampering | TLS when HTTPS is used | Depends on the consumer's client. |
| Request URL | Injection via the address | `Uri.EscapeDataString` escapes the address | Low; the field list is appended verbatim and is consumer-controlled. |
| Credentials | Exposure | The library stores none | None; credentials are the client's concern. |

## Default plain-HTTP warning

The default `GeolocationSettings.ApiUrl` is `http://ip-api.com/json/`, which is plain HTTP. Every lookup sent with the default settings transmits the IP address unencrypted. This is disclosed in [configuration.md](./configuration.md), [api-reference/geolocation-settings.md](./api-reference/geolocation-settings.md), and the root [PRIVACY.md](../PRIVACY.md). Consumers requiring confidentiality must set `ApiUrl` to an HTTPS endpoint.

## Input safety

- The address is escaped with `Uri.EscapeDataString` before it is concatenated into the URL, preventing path or query injection through the address value.
- The address is validated (`ThrowIfNullOrWhiteSpace`) before any network access.
- The provider response is deserialised with `System.Text.Json` rather than a permissive parser; the result type is a fixed, closed shape that ignores unknown fields.

## No secrets

The library embeds no credentials, tokens, API keys, or certificates, and reads no secret store. A provider that requires an API key must receive it through the injected `HttpClient` (for example, a default request header set by the consumer).

## No authentication or authorisation

The library neither authenticates nor authorises. It makes no access-control decisions and enforces no policy on which countries are acceptable.

## Logging and data leakage

The library logs nothing, so it cannot leak data through logs. It also stores nothing, so there is no at-rest exposure.

## Dependency and supply-chain security

The repository runs automated scanning — vulnerable-dependency detection and CodeQL analysis — on pushes, pull requests, and a weekly schedule. See [build-and-deployment.md](./build-and-deployment.md) and the root [SECURITY.md](../SECURITY.md). The single runtime dependency (`NuciWeb.HTTP`) is part of the same package family.

## Reporting

Report vulnerabilities through the channels in the root [SECURITY.md](../SECURITY.md). Do not open a public issue for a suspected vulnerability.

## Related documentation

- [integrations.md](./integrations.md)
- [logging.md](./logging.md)
- [data-model.md](./data-model.md)
- Root [PRIVACY.md](../PRIVACY.md) and [SECURITY.md](../SECURITY.md)
