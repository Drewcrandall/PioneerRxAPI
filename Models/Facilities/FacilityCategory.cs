namespace PioneerRxAPI.Models.Facilities
{
    public class FacilityCategory
    {
        public Guid CategoryID { get; set; }
        public Guid? FacilityID { get; set; }
        public string? CategoryText { get; set; }
        public string? CategoryDescription { get; set; }
        public int IsAutoFilter { get; set; }
    }
}
