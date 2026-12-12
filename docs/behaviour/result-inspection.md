# Result Inspection

**Last Reviewed:** 2026-12-12

After a successful lookup, the consumer inspects a `GeolocationResult`. This document describes how to read it and what each member means.

## Reading the result

| Member | Meaning | Notes |
|--------|---------|-------|
| `Status` | The provider's reported status string. | `success` on a normal lookup; provider-specific otherwise. |
| `CountryCode` | ISO country code. | Empty string when the provider does not return the field. |
| `Country` | Country name. | Empty string when the provider does not return the field. |
| `IsSuccessful` | Whether `Status` equals `success` (case-insensitive). | The recommended gate before using the other members. |

## Recommended pattern

```csharp
GeolocationResult result = await lookup.GetGeolocation(address);

if (result.IsSuccessful)
{
    string code = result.CountryCode;   // e.g. "RO"
    string name = result.Country;       // e.g. "Romania"
}
else
{
    // The provider responded, but did not report success.
    // Decide whether this is a failure for the application.
}
```

## Empty-versus-null

The three string properties default to `string.Empty` and are never `null` on the return path, so consumers can compare them directly without null checks. An empty `CountryCode` combined with `IsSuccessful == true` indicates the provider returned a success status without populating the field — possible when `GeolocationSettings.Fields` is customised to omit `countryCode`.

## Failure is not a result

A lookup that throws (validation, transport, status, or empty body) does **not** return a `GeolocationResult` at all. `IsSuccessful == false` therefore means "the provider answered but reported a non-success status", whereas an exception means "no usable answer was produced". Distinguish the two when designing recovery.

## Related documentation

- [Country Lookup](./country-lookup.md) — the behaviour that produces the result
- [Integration Models](../components/integration-models.md) — the `GeolocationResult` type
- [Error Handling](../error-handling.md) — when no result is returned
