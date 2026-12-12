# Troubleshooting

**Last Reviewed:** 2026-12-12

Diagnostic procedures and resolutions for known issues.

| Symptom | Probable cause | Resolution |
|---------|----------------|------------|
| `ArgumentNullException` from `GetGeolocation` | A `null` address was passed | Pass a non-null address; validate at the call site. |
| `ArgumentException` from `GetGeolocation` | An empty or whitespace address was passed | Trim and validate the address before calling. |
| `ArgumentNullException` from a constructor | A null `settings` or `HttpClient` was passed | Supply non-null values; the two-argument constructor rejects nulls. |
| `HttpRequestException` with a 4xx/5xx | Provider rejected the request or is unavailable | Inspect `StatusCode`; check `ApiUrl` and provider status. |
| `HttpRequestException` with no response | DNS, connection, or TLS failure | Verify network access and the provider host. |
| `InvalidOperationException` ("empty response") | Provider returned an empty body | Retry, or treat the country as unknown. |
| `TaskCanceledException` | The token was cancelled or a client timeout elapsed | Do not treat as a provider failure; distinguish cancellation from timeout. |
| `CountryCode` empty with `IsSuccessful == true` | `Fields` omits `countryCode`, or the provider did not return it | Include `countryCode` in `GeolocationSettings.Fields`. |
| Lookup hits the wrong host | `ApiUrl` lacks a trailing slash | Ensure the base address ends with `/`. |
| `IsSuccessful == false` on a 200 response | Provider reported a non-success `status` | Inspect `Status`; the provider answered but did not succeed. |
| Build fails on the SourceLink task | Git host uses an unsupported repository extension | Add `-p:EnableSourceControlManagerQueries=false`. |
| Architecture test fails after a source edit | A convention was violated | Run the test, read the reported file and rule, and fix the source. |

## Diagnosing an architecture-test failure

Architecture failures name the offending file and the rule, for example:

```text
GeolocationLookup.cs: a multi-clause condition exceeding 72 characters must place one clause per line.
```

Read the message, fix the source or the new convention, and re-run. See [change-guide.md](./change-guide.md).

## Related documentation

- [error-handling.md](./error-handling.md)
- [faq.md](./faq.md)
- [testing.md](./testing.md)
