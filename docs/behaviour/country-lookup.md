# Country Lookup

**Last Reviewed:** 2026-12-12

The library's only user-facing behaviour is a country lookup: given an IP address, report the country information a provider associates with it. This document describes that behaviour from the consumer's perspective.

## Behaviour

A consumer supplies an IP address and receives a `GeolocationResult` that reports the provider's status, the ISO country code, and the country name.

```csharp
GeolocationLookup lookup = new();
GeolocationResult result = await lookup.GetGeolocation("192.0.2.1");

if (result.IsSuccessful)
{
    // result.CountryCode, result.Country are populated
}
```

## Observable outcomes

| Input condition | Observable outcome |
|-----------------|--------------------|
| Address resolves to a country | `IsSuccessful == true`; `CountryCode` and `Country` populated. |
| Blank or whitespace address | `ArgumentException` thrown; no request sent. |
| Null address | `ArgumentNullException` thrown; no request sent. |
| Provider returns non-2xx | `HttpRequestException` thrown. |
| Provider returns 2xx with `status` other than `success` | Result returned with `IsSuccessful == false`. |
| Provider returns an empty body | `InvalidOperationException` thrown. |
| Caller cancels | Cancellation exception propagates. |

## What the caller owns

The library stops at "here is what the provider said". The following decisions belong to the consumer:

- Whether to trust the provider's answer.
- Whether the resolved country is permitted or denied.
- Whether to retry, cache, or fall back on failure.
- Whether to treat `IsSuccessful == false` as an error.

## Behavioural invariants

- The address is validated before any network access, so invalid input never reaches the provider.
- The composed URL always carries the `fields` query parameter, matching the configured field list.
- The result object is never `null` on a successful return path.
- The library never retries and never throws two exceptions for the same call.

## Related documentation

- [Result Inspection](./result-inspection.md) — reading the returned result
- [Failure and Cancellation](./failure-and-cancellation.md) — error and cancellation behaviour
- [Geolocation Lookup flow](../flows/geolocation-lookup.md) — the executed sequence
