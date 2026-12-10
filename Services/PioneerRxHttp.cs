using Newtonsoft.Json;
using PioneerRxAPI.Models.Helper;
using System.Net;
using System.Text;

namespace PioneerRxAPI.Services
{
    internal record PioneerRxResponse(HttpStatusCode StatusCode, bool IsSuccess, string Body, string? ReasonPhrase)
    {
        // Errors come back as a bare JSON string, e.g. "Invalid Method".
        public string ErrorMessage => string.IsNullOrWhiteSpace(Body)
            ? ReasonPhrase ?? StatusCode.ToString()
            : Body.Trim().Trim('"');
    }

    internal static class PioneerRxHttp
    {
        internal static async Task<PioneerRxResponse> SendAsync(
            IHttpClientFactory factory,
            PioneerRxOptions options,
            HttpMethod method,
            string path,
            string apiKey,
            string sharedSecret,
            object? body = null)
        {
            using HttpClient client = factory.CreateClient(PioneerRxOptions.HttpClientName);
            using var request = new HttpRequestMessage(method, $"{options.BaseUrl.TrimEnd('/')}/api/enterprise/{path}");

            PioneerRxSigner.AddHeaders(request, apiKey, sharedSecret);
            if (body != null)
            {
                request.Content = new StringContent(JsonConvert.SerializeObject(body), Encoding.UTF8, "application/json");
            }

            using HttpResponseMessage response = await client.SendAsync(request);
            string content = await response.Content.ReadAsStringAsync();
            return new PioneerRxResponse(response.StatusCode, response.IsSuccessStatusCode, content, response.ReasonPhrase);
        }
    }
}
