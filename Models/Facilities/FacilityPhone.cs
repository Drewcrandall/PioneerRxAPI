namespace PioneerRxAPI.Models.Facilities
{
    public class FacilityPhone
    {
        public Guid PhoneID { get; set; }
        public Guid? FacilityID { get; set; }
        public Guid? PhoneTypeID { get; set; }
        public string? PhoneTypeText { get; set; }
        public int? DisplaySequence { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Extension { get; set; }
    }
}
