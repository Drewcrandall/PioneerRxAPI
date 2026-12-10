namespace PioneerRxAPI.Models.Facilities
{
    /// <summary>
    /// A patient's stay at a facility. The row with no DischargedOn is the patient's current facility.
    /// </summary>
    public class PatientFacility
    {
        public Guid PatientFacilityID { get; set; }
        public Guid? PersonID { get; set; }
        public Guid? FacilityID { get; set; }
        public string? FacilityName { get; set; }
        public string? FacilityGroup { get; set; }
        public Guid? FacilityWingID { get; set; }
        public string? FacilityWingText { get; set; }
        public DateTime? AdmittedOn { get; set; }
        public DateTime? DischargedOn { get; set; }
        public string? RoomNumber { get; set; }
        public string? Bed { get; set; }
        public string? MedicalRecordNumber { get; set; }
        public Guid? PrescriberIDPrimary { get; set; }
        public Guid? PrescriberIDAlternate { get; set; }
        public Guid? FacilityCycleFillID { get; set; }
    }
}
