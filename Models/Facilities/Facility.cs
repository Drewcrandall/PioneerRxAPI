namespace PioneerRxAPI.Models.Facilities
{
    public class Facility
    {
        public Guid FacilityID { get; set; }
        public string? FacilityName { get; set; }
        public Guid? FacilityTypeID { get; set; }
        public string? FacilityTypeText { get; set; }
        public Guid? StatusTypeID { get; set; }
        public string? StatusTypeText { get; set; }
        public int IsActiveStatus { get; set; }
        public DateTime? StatusChangedOn { get; set; }
        public DateTime? CreatedOn { get; set; }
        public DateTime? ChangedOn { get; set; }
        public Guid? ChangedByID { get; set; }
        public string? ChangedByName { get; set; }
        public Guid? ChangedAtID { get; set; }
        public string? ChangedAtLocation { get; set; }
    }
}
