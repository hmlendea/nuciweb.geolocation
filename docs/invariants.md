# Invariants

**Last Reviewed:** 2026-12-12

This document records the invariants the repository must preserve. Each is stated as a rule, its basis, and how it is verified.

## System-wide invariants

| Invariant | Basis | Verification |
|-----------|-------|--------------|
| No persistent state | The library writes nothing to disk or cache. | Source inspection; no I/O or cache types. |
| No caching | Every lookup performs a request. | Unit test sends a request per call. |
| No retries | Failures propagate immediately. | Source inspection; single `GetAsync`. |
| No telemetry | No usage data is collected or sent. | No logging or metrics dependencies. |
| No secrets | No credentials or tokens are embedded. | Source inspection; architecture tests. |
| Validation precedes network access | Invalid input never reaches the provider. | Unit tests for null and blank addresses. |
| The URL always carries `fields` | Request shape is stable. | Unit test asserting the exact `RequestUri`. |
| A successful return is never `null` | A null deserialisation raises. | Source guard; `InvalidOperationException`. |
| At most one exception per call | Each step throws or continues. | Source inspection of the linear flow. |

## Public API invariants

| Invariant | Detail |
|-----------|--------|
| Namespace | All public types reside in `NuciWeb.Geolocation`. |
| Surface | Exactly `IGeolocationLookup`, `GeolocationLookup`, `GeolocationResult`, `GeolocationSettings`. |
| Sealing | `GeolocationLookup`, `GeolocationResult`, and `GeolocationSettings` are sealed. |
| No friend assemblies | The assembly declares no `InternalsVisibleTo`. |
| Interface members | `IGeolocationLookup` exposes the two `GetGeolocation` overloads. |
| Result members | `Status`, `CountryCode`, `Country`, and `IsSuccessful`. |
| Settings members | `ApiUrl` and `Fields`. |

## Compatibility contracts

| Contract | Invariant | Change policy |
|----------|-----------|---------------|
| `IGeolocationLookup` | Method names, parameters, and return types remain stable. | A change requires a major version increment. |
| `GeolocationResult` | Property names remain stable. | Added properties are compatible; renames and removals are breaking. |
| Request URL shape | `{ApiUrl}{escaped}?fields={Fields}`. | A change requires provider-settings review. |
| Serialisation mapping | camelCase provider fields map to result properties. | A provider field rename breaks the mapping. |
| Default provider | `ApiUrl` default remains `http://ip-api.com/json/`. | A change alters the default outbound destination. |

## Coding-convention invariants (enforced by architecture tests)

| Invariant |
|-----------|
| One top-level type per file, named after the file. |
| Block namespaces; no file-scoped namespaces, no global usings, no regions, no `#nullable`. |
| No `var`; explicit types everywhere. |
| No ternary expressions, no `??`, no tuples, no top-level statements. |
| No `ref`/`out` parameters and no optional parameters. |
| All control-flow bodies braced. |
| Null comparisons use `is null` / `is not null`. |
| Caught exceptions are rethrown bare; empty catches are documented. |
| At most seven parameters per method. |
| Conditions exceeding 72 characters place one clause per line; parameter lists exceeding 96 characters wrap. |
| Expression bodies place the arrow at the start of the continuation line. |
| Members ordered fields → properties → events → constructors → methods. |
| Fields grouped constants → static readonly → static mutable → instance readonly → instance mutable, ordered by accessibility. |
| Boolean names avoid `flag`, `check`, and `result`. |
| Public production members are documented and return `IEnumerable<T>` rather than a concrete collection. |

## Related documentation

- [architecture.md](./architecture.md)
- [testing.md](./testing.md)
- [design-decisions.md](./design-decisions.md)
- Root [ARCHITECTURE.md](../ARCHITECTURE.md)
