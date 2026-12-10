using Newtonsoft.Json.Linq;
using PioneerRxAPI.Models.Facilities;
using PioneerRxAPI.Models.Request;

namespace PioneerRxAPI.Methods.Facilities
{
    /// <summary>
    /// Returns a facility with its wings, categories, addresses, inventory groups and phones.
    /// </summary>
    public class GetFacility : PioneerRxMethod<FacilityDetail>
    {
        public Guid FacilityID { get; set; }

        protected override string MethodName => nameof(GetFacility);

        protected override void AddParameters(List<Parameter> parameters)
        {
            Add(parameters, "FacilityID", FacilityID);
        }

        protected override FacilityDetail Parse(JObject results) => new()
        {
            Facilities = Set<Facility>(results, "facility"),
            Wings = Set<FacilityWing>(results, "facilityWing"),
            Categories = Set<FacilityCategory>(results, "facilityCategory"),
            Addresses = Set<FacilityAddress>(results, "facilityAddress"),
            InventoryGroups = Set<FacilityInventoryGroup>(results, "facilityInventoryGroup"),
            Phones = Set<FacilityPhone>(results, "facilityPhone")
        };
    }
}
