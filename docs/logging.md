# Logging

**Last Reviewed:** 2026-12-12

NuciWeb.Geolocation performs no logging. It emits no messages, uses no logging framework, and writes to no sink. This document records that absence explicitly and explains how consumers add observability around the library.

## Logging framework

None. The production project references no logging package (such as `Microsoft.Extensions.Logging`, Serilog, or NLog). No `ILogger`, `ILoggerFactory`, or equivalent is accepted or used.

## Log levels

Not applicable — no levels are used because no messages are emitted.

## Structured fields, correlation, and sinks

| Concern | Present |
|---------|---------|
| Structured log fields | No |
| Correlation or trace identifiers | No |
| Sinks or destinations | No |
| Redaction or masking | No (nothing is logged) |
| Retention or rotation | No |
| Sampling | No |

## Error logging

Exceptions are **not** logged. They are validated, propagated, or raised and handed straight to the caller. The library relies on the caller to log failures. The `InvalidOperationException` message is a fixed string (`The geolocation provider returned an empty response.`) that carries no sensitive data.

## Audit logging

None. No security-relevant events are recorded inside the library.

## Performance considerations

Because the library never formats or writes a log message, it adds no logging overhead. Its only observable outputs are the returned `GeolocationResult` and any thrown exception.

## How consumers add observability

Because all transport flows through `HttpClient`, observability is a client concern:

| Goal | Approach |
|------|----------|
| Log requests and responses | Inject an `HttpClient` with a logging `DelegatingHandler`. |
| Correlate with a call context | Wrap calls and record the address and result in the consumer's own logger. |
| Trace through OpenTelemetry | Use the .NET HTTP client instrumentation, which instruments the `HttpClient` the library uses. |
| Mask sensitive values | Do so in the handler or wrapper; the library exposes nothing that needs masking in a log. |

The injected client **supersedes** the default, so any handler you attach applies to every lookup performed by that instance.

## Related documentation

- [integrations.md](./integrations.md)
- [components/host-and-composition.md](./components/host-and-composition.md)
- [error-handling.md](./error-handling.md)
- [security.md](./security.md)
