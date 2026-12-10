namespace PioneerRxAPI.Models.Api
{
    /// <summary>One entry from method/list: a method this API key is allowed to call.</summary>
    public class MethodDefinition
    {
        public string MethodName { get; set; } = string.Empty;
        public string? Version { get; set; }
        public DateTime? AvailableOn { get; set; }
        public List<MethodParameterDefinition> Parameters { get; set; } = [];
    }

    public class MethodParameterDefinition
    {
        public string Name { get; set; } = string.Empty;
        public bool IsRequired { get; set; }
        public string? DataType { get; set; }
    }
}
