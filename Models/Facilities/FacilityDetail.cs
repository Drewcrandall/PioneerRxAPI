namespace PioneerRxAPI.Models.Facilities
{
    /// <summary>
    /// GetFacility returns the facility plus the result sets of GetFacilityWing, GetFacilityCategory,
    /// GetFacilityAddress, GetFacilityInventoryGroup and GetFacilityPhone in one call.
    /// </summary>
    public class FacilityDetail
    {
        public List<Facility> Facilities { get; set; } = [];
        public List<FacilityWing> Wings { get; set; } = [];
        public List<FacilityCategory> Categories { get; set; } = [];
        public List<FacilityAddress> Addresses { get; set; } = [];
        public List<FacilityInventoryGroup> InventoryGroups { get; set; } = [];
        public List<FacilityPhone> Phones { get; set; } = [];

        public Facility? Facility => Facilities.FirstOrDefault();
    }
}
