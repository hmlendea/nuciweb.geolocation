namespace NuciWeb.Geolocation
{
    /// <summary>
    /// Configures the geolocation lookup performed by <see cref="GeolocationLookup"/>.
    /// </summary>
    public sealed class GeolocationSettings
    {
        /// <summary>
        /// Gets or sets the base address of the geolocation provider.
        /// </summary>
        public string ApiUrl { get; set; } = "http://ip-api.com/json/";

        /// <summary>
        /// Gets or sets the comma-separated provider fields requested for each lookup.
        /// </summary>
        public string Fields { get; set; } = "status,countryCode,country";
    }
}