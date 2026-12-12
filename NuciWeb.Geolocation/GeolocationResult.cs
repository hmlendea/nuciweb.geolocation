using System;

namespace NuciWeb.Geolocation
{
    /// <summary>
    /// Represents the geolocation information reported for an IP address.
    /// </summary>
    public sealed class GeolocationResult
    {
        private const string SuccessfulStatus = "success";

        /// <summary>
        /// Gets or sets the status reported by the geolocation provider.
        /// </summary>
        public string Status { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the ISO country code reported by the geolocation provider.
        /// </summary>
        public string CountryCode { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the country name reported by the geolocation provider.
        /// </summary>
        public string Country { get; set; } = string.Empty;

        /// <summary>
        /// Gets a value indicating whether the provider reported a successful lookup.
        /// </summary>
        public bool IsSuccessful
            => string.Equals(Status, SuccessfulStatus, StringComparison.OrdinalIgnoreCase);
    }
}