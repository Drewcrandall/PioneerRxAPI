using Newtonsoft.Json.Linq;
using PioneerRxAPI.Models.Request;

namespace PioneerRxAPI.Methods.Prescriptions
{
    /// <summary>
    /// Returns the raw result sets: the PioneerRx docs give no response example for this method, so there
    /// is no typed model yet. Use SampleAsync to see the shape.
    /// </summary>
    public class GetRxTransaction : PioneerRxMethod<JObject>
    {
        public Guid? RxID { get; set; }
        public Guid? RxTransactionID { get; set; }

        protected override string MethodName => nameof(GetRxTransaction);

        protected override void AddParameters(List<Parameter> parameters)
        {
            Add(parameters, "RxID", RxID);
            Add(parameters, "RxTransactionID", RxTransactionID);
        }

        protected override JObject Parse(JObject results) => results;
    }
}
