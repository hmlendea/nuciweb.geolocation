# FAQ

**Last Reviewed:** 2026-12-12

## Does the library cache results?

No. Every `GetGeolocation` call performs one HTTP request. To cache, inject an `HttpClient` with a caching handler or wrap the lookup.

## Does it retry on failure?

No. Failures propagate immediately. Add retries in a `DelegatingHandler` or a wrapper.

## Why is the default provider plain HTTP?

The default, `http://ip-api.com/json/`, targets a key-free public provider so the library works out of the box. It is a documented limitation; override `ApiUrl` with an HTTPS endpoint when confidentiality matters. See [security.md](./security.md).

## Which provider fields are supported?

`GeolocationResult` represents `status`, `countryCode`, and `country`. Requesting additional fields via `GeolocationSettings.Fields` returns them over the wire, but the result type ignores unknown fields during deserialisation.

## Why does a non-success status not throw?

HTTP 200 with a non-`success` status is a valid provider answer. It returns a result with `IsSuccessful == false`. Only transport, status, validation, empty-body, and cancellation conditions throw. See [behaviour/result-inspection.md](./behaviour/result-inspection.md).

## Why did I get an `InvalidOperationException`?

The provider returned an empty (or otherwise `null`-deserialising) body. See [error-handling.md](./error-handling.md).

## Can I use it with dependency injection?

Yes, but the library ships no extension method. Register `GeolocationSettings` and `GeolocationLookup` manually, supplying the client through `IHttpClientFactory`. See [api-usage-examples.md](./api-usage-examples.md).

## Why is the address escaped but the field list not?

The address is untrusted input and may contain characters that break the URL. `Fields` is a consumer-supplied constant. See [design-decisions.md](./design-decisions.md).

## How do I add a field to the result?

Add an auto-property to `GeolocationResult`; web-default serialisation maps it automatically when the provider field name is camelCase. Update the tests and docs. See [change-guide.md](./change-guide.md).

## Is it thread-safe?

Yes. The instance holds only immutable references, and `HttpClient` supports concurrent use. See [concurrency-and-scheduling.md](./concurrency-and-scheduling.md).

## Related documentation

- [quick-start.md](./quick-start.md)
- [troubleshooting.md](./troubleshooting.md)
- [INDEX.md](./INDEX.md)
