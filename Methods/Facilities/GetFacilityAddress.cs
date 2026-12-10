using Newtonsoft.Json.Linq;
using PioneerRxAPI.Models.Facilities;
using PioneerRxAPI.Models.Request;

namespace PioneerRxAPI.Methods.Facilities
{
    /// <summary>
    /// FacilityID alone returns every address on the facility; AddressID alone returns that one address.
    /// At least one is required.
    /// </summary>
    public class GetFacilityAddress : PioneerRxMethod<List<FacilityAddress>>
    {
        public Guid? FacilityID { get; set; }
        public Guid? AddressID { get; set; }

        protected override string MethodName => nameof(GetFacilityAddress);

        protected override void AddParameters(List<Parameter> parameters)
        {
            Add(parameters, "FacilityID", FacilityID);
            Add(parameters, "AddressID", AddressID);
        }

        protected override List<FacilityAddress> Parse(JObject results) => Set<FacilityAddress>(results, "facilityAddress");
    }
}
