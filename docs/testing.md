# Testing

**Last Reviewed:** 2026-12-12

The solution separates verification into three test projects: unit, integration, and architecture. Together they run 194 tests, all of which pass.

| Project | Framework | Tests | Purpose |
|---------|-----------|-------|---------|
| `NuciWeb.Geolocation.UnitTests` | NUnit | 5 | Behaviour with a substitute HTTP handler. |
| `NuciWeb.Geolocation.IntegrationTests` | NUnit | 1 | Behaviour against a real loopback HTTP server. |
| `NuciWeb.Geolocation.ArchitectureTests` | NUnit + ArchUnitNET + Roslyn | 188 | Structural, dependency, and convention enforcement. |

## Running the tests

```bash
dotnet test NuciWeb.Geolocation.slnx
```

On a Git host that uses an unsupported repository extension, the build may fail on the SourceLink task; disabling source-control manager queries works around it:

```bash
dotnet test NuciWeb.Geolocation.slnx -p:EnableSourceControlManagerQueries=false
```

## Unit tests

`NuciWeb.Geolocation.UnitTests.GeolocationLookupTests` verifies the core behaviour with a substitute `HttpMessageHandler` (`RecordingHandler`) that captures the outgoing `RequestUri` and returns canned bodies. It requires no network access.

| Test | Verifies |
|------|----------|
| `GivenProviderResponse_WhenGettingGeolocation_ThenReturnsTheDeserialisedResult` | Field mapping and `IsSuccessful`. |
| `GivenProviderResponse_WhenGettingGeolocation_ThenSendsTheExpectedRequest` | Exact request URL composition. |
| `GivenNullIpAddress_WhenGettingGeolocation_ThenThrowsArgumentNullException` | Null validation. |
| `GivenBlankIpAddress_WhenGettingGeolocation_ThenThrowsArgumentException` | Blank validation. |
| `GivenFailedProviderResponse_WhenGettingGeolocation_ThenThrowsHttpRequestException` | Non-2xx handling. |

Tests follow the `Given..._When..._Then...` naming form, and the architecture tests enforce it.

## Integration tests

`NuciWeb.Geolocation.IntegrationTests.GeolocationLookupIntegrationTests` composes a real `HttpClient` against `LoopbackHttpServer`, a `TcpListener` bound to `127.0.0.1` on an ephemeral port that returns a canned HTTP response. This exercises the real transport stack without contacting an external service.

```text
GivenLoopbackProvider_WhenGettingGeolocation_ThenReturnsTheProviderResult
```

`LoopbackHttpServer` swallows transport exceptions during teardown with a commented empty `catch`, satisfying the architecture rule that empty catches must be documented.

## Architecture tests

The `NuciWeb.Geolocation.ArchitectureTests` project embeds every source file of all projects as resources and analyses them with Roslyn and ArchUnitNET. It has 188 tests covering:

- **Public surface** — the assembly exposes exactly the four expected public types and no `InternalsVisibleTo`.
- **Dependencies** — production types reside in the `NuciWeb.Geolocation` namespace.
- **Project conventions** — target framework, nullable, language version, test flags, packable flags, alphabetical package references, and reference direction.
- **Solution conventions** — SDK-style `<Solution>` root, project order, folder mirroring, no `src` nesting.
- **Source-file conventions** — one matching top-level type per file, block namespaces, no regions, no global usings, no trailing whitespace, alphabetised using groups.
- **Coding conventions** — explicit types (no `var`), no ternaries, no `??`, no tuples, no top-level statements, no `ref`/`out`, no optional parameters, braces on all control-flow bodies, `is null` patterns, bare rethrow, documented empty catches, ≤7 parameters, line-width limits (72-character conditions, 96-character parameter lists), arrow-style expression bodies.
- **Naming conventions** — built-in aliases, PascalCase types and methods, no underscore private fields, `I`-prefixed interfaces, permitted boolean names (rejecting `flag`, `check`, `result`).
- **Type-declaration conventions** — no partial declarations, no `init`-only setters, sealed eligible classes, documented public members, `IEnumerable<T>` public collection returns.
- **Member organisation** — accessibility declared, member order (fields → properties → events → constructors → methods), field subgroup order (constants → static readonly → static mutable → instance readonly → instance mutable).
- **Syntax factory tests** — sanity checks for the Roslyn parsing helpers.
- **Suite integrity** — all embedded source sets and project files are present and readable.

## Coverage gaps

- Architecture tests verify structure, not runtime behaviour.
- No test asserts against the live default provider, because that would depend on an external service.
- Provider-specific JSON quirks beyond the modelled three fields are unverified.

## Related documentation

- [build-and-deployment.md](./build-and-deployment.md)
- [change-guide.md](./change-guide.md)
- [flows/geolocation-lookup.md](./flows/geolocation-lookup.md)
