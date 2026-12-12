# Configuration

**Last Reviewed:** 2026-12-12

NuciWeb.Geolocation has no configuration files, no environment variables, and no options binding. All configuration is a single `GeolocationSettings` object supplied at construction.

## Configuration surface

| Setting | Type | Default | Required | Effect |
|---------|------|---------|----------|--------|
| `ApiUrl` | `string` | `http://ip-api.com/json/` | No | Base address the lookup appends the escaped address to. Selects the provider. |
| `Fields` | `string` | `status,countryCode,country` | No | Comma-separated provider fields requested as the `fields` query parameter. |

## Sources

| Source | Supported | Notes |
|--------|-----------|-------|
| Constructor settings object | Yes | The only source. |
| Configuration file (`appsettings.json` etc.) | No | The library reads no files. |
| Environment variables | No | No environment binding exists. |
| Command-line options | No | The library is not an executable. |
| Secret stores | No | The library holds no secrets. |

## Precedence

Not applicable — there is a single source. A consumer that wishes to vary settings per call must construct a separate lookup instance, because settings are captured at construction and never re-read.

## The HTTP client as configuration

The injected `HttpClient` configures transport behaviour that the settings object cannot express: timeouts, proxies, handlers, default headers (including provider API keys), and connection pooling. When no client is injected, `NuciWeb.HTTP.HttpClientCreator.Create()` provides the default.

## Reload behaviour

None. Settings are read once at construction. Changing a settings object after construction has no effect on an existing lookup instance.

## Related documentation

- [api-reference/geolocation-settings.md](./api-reference/geolocation-settings.md)
- [dependencies.md](./dependencies.md)
- [components/host-and-composition.md](./components/host-and-composition.md)
