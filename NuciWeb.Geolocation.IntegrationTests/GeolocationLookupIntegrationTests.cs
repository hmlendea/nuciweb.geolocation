using System.Net;
using System.Net.Http;
using System.Threading.Tasks;

using NUnit.Framework;

using NuciWeb.Geolocation;

namespace NuciWeb.Geolocation.IntegrationTests
{
    [TestFixture]
    public sealed class GeolocationLookupIntegrationTests
    {
        [Test]
        public async Task GivenLoopbackProvider_WhenGettingGeolocation_ThenReturnsTheProviderResult()
        {
            using LoopbackHttpServer server = new(HttpStatusCode.OK, "{\"status\":\"success\",\"countryCode\":\"RO\"}");
            GeolocationLookup lookup = new(new GeolocationSettings { ApiUrl = $"{server.Url}/" }, new HttpClient());

            GeolocationResult result = await lookup.GetGeolocation("192.0.2.1");

            Assert.That(result.CountryCode, Is.EqualTo("RO"));
        }
    }
}