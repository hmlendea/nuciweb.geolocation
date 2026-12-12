# Change Guide

**Last Reviewed:** 2026-12-12

How to make common changes safely. Every change must keep the 194 tests green, including the architecture tests that enforce the repository conventions.

## Before you start

```bash
dotnet build NuciWeb.Geolocation.slnx
dotnet test NuciWeb.Geolocation.slnx
```

Confirm a clean baseline. If the build fails with a SourceLink/git-extension error, add `-p:EnableSourceControlManagerQueries=false`.

## Change: add a property to `GeolocationResult`

1. Add the auto-property with a sensible default (`string.Empty` for strings).
2. If the provider field name differs from camelCase, add `[JsonPropertyName]` — but note the architecture tests forbid neither attributes, so this is allowed.
3. Rely on the existing web-default serialisation; no mapper change is needed.
4. Add or extend a unit test deserialising a representative body.
5. Update [api-reference/geolocation-result.md](./api-reference/geolocation-result.md), [data-model.md](./data-model.md), and the root `architecture.md` if the contract table changes.

**Watch out:** adding a property is backward-compatible; renaming or removing one is breaking. Record it in [invariants.md](./invariants.md).

## Change: change the request URL shape

1. Modify `BuildUrl` in `GeolocationLookup.cs`.
2. Update the unit test `GivenProviderResponse_WhenGettingGeolocation_ThenSendsTheExpectedRequest` to the new expected `RequestUri`, or it will fail.
3. Update [flows/geolocation-lookup.md](./flows/geolocation-lookup.md), [integrations.md](./integrations.md), and [invariants.md](./invariants.md).

## Change: add a constructor

1. Add the constructor following the existing chaining pattern (delegate to the fullest constructor).
2. Guard every reference parameter with `ArgumentNullException.ThrowIfNull`.
3. Keep members ordered fields → properties → events → constructors → methods, and keep the constructor's XML documentation on public members (the architecture tests require documentation).
4. Update [api-reference/geolocation-lookup.md](./api-reference/geolocation-lookup.md) and [components/host-and-composition.md](./components/host-and-composition.md).

## Change: change an exception

1. Decide whether the condition is "no usable answer" (exception) or "negative result" (`IsSuccessful == false`).
2. Keep the linear flow: a step throws or continues; do not catch and rewrap.
3. If you add a `catch`, rethrow bare (`throw;`), never `throw exception;`. If a `catch` is empty, add an explanatory comment.
4. Update [error-handling.md](./error-handling.md) and [behaviour/failure-and-cancellation.md](./behaviour/failure-and-cancellation.md).

## Change: add a coding convention

1. Add a `Find...` method to `SourceAnalysis.cs` returning violation strings.
2. Add a test to the relevant convention fixture (`CodingConventionTests`, `NamingConventionTests`, etc.) across all applicable source prefixes.
3. Fix the production and test sources so the new rule passes.
4. Record the rule in [invariants.md](./invariants.md).

## Change: add or rename a source file

- A file must contain exactly one top-level type whose name matches the file stem.
- Use block namespaces, alphabetised using groups, and no global usings or regions.
- Non-test sources may not use `var`, ternaries, `??`, tuples, `ref`/`out`, or optional parameters.

## Change: update a dependency

- The runtime dependency is `NuciWeb.HTTP`; raising it may change the default client. Re-run all tests.
- Keep `PackageReference` entries alphabetised in each `.csproj`; the project convention tests enforce it.
- Follow the `update-nuget-packages` procedure for a full project-by-project update.

## Change: documentation

When behaviour, configuration, or the public contract changes, revise the affected root documents (`README.md`, `ARCHITECTURE.md`, `SECURITY.md`, `PRIVACY.md`) and the corresponding `docs/` files. Keep `docs/INDEX.md` in sync and verify all repository-relative links.

## Definition of done

- [ ] `dotnet build` succeeds.
- [ ] `dotnet test` reports 0 failures.
- [ ] New behaviour has unit coverage.
- [ ] Affected `docs/` and root documents are updated.
- [ ] No secrets, personal paths, or environment-specific values are introduced.

## Related documentation

- [testing.md](./testing.md)
- [invariants.md](./invariants.md)
- [documentation-maintenance.md](./documentation-maintenance.md)
- Root [CONTRIBUTING.md](../CONTRIBUTING.md)
