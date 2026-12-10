using Newtonsoft.Json.Linq;
using PioneerRxAPI.Models.Facilities;
using PioneerRxAPI.Models.Request;

namespace PioneerRxAPI.Methods.Facilities
{
    /// <summary>
    /// PersonID alone returns the patient's facility history (the row with no discharge date is current);
    /// PatientFacilityID alone returns that one row. At least one is required.
    /// </summary>
    public class GetPatientFacility : PioneerRxMethod<List<PatientFacility>>
    {
        public Guid? PersonID { get; set; }
        public Guid? PatientFacilityID { get; set; }

        protected override string MethodName => nameof(GetPatientFacility);

        protected override void AddParameters(List<Parameter> parameters)
        {
            Add(parameters, "PersonID", PersonID);
            Add(parameters, "PatientFacilityID", PatientFacilityID);
        }

        protected override List<PatientFacility> Parse(JObject results) => Set<PatientFacility>(results, "patientFacility");
    }
}
