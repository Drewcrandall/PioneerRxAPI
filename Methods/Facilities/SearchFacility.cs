using Newtonsoft.Json.Linq;
using PioneerRxAPI.Models.Facilities;
using PioneerRxAPI.Models.Request;

namespace PioneerRxAPI.Methods.Facilities
{
    /// <summary>
    /// At least one criterion is required. Criteria are ANDed together, and a % in any value switches that
    /// criterion from equals to LIKE (e.g. FacilityName = "b%").
    /// </summary>
    public class SearchFacility : PioneerRxMethod<List<FacilitySearchResult>>
    {
        public string? AlternateID { get; set; }
        public string? FacilityGroup { get; set; }
        public string? FacilityName { get; set; }

        /// <summary>Valid values come from LookUpListDetailGet with LookUpListID = 39.</summary>
        public Guid? FacilityTypeID { get; set; }

        /// <summary>1 = active facilities only (PioneerRx default), 0 = all statuses.</summary>
        public int? IsActive { get; set; }

        public string? LegacyNumber { get; set; }
        public string? NCPDP { get; set; }
        public string? NPI { get; set; }
        public string? PrimaryAddress { get; set; }
        public string? PrimaryCity { get; set; }
        public string? PrimaryPhone { get; set; }
        public string? PrimaryStateCode { get; set; }
        public string? PrimaryZipCode { get; set; }

        protected override string MethodName => nameof(SearchFacility);

        protected override void AddParameters(List<Parameter> parameters)
        {
            Add(parameters, "AlternateID", AlternateID);
            Add(parameters, "FacilityGroup", FacilityGroup);
            Add(parameters, "FacilityName", FacilityName);
            Add(parameters, "FacilityTypeID", FacilityTypeID);
            Add(parameters, "IsActive", IsActive);
            Add(parameters, "LegacyNumber", LegacyNumber);
            Add(parameters, "NCPDP", NCPDP);
            Add(parameters, "NPI", NPI);
            Add(parameters, "PrimaryAddress", PrimaryAddress);
            Add(parameters, "PrimaryCity", PrimaryCity);
            Add(parameters, "PrimaryPhone", PrimaryPhone);
            Add(parameters, "PrimaryStateCode", PrimaryStateCode);
            Add(parameters, "PrimaryZipCode", PrimaryZipCode);
        }

        protected override List<FacilitySearchResult> Parse(JObject results) => Set<FacilitySearchResult>(results, "facility");
    }
}
