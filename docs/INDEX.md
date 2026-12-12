# NuciWeb.Geolocation Documentation

**Repository:** [hmlendea/nuciweb.geolocation](https://github.com/hmlendea/nuciweb.geolocation)
**Last Reviewed:** 2026-12-12
**Coverage:** Complete

---

## 📖 Repository Summary

NuciWeb.Geolocation is a lightweight .NET 10 library that retrieves the country information that a geolocation provider reports for an IP address. It offers:

- **A single lookup service** behind the `IGeolocationLookup` abstraction
- **Configurable provider targeting** through a base address and field list
- **A typed result** exposing status, country code, country name, and success state
- **Optional transport control** through an injected `HttpClient`

The library is distributed as a NuGet package and targets .NET 10.0.

---

## 🗂️ Root Document Map

| Document | Location | Purpose |
|----------|----------|---------|
| [ARCHITECTURE.md](../ARCHITECTURE.md) | Repository root | High-level architecture, components, runtime process, dependencies |
| [SECURITY.md](../SECURITY.md) | Repository root | Security policy, vulnerability reporting, supported versions |
| [PRIVACY.md](../PRIVACY.md) | Repository root | Data handling, provider integrations, consumer obligations |
| [CONTRIBUTING.md](../CONTRIBUTING.md) | Repository root | Contribution guidelines, code standards, pull request process |
| [CODE_OF_CONDUCT.md](../CODE_OF_CONDUCT.md) | Repository root | Community conduct expectations |
| [LICENSE](../LICENSE) | Repository root | GPL-3.0-or-later licence terms |
| [README.md](../README.md) | Repository root | Project overview, usage examples, installation |

---

## 📚 Documentation Catalogue

### API Reference

| File | Description |
|------|-------------|
| [api-reference/INDEX.md](./api-reference/INDEX.md) | Master API reference index and public member summary table |
| [api-reference/geolocation-lookup.md](./api-reference/geolocation-lookup.md) | `GeolocationLookup` service reference and constructors |
| [api-reference/geolocation-result.md](./api-reference/geolocation-result.md) | `GeolocationResult` data model and properties |
| [api-reference/geolocation-settings.md](./api-reference/geolocation-settings.md) | `GeolocationSettings` provider configuration |
| [api-reference/igeolocation-lookup.md](./api-reference/igeolocation-lookup.md) | `IGeolocationLookup` interface contract |

### User-Facing Behaviour

| File | Description |
|------|-------------|
| [behaviour/country-lookup.md](./behaviour/country-lookup.md) | Primary country lookup behaviour and observable outcomes |
| [behaviour/failure-and-cancellation.md](./behaviour/failure-and-cancellation.md) | Failure propagation, cancellation semantics, and negative results |
| [behaviour/result-inspection.md](./behaviour/result-inspection.md) | Reading `GeolocationResult` and using `IsSuccessful` |

### Components

| File | Description |
|------|-------------|
| [components/application-services.md](./components/application-services.md) | `GeolocationLookup` lifecycle, validation, execution, and boundary |
| [components/host-and-composition.md](./components/host-and-composition.md) | Library composition, constructor chaining, and test doubles |
| [components/integration-models.md](./components/integration-models.md) | Models crossing the library boundary and external provider shapes |

### Execution Flows

| File | Description |
|------|-------------|
| [flows/geolocation-lookup.md](./flows/geolocation-lookup.md) | End-to-end trace of a single lookup call, branches, and failures |

### Cross-Cutting Topics

| File | Description |
|------|-------------|
| [ambiguities-and-open-questions.md](./ambiguities-and-open-questions.md) | Unresolved items, undocumented behaviour, and testing gaps |
| [api-usage-examples.md](./api-usage-examples.md) | Concrete code samples for basic, HTTPS, custom client, and DI setups |
| [architecture.md](./architecture.md) | Detailed architecture complementing the root `ARCHITECTURE.md` |
| [build-and-deployment.md](./build-and-deployment.md) | Build pipeline, release workflows, and packaging metadata |
| [change-guide.md](./change-guide.md) | How to modify models, URLs, exceptions, and conventions safely |
| [concurrency-and-scheduling.md](./concurrency-and-scheduling.md) | Thread safety, shared instances, `ConfigureAwait`, and cancellation |
| [configuration.md](./configuration.md) | Settings, defaults, and transport configuration |
| [data-model.md](./data-model.md) | In-memory entities, relationships, and provider mapping |
| [dependencies.md](./dependencies.md) | Runtime, development, and internal dependency inventory |
| [design-decisions.md](./design-decisions.md) | Key architectural choices, evidence, rationale, and trade-offs |
| [documentation-maintenance.md](./documentation-maintenance.md) | Ownership, update triggers, review cadence, and verification |
| [error-handling.md](./error-handling.md) | Exception taxonomy, recovery guidance, and error principles |
| [faq.md](./faq.md) | Frequently asked questions and answers |
| [integrations.md](./integrations.md) | Geolocation provider and `NuciWeb.HTTP` integration boundaries |
| [invariants.md](./invariants.md) | System-wide, API, and coding-convention invariants |
| [logging.md](./logging.md) | Logging absence, error reporting, and consumer observability options |
| [quick-start.md](./quick-start.md) | Step-by-step introduction for newcomers |
| [repository-overview.md](./repository-overview.md) | Repository purpose, scope, entry points, and dependencies |
| [repository-structure.md](./repository-structure.md) | Source tree layout, module organisation, and naming conventions |
| [security.md](./security.md) | Threat model, mitigations, plain-HTTP warning, and reporting |
| [state-and-persistence.md](./state-and-persistence.md) | Instance state, per-call state, and absence of persistence |
| [testing.md](./testing.md) | Unit, integration, and architecture test suites and coverage gaps |
| [troubleshooting.md](./troubleshooting.md) | Diagnostic symptoms, probable causes, and resolutions |

---

## 🧭 Navigation Aids

| Audience | Start Here |
|----------|------------|
| **Newcomers** | [quick-start.md](./quick-start.md) → [repository-overview.md](./repository-overview.md) → [api-usage-examples.md](./api-usage-examples.md) |
| **Consumers** | [quick-start.md](./quick-start.md) → [api-reference/INDEX.md](./api-reference/INDEX.md) → [error-handling.md](./error-handling.md) |
| **Debuggers** | [flows/geolocation-lookup.md](./flows/geolocation-lookup.md) → [troubleshooting.md](./troubleshooting.md) → [error-handling.md](./error-handling.md) |
| **Component owners** | [components/application-services.md](./components/application-services.md) → [components/integration-models.md](./components/integration-models.md) |
| **Contributors** | [change-guide.md](./change-guide.md) → [invariants.md](./invariants.md) → [testing.md](./testing.md) |
| **Maintainers** | [architecture.md](./architecture.md) → [design-decisions.md](./design-decisions.md) → [build-and-deployment.md](./build-and-deployment.md) |

---

## 🔧 Maintenance Metadata

- **Last Reviewed:** 2026-12-12
- **Owner:** Repository maintainers
- **Coverage Status:** Complete across all production, test, and workflow assets
- **Validation:** `dotnet test NuciWeb.Geolocation.slnx -p:EnableSourceControlManagerQueries=false` passes (194 tests: 1 integration, 5 unit, 188 architecture)
- **Build:** The standard command is blocked by the repository's `objectformat` extension; the same build/test path succeeds with `-p:EnableSourceControlManagerQueries=false`