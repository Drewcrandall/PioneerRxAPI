namespace PioneerRxAPI.Models.Facilities
{
    public class FacilityWing
    {
        public Guid FacilityWingID { get; set; }
        public Guid? FacilityID { get; set; }
        public string? FacilityName { get; set; }
        public string? WingText { get; set; }
        public int IsActive { get; set; }
    }
}
