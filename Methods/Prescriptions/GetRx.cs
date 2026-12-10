using Newtonsoft.Json.Linq;
using PioneerRxAPI.Models.Prescriptions;
using PioneerRxAPI.Models.Request;

namespace PioneerRxAPI.Methods.Prescriptions
{
    /// <summary>
    /// PersonID alone returns the patient's Rxs; RxID alone returns that one Rx. At least one is required.
    /// </summary>
    public class GetRx : PioneerRxMethod<List<Rx>>
    {
        public Guid? PersonID { get; set; }
        public Guid? RxID { get; set; }

        /// <summary>
        /// 0 = all (default), 1 = active, 2 = expired in the last 90 days, 3 = expired,
        /// 4 = filled in the last 90 days, 5 = active and expired.
        /// </summary>
        public int? FilterTypeID { get; set; }

        protected override string MethodName => nameof(GetRx);

        protected override void AddParameters(List<Parameter> parameters)
        {
            Add(parameters, "PersonID", PersonID);
            Add(parameters, "RxID", RxID);
            Add(parameters, "FilterTypeID", FilterTypeID);
        }

        protected override List<Rx> Parse(JObject results) => Set<Rx>(results, "rx");
    }
}
