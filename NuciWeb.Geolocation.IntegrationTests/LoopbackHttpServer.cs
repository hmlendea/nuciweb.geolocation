using System;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace NuciWeb.Geolocation.IntegrationTests
{
    internal sealed class LoopbackHttpServer : IDisposable
    {
        private readonly TcpListener listener;
        private readonly HttpStatusCode statusCode;
        private readonly string responseBody;

        internal LoopbackHttpServer(HttpStatusCode statusCode, string responseBody)
        {
            this.statusCode = statusCode;
            this.responseBody = responseBody;
            listener = new TcpListener(IPAddress.Loopback, 0);
            listener.Start();
            int port = ((IPEndPoint)listener.LocalEndpoint).Port;
            Url = $"http://127.0.0.1:{port}";
            _ = AcceptRequestAsync();
        }

        internal string Url { get; }

        public void Dispose()
            => listener.Stop();

        private async Task AcceptRequestAsync()
        {
            try
            {
                using TcpClient client = await listener.AcceptTcpClientAsync();
                using NetworkStream stream = client.GetStream();
                byte[] requestBuffer = new byte[4096];
                await stream.ReadAtLeastAsync(requestBuffer.AsMemory(0, requestBuffer.Length), 1, throwOnEndOfStream: false);
                byte[] body = Encoding.UTF8.GetBytes(responseBody);
                string response = $"HTTP/1.1 {(int)statusCode} OK\r\nContent-Type: application/json\r\nContent-Length: {body.Length}\r\nConnection: close\r\n\r\n";
                await stream.WriteAsync(Encoding.ASCII.GetBytes(response));
                await stream.WriteAsync(body);
            }
            catch (Exception)
            {
                // The client may cancel while the test fixture is being torn down.
            }
        }
    }
}