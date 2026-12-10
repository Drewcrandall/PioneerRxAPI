using Newtonsoft.Json.Linq;
using PioneerRxAPI.Models.Items;
using PioneerRxAPI.Models.Request;

namespace PioneerRxAPI.Methods.Items
{
    /// <summary>Looks up a medication, normally from the MedicationID on an Rx.</summary>
    public class MedicationGet : PioneerRxMethod<List<Medication>>
    {
        public int MedicationID { get; set; }

        protected override string MethodName => nameof(MedicationGet);

        protected override void AddParameters(List<Parameter> parameters)
        {
            Add(parameters, "MedicationID", MedicationID);
        }

        protected override List<Medication> Parse(JObject results) => Set<Medication>(results, "medication");
    }
}
