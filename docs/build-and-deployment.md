# Build and Deployment

**Last Reviewed:** 2026-12-12

NuciWeb.Geolocation is a NuGet library. There is no server to deploy; "delivery" means publishing a package to NuGet.org and attaching it to a GitHub release.

## Build pipeline

| Stage | Command | Notes |
|-------|---------|-------|
| Restore | `dotnet restore NuciWeb.Geolocation.slnx` | Resolves `NuciWeb.HTTP` and test packages. |
| Build | `dotnet build NuciWeb.Geolocation.slnx` | Compiles the library and test projects. |
| Test | `dotnet test NuciWeb.Geolocation.slnx` | Runs 194 tests. |
| Pack | `dotnet pack -c Release --output ./nupkg -p:Version=<version>` | Produces the `.nupkg`. |

The profile `EnableSourceControlManagerQueries=false` avoids a SourceLink failure on Git hosts that use an unsupported repository extension.

## GitHub Actions workflows

| Workflow | Trigger | Purpose |
|----------|---------|---------|
| [.NET](https://github.com/hmlendea/nuciweb.geolocation/blob/master/.github/workflows/dotnet.yml) | Push/PR to `master` | Restore, build, and test. |
| [Security](https://github.com/hmlendea/nuciweb.geolocation/blob/master/.github/workflows/security.yml) | Push/PR to `master`, weekly | Vulnerable-dependency scan and CodeQL analysis. |
| [GitHub Release](https://github.com/hmlendea/nuciweb.geolocation/blob/master/.github/workflows/github-release.yml) | Release published | Packs the library, uploads the `.nupkg`, and appends the SHA256 checksum to the release notes. |
| [NuGet.org Release](https://github.com/hmlendea/nuciweb.geolocation/blob/master/.github/workflows/nuget-release.yml) | Release published | Publishes the package to NuGet.org using OIDC. |

The .NET version is derived from the `<TargetFramework>` in `NuciWeb.Geolocation/NuciWeb.Geolocation.csproj` and the package version from the Git tag (with the leading `v` removed).

## Environments

There is a single published distribution target: NuGet.org, mirrored as a GitHub release asset. No staging, development, or production environments exist.

## Versioning and release

Versions are tag-driven. A `vX.Y.Z` tag drives `dotnet pack -p:Version=X.Y.Z`, and both release workflows run on the published GitHub release. Semantic versioning is the de-facto convention, though no formal guarantee is documented; see [invariants.md](./invariants.md).

## Packaging metadata

| Property | Value |
|----------|-------|
| Package ID | `NuciWeb.Geolocation` |
| Target framework | `net10.0` |
| Licence | GPL-3.0-or-later |
| Authors | Horațiu Mlendea |
| Tags | Web, Geolocation |

## Rollback

NuGet packages are immutable; a defective version is superseded by a new release rather than rolled back. Consumers pin versions to control exposure.

## Related documentation

- [dependencies.md](./dependencies.md)
- [testing.md](./testing.md)
- [change-guide.md](./change-guide.md)
- Root [SECURITY.md](../SECURITY.md)
