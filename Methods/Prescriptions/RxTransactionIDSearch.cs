using Newtonsoft.Json.Linq;
using PioneerRxAPI.Models.Prescriptions;
using PioneerRxAPI.Models.Request;

namespace PioneerRxAPI.Methods.Prescriptions
{
    /// <summary>Finds the RxTransactionID (and RxID) for an Rx number and refill number.</summary>
    public class RxTransactionIDSearch : PioneerRxMethod<List<RxTransactionIdResult>>
    {
        public int RxNumber { get; set; }
        public int RefillNumber { get; set; }

        protected override string MethodName => nameof(RxTransactionIDSearch);

        protected override void AddParameters(List<Parameter> parameters)
        {
            Add(parameters, "RxNumber", RxNumber);
            Add(parameters, "RefillNumber", RefillNumber);
        }

        protected override List<RxTransactionIdResult> Parse(JObject results) => Set<RxTransactionIdResult>(results, "rxTransactionID");
    }
}
