# Documentation Maintenance

**Last Reviewed:** 2026-12-12

How to keep the `docs/` knowledge base current, who owns it, and what to update when the code changes.

## Ownership

The repository maintainers own the documentation. Any contribution that changes behaviour, configuration, or the public contract is expected to update the affected documents, as stated in the root [CONTRIBUTING.md](../CONTRIBUTING.md).

## Source of truth

Documentation must agree with repository evidence: the production sources, the test projects, the project files, and the workflows. When a document and the code disagree, the code wins and the document is corrected.

## What to update when

| Change | Documents to update |
|--------|---------------------|
| New or changed public type or member | `api-reference/`, `data-model.md`, `invariants.md`, `architecture.md` |
| New or changed request URL | `flows/geolocation-lookup.md`, `integrations.md`, `invariants.md` |
| New or changed exception | `error-handling.md`, `behaviour/failure-and-cancellation.md` |
| New or changed setting | `configuration.md`, `api-reference/geolocation-settings.md`, root `README.md` |
| New dependency or version | `dependencies.md`, root `README.md`, root `ARCHITECTURE.md` |
| New workflow or CI change | `build-and-deployment.md`, `testing.md`, root `README.md` |
| New test or coverage change | `testing.md`, `invariants.md` |
| New coding convention | `invariants.md`, `change-guide.md` |

## The `docs/` tree

| Path | Coverage |
|------|----------|
| `api-reference/` | Every public type and member. |
| `behaviour/` | User-facing behaviour and outcomes. |
| `components/` | Per-component deep dives. |
| `flows/` | End-to-end execution traces. |
| Top-level files | Cross-cutting topics, each covering one concern. |
| `INDEX.md` | Master navigation and catalogue. |

## Conventions

- File and directory names use kebab-case; directories are plural for collections.
- Headings use sentence case.
- Cross-references use repository-relative links from the `docs/` root.
- Code symbols are written in backticks with their full namespace where helpful.
- The root `ARCHITECTURE.md` is not duplicated under `docs/`; `docs/architecture.md` complements it.

## Review cadence

Update the affected documents in the same change as the code. After a release, verify the public-contract documents against the shipped package. Update the "Last Reviewed" date in a document whenever you materially change it.

## Verification

- Confirm every repository-relative link resolves to an existing file.
- Confirm the documented commands, versions, and defaults match the repository.
- Run `dotnet test NuciWeb.Geolocation.slnx` to confirm the described test counts and behaviour.

## Related documentation

- [INDEX.md](./INDEX.md)
- [change-guide.md](./change-guide.md)
- Root [CONTRIBUTING.md](../CONTRIBUTING.md)
