namespace PioneerRxAPI.Models.Facilities
{
    /// <summary>
    /// A SearchFacility row. Unlike GetFacility it carries FacilityGroup and the primary contact fields.
    /// </summary>
    public class FacilitySearchResult
    {
        public Guid FacilityID { get; set; }
        public string? FacilityName { get; set; }
        public Guid? FacilityTypeID { get; set; }
        public string? FacilityTypeText { get; set; }
        public string? FacilityGroup { get; set; }
        public string? LegacyNumber { get; set; }
        public string? PrimaryPhone { get; set; }
        public string? PrimaryAddress { get; set; }
        public string? PrimaryCity { get; set; }
        public string? PrimaryStateCode { get; set; }
        public string? PrimaryZipCode { get; set; }
        public string? NPI { get; set; }
        public string? AlternateID { get; set; }
        public string? NCPDP { get; set; }
        public Guid? StatusTypeID { get; set; }
        public string? StatusTypeText { get; set; }
        public int IsActiveStatus { get; set; }
    }
}
