using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

using NuciWeb.HTTP;

namespace NuciWeb.Geolocation
{
    /// <summary>
    /// Retrieves geolocation information for IP addresses from a geolocation provider.
    /// </summary>
    public sealed class GeolocationLookup : IGeolocationLookup
    {
        private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);

        private readonly GeolocationSettings settings;
        private readonly HttpClient httpClient;

        /// <summary>
        /// Initialises a new instance of the <see cref="GeolocationLookup"/> class using the default settings.
        /// </summary>
        public GeolocationLookup()
            : this(new GeolocationSettings())
        {
        }

        /// <summary>
        /// Initialises a new instance of the <see cref="GeolocationLookup"/> class using the specified settings.
        /// </summary>
        /// <param name="settings">The settings that configure the lookup.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="settings"/> is <see langword="null"/>.</exception>
        public GeolocationLookup(GeolocationSettings settings)
            : this(settings, HttpClientCreator.Create())
        {
        }

        /// <summary>
        /// Initialises a new instance of the <see cref="GeolocationLookup"/> class using the specified settings and HTTP client.
        /// </summary>
        /// <param name="settings">The settings that configure the lookup.</param>
        /// <param name="httpClient">The HTTP client used to contact the geolocation provider.</param>
        /// <exception cref="ArgumentNullException">Thrown when an argument is <see langword="null"/>.</exception>
        public GeolocationLookup(GeolocationSettings settings, HttpClient httpClient)
        {
            ArgumentNullException.ThrowIfNull(settings);
            ArgumentNullException.ThrowIfNull(httpClient);

            this.settings = settings;
            this.httpClient = httpClient;
        }

        /// <inheritdoc/>
        public Task<GeolocationResult> GetGeolocation(string ipAddress)
            => GetGeolocation(ipAddress, CancellationToken.None);

        /// <inheritdoc/>
        public async Task<GeolocationResult> GetGeolocation(
            string ipAddress,
            CancellationToken cancellationToken)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(ipAddress);

            string url = BuildUrl(ipAddress);

            using HttpResponseMessage response = await httpClient
                .GetAsync(url, cancellationToken)
                .ConfigureAwait(false);

            response.EnsureSuccessStatusCode();

            string json = await response.Content
                .ReadAsStringAsync(cancellationToken)
                .ConfigureAwait(false);

            GeolocationResult? result = JsonSerializer.Deserialize<GeolocationResult>(
                json,
                SerializerOptions);

            if (result is null)
            {
                throw new InvalidOperationException(
                    "The geolocation provider returned an empty response.");
            }

            return result;
        }

        private string BuildUrl(string ipAddress)
        {
            string encodedAddress = Uri.EscapeDataString(ipAddress);

            return $"{settings.ApiUrl}{encodedAddress}?fields={settings.Fields}";
        }
    }
}