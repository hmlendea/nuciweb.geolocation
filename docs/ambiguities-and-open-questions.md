# Ambiguities and Open Questions

**Last Reviewed:** 2026-12-12

Unresolved items, undocumented behaviour, and known gaps discovered during documentation. None of these are defects unless stated; they are records of what the repository does not yet make explicit.

## Undocumented behaviour

- **Failure-status semantics.** A provider answering HTTP 200 with `"status":"fail"` returns a result with `IsSuccessful == false` rather than throwing. This is implemented but not stated in the public contract documentation of the interface; it is now recorded in [behaviour/result-inspection.md](./behaviour/result-inspection.md).
- **`ApiUrl` trailing slash.** The composition concatenates `ApiUrl` and the escaped address without inserting a separator. A base address without a trailing slash composes a malformed URL. This is implied by the default value but not validated.
- **`Fields` injection surface.** `Fields` is appended verbatim to the query string. It is assumed trusted, but nothing enforces that.

## Versioning

- No `CHANGELOG.md` exists, so there is no historical record beyond Git tags.
- No formal Semantic Versioning guarantee or support window is documented; the de-facto rule is recorded in [invariants.md](./invariants.md).

## Testing gaps

- No test asserts against the live default provider, by design (external dependency).
- Provider-specific JSON quirks beyond the three modelled fields are unverified.
- No coverage of handler-level timeouts or proxies, which are the consumer's client responsibility.

## Provider coupling

- The default provider is `ip-api.com` with a specific URL shape and field names. Provider selection is entirely content-based (`ApiUrl` plus a compatible JSON shape); there is no provider interface or registry.

## Tooling

- The build fails on Git hosts that use a repository extension unsupported by the bundled SourceLink task. The workaround is `-p:EnableSourceControlManagerQueries=false`; a longer-term fix would be updating the SDK or disabling SourceLink for such hosts.

## Related documentation

- [invariants.md](./invariants.md)
- [design-decisions.md](./design-decisions.md)
- [testing.md](./testing.md)
- [change-guide.md](./change-guide.md)
