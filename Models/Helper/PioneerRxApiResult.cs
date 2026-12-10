using System.Net;

namespace PioneerRxAPI.Models.Helper
{
    public class PioneerRxApiResult<T>
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public HttpStatusCode StatusCode { get; set; }
        public T Data { get; set; } = default!;

        public bool IsSuccess() => Success;
        public bool IsUnauthorized() => StatusCode == HttpStatusCode.Unauthorized;
        public bool IsBadRequest() => StatusCode == HttpStatusCode.BadRequest;
    }
}
