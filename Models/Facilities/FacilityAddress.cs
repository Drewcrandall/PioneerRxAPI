namespace PioneerRxAPI.Models.Facilities
{
    public class FacilityAddress
    {
        public Guid AddressID { get; set; }
        public Guid? FacilityID { get; set; }
        public Guid? AddressTypeID { get; set; }
        public string? AddressTypeText { get; set; }
        public int? DisplaySequence { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? StateCode { get; set; }
        public string? ZipCode { get; set; }
        public string? Country { get; set; }
        public DateTime? ChangedOn { get; set; }
        public Guid? ChangedByID { get; set; }
        public string? ChangedByName { get; set; }
        public Guid? ChangedAtID { get; set; }
        public string? ChangedAtLocation { get; set; }
    }
}
