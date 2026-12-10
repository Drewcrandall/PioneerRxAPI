using Newtonsoft.Json;
using PioneerRxAPI.Models.Api;
using PioneerRxAPI.Models.Helper;
using PioneerRxAPI.Services;

namespace PioneerRxAPI.Methods.Api
{
    /// <summary>
    /// Lists the methods this API key can call, with their parameters. PioneerRx enables methods per
    /// customer, so this is the source of truth for what your account has.
    /// </summary>
    public class MethodList
    {
        public async Task<PioneerRxApiResult<List<MethodDefinition>>> ProcessAsync(IHttpClientFactory factory, PioneerRxOptions options)
        {
            var response = await PioneerRxHttp.SendAsync(factory, options, HttpMethod.Get, "method/list", options.ApiKey, options.SharedSecret);

            var result = new PioneerRxApiResult<List<MethodDefinition>>
            {
                Success = false,
                StatusCode = response.StatusCode
            };

            if (response.IsSuccess)
            {
                result.Success = true;
                result.Data = JsonConvert.DeserializeObject<List<MethodDefinition>>(response.Body) ?? [];
                result.Message = "Method list retrieved successfully.";
            }
            else
            {
                result.Message = response.ErrorMessage;
            }
            return result;
        }
    }
}
