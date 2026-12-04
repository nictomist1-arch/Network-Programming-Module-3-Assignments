using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace Module05
{
    internal static class WebApi
    {
        private static readonly HttpClient client = new HttpClient(new HttpClientHandler
        {
            AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate
        }) { Timeout = TimeSpan.FromSeconds(25) };

        static WebApi()
        {
            client.DefaultRequestHeaders.UserAgent.ParseAdd("NetworkHomework/1.0 (WinForms coursework)");
        }

        public static async Task<T> GetJsonAsync<T>(string url, string accessError = null)
        {
            using (HttpResponseMessage response = await client.GetAsync(url))
            {
                if (response.StatusCode == HttpStatusCode.Unauthorized && accessError != null)
                    throw new InvalidOperationException(accessError);

                response.EnsureSuccessStatusCode();
                string json = await response.Content.ReadAsStringAsync();
                return new JavaScriptSerializer().Deserialize<T>(json);
            }
        }

        public static Task<byte[]> GetBytesAsync(string url)
        {
            return client.GetByteArrayAsync(url);
        }
    }
}
