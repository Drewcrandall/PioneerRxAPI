using Newtonsoft.Json.Linq;
using PioneerRxAPI.Models.Helper;
using PioneerRxAPI.Models.Request;
using PioneerRxAPI.Services;
using System.Globalization;

namespace PioneerRxAPI.Methods
{
    /// <summary>
    /// Base for every PioneerRx Enterprise API method. PioneerRx exposes a few fixed URLs and picks the
    /// operation from MethodName in the request body, so building the body, signing and posting live here.
    /// A method class only declares its parameters and how to read its result sets.
    /// </summary>
    public abstract class PioneerRxMethod<T>
    {
        /// <summary>
        /// Labeled Employee ID in the PioneerRx UI. Falls back to PioneerRxOptions.RequestedByEmployeeID.
        /// </summary>
        public string? RequestedByEmployeeID { get; set; }

        protected abstract string MethodName { get; }
        protected virtual string Version => "1.0";

        protected abstract void AddParameters(List<Parameter> parameters);

        /// <summary>Reads the typed data out of the response's "results" object.</summary>
        protected abstract T Parse(JObject results);

        /// <summary>Runs the method against live data (method/process).</summary>
        public Task<PioneerRxApiResult<T>> ProcessAsync(IHttpClientFactory factory, PioneerRxOptions options)
            => SendAsync(factory, options, "method/process", options.ApiKey, options.SharedSecret);

        /// <summary>Runs the method against the test database (method/test/process) with the test key and secret.</summary>
        public Task<PioneerRxApiResult<T>> TestAsync(IHttpClientFactory factory, PioneerRxOptions options)
        {
            if (!options.HasTestCredentials)
            {
                return Task.FromResult(new PioneerRxApiResult<T>
                {
                    Success = false,
                    Message = "TestApiKey and TestSharedSecret must be set to call the test database."
                });
            }
            return SendAsync(factory, options, "method/test/process", options.TestApiKey!, options.TestSharedSecret!);
        }

        /// <summary>Returns mock data in the same shape as ProcessAsync (method/sample).</summary>
        public Task<PioneerRxApiResult<T>> SampleAsync(IHttpClientFactory factory, PioneerRxOptions options)
            => SendAsync(factory, options, "method/sample", options.ApiKey, options.SharedSecret);

        /// <summary>
        /// Checks the parameters without running the method (method/validate). Data is true when PioneerRx
        /// accepts them; otherwise Message holds its reason, e.g. "FacilityID is a required parameter".
        /// </summary>
        public async Task<PioneerRxApiResult<bool>> ValidateAsync(IHttpClientFactory factory, PioneerRxOptions options)
        {
            var response = await PioneerRxHttp.SendAsync(factory, options, HttpMethod.Post, "method/validate",
                options.ApiKey, options.SharedSecret, BuildRequest(options));

            return new PioneerRxApiResult<bool>
            {
                Success = response.IsSuccess,
                StatusCode = response.StatusCode,
                Data = response.IsSuccess,
                Message = response.IsSuccess ? $"{MethodName} parameters are valid." : response.ErrorMessage
            };
        }

        private async Task<PioneerRxApiResult<T>> SendAsync(
            IHttpClientFactory factory, PioneerRxOptions options, string path, string apiKey, string sharedSecret)
        {
            var response = await PioneerRxHttp.SendAsync(factory, options, HttpMethod.Post, path,
                apiKey, sharedSecret, BuildRequest(options));

            var result = new PioneerRxApiResult<T>
            {
                Success = false,
                StatusCode = response.StatusCode
            };

            if (response.IsSuccess)
            {
                var results = JObject.Parse(response.Body)["results"] as JObject ?? new JObject();
                result.Success = true;
                result.Data = Parse(results);
                result.Message = $"{MethodName} processed successfully.";
            }
            else
            {
                result.Message = response.ErrorMessage;
            }
            return result;
        }

        private MethodRequest BuildRequest(PioneerRxOptions options)
        {
            var parameters = new List<Parameter>();
            Add(parameters, "RequestedByEmployeeID", RequestedByEmployeeID ?? options.RequestedByEmployeeID);
            AddParameters(parameters);
            return new MethodRequest(MethodName, Version, parameters);
        }

        // Unset values are left out of the request rather than sent empty.
        protected static void Add(List<Parameter> parameters, string name, string? value)
        {
            if (!string.IsNullOrWhiteSpace(value)) parameters.Add(new Parameter(name, value));
        }

        protected static void Add(List<Parameter> parameters, string name, Guid? value)
        {
            if (value.HasValue) parameters.Add(new Parameter(name, value.Value.ToString()));
        }

        protected static void Add(List<Parameter> parameters, string name, int? value)
        {
            if (value.HasValue) parameters.Add(new Parameter(name, value.Value.ToString(CultureInfo.InvariantCulture)));
        }

        protected static void Add(List<Parameter> parameters, string name, DateOnly? value)
        {
            if (value.HasValue) parameters.Add(new Parameter(name, value.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)));
        }

        protected static void Add(List<Parameter> parameters, string name, DateTime? value)
        {
            if (value.HasValue) parameters.Add(new Parameter(name, value.Value.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)));
        }

        /// <summary>Reads one named result set; a missing set comes back as an empty list.</summary>
        protected static List<TItem> Set<TItem>(JObject results, string name)
            => results[name]?.ToObject<List<TItem>>() ?? [];
    }
}
