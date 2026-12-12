using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

using NUnit.Framework;

using NuciWeb.Geolocation;

namespace NuciWeb.Geolocation.UnitTests
{
    [TestFixture]
    public sealed class GeolocationLookupTests
    {
        [Test]
        public async Task GivenProviderResponse_WhenGettingGeolocation_ThenReturnsTheDeserialisedResult()
        {
            GeolocationLookup lookup = CreateLookup("{\"status\":\"success\",\"countryCode\":\"RO\",\"country\":\"Romania\"}");

            GeolocationResult result = await lookup.GetGeolocation("192.0.2.1");

            Assert.Multiple(() =>
            {
                Assert.That(result.Status, Is.EqualTo("success"));
                Assert.That(result.CountryCode, Is.EqualTo("RO"));
                Assert.That(result.Country, Is.EqualTo("Romania"));
                Assert.That(result.IsSuccessful, Is.EqualTo(true));
            });
        }

        [Test]
        public async Task GivenProviderResponse_WhenGettingGeolocation_ThenSendsTheExpectedRequest()
        {
            RecordingHandler handler = new("{\"status\":\"success\"}");
            GeolocationLookup lookup = new(new GeolocationSettings { ApiUrl = "https://geo.example/" }, new HttpClient(handler));

            await lookup.GetGeolocation("192.0.2.1", CancellationToken.None);

            Assert.That(handler.RequestUri, Is.EqualTo("https://geo.example/192.0.2.1?fields=status,countryCode,country"));
        }

        [Test]
        public void GivenNullIpAddress_WhenGettingGeolocation_ThenThrowsArgumentNullException()
            => Assert.ThrowsAsync<ArgumentNullException>(async () => await CreateLookup("{}").GetGeolocation(null!));

        [Test]
        public void GivenBlankIpAddress_WhenGettingGeolocation_ThenThrowsArgumentException()
            => Assert.ThrowsAsync<ArgumentException>(async () => await CreateLookup("{}").GetGeolocation("  "));

        [Test]
        public void GivenFailedProviderResponse_WhenGettingGeolocation_ThenThrowsHttpRequestException()
        {
            GeolocationLookup lookup = CreateLookup("{}", HttpStatusCode.BadGateway);

            Assert.ThrowsAsync<HttpRequestException>(async () => await lookup.GetGeolocation("192.0.2.1"));
        }

        private static GeolocationLookup CreateLookup(string responseBody)
            => CreateLookup(responseBody, HttpStatusCode.OK);

        private static GeolocationLookup CreateLookup(
            string responseBody,
            HttpStatusCode statusCode)
            => new(new GeolocationSettings { ApiUrl = "https://geo.example/" }, new HttpClient(new RecordingHandler(responseBody, statusCode)));

        private sealed class RecordingHandler : HttpMessageHandler
        {
            private readonly HttpStatusCode statusCode;
            private readonly string responseBody;

            internal string? RequestUri { get; private set; }

            internal RecordingHandler(string responseBody)
                : this(responseBody, HttpStatusCode.OK)
            {
            }

            internal RecordingHandler(string responseBody, HttpStatusCode statusCode)
            {
                this.responseBody = responseBody;
                this.statusCode = statusCode;
            }

            protected override Task<HttpResponseMessage> SendAsync(
                HttpRequestMessage request,
                CancellationToken cancellationToken)
            {
                RequestUri = request.RequestUri!.ToString();

                return Task.FromResult(new HttpResponseMessage(statusCode)
                {
                    Content = new StringContent(responseBody)
                });
            }
        }
    }
}