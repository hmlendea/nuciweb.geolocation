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

### Architecture and Design

| File | Description |
|------|-------------|
| [architecture.md](./architecture.md) | Detailed architecture complementing the root `ARCHITECTURE.md` |
| [repository-overview.md](./repository-overview.md) | Repository purpose, scope, entry points, and dependencies |
| [repository-structure.md](./repository-structure.md) | Source tree layout, module organisation, naming conventions |

---

## 🧭 Navigation Aids

| Audience | Start Here |
|----------|------------|
| **Newcomers** | [repository-overview.md](./repository-overview.md) → [architecture.md](./architecture.md) → [ARCHITECTURE.md](../ARCHITECTURE.md) |
| **Consumers** | [README.md](../README.md) → [PRIVACY.md](../PRIVACY.md) |
| **Contributors** | [CONTRIBUTING.md](../CONTRIBUTING.md) → [repository-structure.md](./repository-structure.md) |
| **Maintainers** | [ARCHITECTURE.md](../ARCHITECTURE.md) → [SECURITY.md](../SECURITY.md) |

---

## 🔧 Maintenance Metadata

- **Generated:** 2026-12-12
- **Source Commit:** Current working tree
- **Validation:** `dotnet test NuciWeb.Geolocation.slnx` succeeds (194 tests)
- **Build:** `dotnet build NuciWeb.Geolocation.slnx` succeeds