using System.Threading;
using System.Threading.Tasks;

namespace NuciWeb.Geolocation
{
    /// <summary>
    /// Defines a contract for retrieving the geolocation information of an IP address.
    /// </summary>
    public interface IGeolocationLookup
    {
        /// <summary>
        /// Retrieves the geolocation information of the specified IP address.
        /// </summary>
        /// <param name="ipAddress">The IP address to look up.</param>
        /// <returns>The geolocation information reported for the address.</returns>
        public Task<GeolocationResult> GetGeolocation(string ipAddress);

        /// <summary>
        /// Retrieves the geolocation information of the specified IP address.
        /// </summary>
        /// <param name="ipAddress">The IP address to look up.</param>
        /// <param name="cancellationToken">The token that cancels the lookup.</param>
        /// <returns>The geolocation information reported for the address.</returns>
        public Task<GeolocationResult> GetGeolocation(
            string ipAddress,
            CancellationToken cancellationToken);
    }
}