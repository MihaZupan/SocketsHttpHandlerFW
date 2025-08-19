using System;
using System.Net.Http;
using System.Net.Http.DoNotUseInProduction.TestingOnly;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace ClientTest
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine(RuntimeInformation.FrameworkDescription);

            var handler = new SocketsHttpHandler
            {
                EnableMultipleHttp2Connections = true
            };

            var client = new HttpClient(handler);

            var request = new HttpRequestMessage(HttpMethod.Get, "https://localhost:8081/");
            request.Version = new Version(2, 0);

            using (HttpResponseMessage response = await client.SendAsync(request))
            {
                Console.WriteLine(await response.Content.ReadAsStringAsync());
            }
        }
    }
}
