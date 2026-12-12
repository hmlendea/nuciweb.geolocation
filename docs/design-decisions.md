# Design Decisions

**Last Reviewed:** 2026-12-12

This document records the notable design choices in NuciWeb.Geolocation and the reasoning visible in the code and tests. Each entry states the decision, the evidence, and the trade-off.

## 1. A single service behind a narrow interface

**Decision:** Expose one class (`GeolocationLookup`) and one interface (`IGeolocationLookup`) rather than a family of types.

**Evidence:** The production namespace contains exactly four public types; the architecture tests assert this surface.

**Rationale:** The library does one thing. A narrow surface keeps the contract stable and easy to substitute.

**Trade-off:** Less granular; a consumer wanting partial behaviour must implement the whole interface.

## 2. Sealed classes

**Decision:** Seal `GeolocationLookup`, `GeolocationResult`, and `GeolocationSettings`.

**Evidence:** The architecture tests require eligible production classes to be sealed.

**Rationale:** Extension is intended through the interface and through settings, not through inheritance. Sealing makes that explicit and permits the compiler to devirtualise.

**Trade-off:** Consumers cannot derive to override behaviour; they must implement the interface.

## 3. Constructor injection of `HttpClient`

**Decision:** Allow an `HttpClient` to be injected, defaulting to `HttpClientCreator.Create()`.

**Evidence:** The three public constructors; the two-argument constructor performs no client creation.

**Rationale:** Transport behaviour (pooling, proxies, handlers, logging, test substitution) belongs to the consumer. Injection is the seam for all of it.

**Trade-off:** Consumers that use the default constructor accept the family defaults with no per-instance control.

## 4. Plain-HTTP default provider

**Decision:** Default `ApiUrl` to `http://ip-api.com/json/`.

**Evidence:** The `GeolocationSettings.ApiUrl` initialiser.

**Rationale:** The default targets a public, key-free provider so the library works out of the box.

**Trade-off:** The address leaves the process unencrypted by default, which is a deliberate, documented limitation rather than an oversight.

## 5. Web-default JSON serialisation

**Decision:** Use `JsonSerializerDefaults.Web` and a single cached `JsonSerializerOptions`.

**Evidence:** The `static readonly SerializerOptions` field; no JSON attributes on `GeolocationResult`.

**Rationale:** Web defaults map camelCase provider fields to PascalCase properties without attributes, keeping the model attribute-free. Caching the options avoids re-creating them per call.

**Trade-off:** The mapping assumes camelCase; a provider using a different convention would need attributes or a custom options object.

## 6. Fail with exceptions, not with a sentinel result

**Decision:** Raise exceptions for transport, status, and empty-body failures rather than returning a "not found" result.

**Evidence:** `EnsureSuccessStatusCode()` and the null guard throwing `InvalidOperationException`.

**Rationale:** Distinguishes "no usable answer" (exception) from "provider answered with a non-success status" (`IsSuccessful == false`). The caller decides recovery.

**Trade-off:** Callers that prefer a default country on failure must wrap calls in try/catch.

## 7. No caching, retries, or rate limiting

**Decision:** Perform exactly one request per call with no resilience features.

**Evidence:** The single `GetAsync` in `GetGeolocation`; no retry or cache types; the root `ARCHITECTURE.md` design constraints.

**Rationale:** Keeps the library a pure transport wrapper. Resilience is more appropriately placed in a `DelegatingHandler` or a wrapper, where it can be tuned per consumer.

**Trade-off:** Consumers needing resilience must add it themselves.

## 8. Escape only the address

**Decision:** Escape the address with `Uri.EscapeDataString` but append `Fields` verbatim.

**Evidence:** `BuildUrl`.

**Rationale:** The address is untrusted input and may contain characters (for example, IPv6 colons) that would break the URL. The field list is a consumer-supplied constant.

**Trade-off:** A consumer that builds `Fields` from untrusted input could inject into the query string; the API assumes `Fields` is trusted.

## 9. Architecture tests over prose conventions

**Decision:** Encode the coding conventions as executable architecture tests rather than documentation alone.

**Evidence:** The 188 architecture tests, including Roslyn source analysis and ArchUnitNET dependency rules.

**Rationale:** Conventions that are not enforced drift. Embedding sources as resources lets the tests inspect the exact files that ship.

**Trade-off:** The test project is larger and more complex than the production code, and any new convention must be tested to be effective.

## Related documentation

- [architecture.md](./architecture.md)
- [invariants.md](./invariants.md)
- [change-guide.md](./change-guide.md)
- Root [ARCHITECTURE.md](../ARCHITECTURE.md)
