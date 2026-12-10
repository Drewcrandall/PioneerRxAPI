using PioneerRxAPI.Models.Helper;
using PioneerRxAPI.Services;

namespace PioneerRxAPI.Methods.Api
{
    /// <summary>
    /// Confirms the API key and signature are accepted. No request body.
    /// </summary>
    public class IsAuthenticated
    {
        public Task<PioneerRxApiResult<bool>> ProcessAsync(IHttpClientFactory factory, PioneerRxOptions options)
            => SendAsync(factory, options, options.ApiKey, options.SharedSecret);

        /// <summary>Checks the test key and secret instead of the live ones.</summary>
        public Task<PioneerRxApiResult<bool>> TestAsync(IHttpClientFactory factory, PioneerRxOptions options)
        {
            if (!options.HasTestCredentials)
            {
                return Task.FromResult(new PioneerRxApiResult<bool>
                {
                    Success = false,
                    Message = "TestApiKey and TestSharedSecret must be set to check the test credentials."
                });
            }
            return SendAsync(factory, options, options.TestApiKey!, options.TestSharedSecret!);
        }

        private static async Task<PioneerRxApiResult<bool>> SendAsync(
            IHttpClientFactory factory, PioneerRxOptions options, string apiKey, string sharedSecret)
        {
            var response = await PioneerRxHttp.SendAsync(factory, options, HttpMethod.Post, "IsAuthenticated", apiKey, sharedSecret);

            return new PioneerRxApiResult<bool>
            {
                Success = response.IsSuccess,
                StatusCode = response.StatusCode,
                Data = response.IsSuccess,
                Message = response.IsSuccess ? "Authenticated." : response.ErrorMessage
            };
        }
    }
}
