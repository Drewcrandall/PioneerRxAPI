namespace PioneerRxAPI.Models.Facilities
{
    public class FacilityInventoryGroup
    {
        public Guid? InventoryGroupTypeID { get; set; }
        public Guid? FacilityID { get; set; }
        public string? InventoryGroupTypeText { get; set; }
        public int IsActive { get; set; }
        public string? ExternalID { get; set; }
    }
}
