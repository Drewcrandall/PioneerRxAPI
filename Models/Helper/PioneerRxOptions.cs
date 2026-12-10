namespace PioneerRxAPI.Models.Helper
{
    /// <summary>
    /// Connection details issued by PioneerRx on Enterprise enrollment.
    /// </summary>
    public class PioneerRxOptions
    {
        /// <summary>
        /// Name of the HttpClient the library asks IHttpClientFactory for. PioneerRx serves the API with a
        /// self-issued certificate, so register this client with a handler that trusts that certificate.
        /// </summary>
        public const string HttpClientName = "PioneerRx";

        /// <summary>Scheme and host of your Enterprise API, e.g. https://prx.example.com:8443</summary>
        public string BaseUrl { get; set; } = string.Empty;

        public string ApiKey { get; set; } = string.Empty;
        public string SharedSecret { get; set; } = string.Empty;

        /// <summary>Only needed for TestAsync. The test database uses its own key and secret.</summary>
        public string? TestApiKey { get; set; }
        public string? TestSharedSecret { get; set; }

        /// <summary>
        /// Default RequestedByEmployeeID (labeled Employee ID in the PioneerRx UI). A method's own
        /// RequestedByEmployeeID wins when both are set.
        /// </summary>
        public string? RequestedByEmployeeID { get; set; }

        internal bool HasTestCredentials =>
            !string.IsNullOrWhiteSpace(TestApiKey) && !string.IsNullOrWhiteSpace(TestSharedSecret);
    }
}
