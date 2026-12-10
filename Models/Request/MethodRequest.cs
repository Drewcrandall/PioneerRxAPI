namespace PioneerRxAPI.Models.Request
{
    /// <summary>
    /// The body every Enterprise API call posts. The operation is picked by MethodName, not by the URL.
    /// </summary>
    public record MethodRequest(string MethodName, string Version, List<Parameter> ParameterCollection);
}
