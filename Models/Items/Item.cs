using Newtonsoft.Json;

namespace PioneerRxAPI.Models.Items
{
    public class Item
    {
        public Guid ItemID { get; set; }
        public int? ItemTypeID { get; set; }
        public string? ItemTypeText { get; set; }
        public string? ItemName { get; set; }
        public string? PrintName { get; set; }
        public string? Upc { get; set; }
        public string? Upc12WithCheckDigit { get; set; }
        public string? Ndc { get; set; }
        public string? Manufacturer { get; set; }
        public Guid? DepartmentID { get; set; }
        public string? DepartmentName { get; set; }
        public int? LabelTypeID { get; set; }
        public string? LabelTypeText { get; set; }
        public int? DrugClassID { get; set; }
        public string? DrugClassText { get; set; }
        public int? DeaSchedule { get; set; }
        public string? Cpt { get; set; }
        public string? Hcpc { get; set; }
        public string? Hicl { get; set; }
        public string? Gcn { get; set; }
        public string? Upn { get; set; }
        public string? LegacyNumber { get; set; }
        public string? AlternateID { get; set; }
        public int? ItemAdministrationID { get; set; }
        public string? ItemAdministrationText { get; set; }
        public int? NcpdpAdministrationID { get; set; }
        public int? DosageFormID { get; set; }
        public string? DosageFormText { get; set; }
        public int? NcpdpDosageFormID { get; set; }
        public int? DispensingUnitID { get; set; }
        public string? DispensingUnitText { get; set; }
        public int? NcpdpDispensingUnitID { get; set; }
        public decimal? UnitsPerLabel { get; set; }
        public decimal? StockSize { get; set; }
        public int? PackageTypeID { get; set; }
        public string? PackageTypeText { get; set; }
        public string? Strength { get; set; }
        public int? DefaultDaysSupply { get; set; }

        // Spelled this way in the PioneerRx response.
        [JsonProperty("defualtDirections")]
        public string? DefaultDirections { get; set; }

        public int IsSoldOTC { get; set; }
        public string? RefrigerationTypeID { get; set; }
        public string? RefrigerationTypeText { get; set; }
        public string? CriticalComment { get; set; }
        public string? InformationalComment { get; set; }
        public string? HiddenComment { get; set; }
        public string? SaleComment { get; set; }
        public int NeedsReview { get; set; }
        public DateTime? DateAdded { get; set; }
        public Guid? StatusTypeID { get; set; }
        public string? StatusTypeText { get; set; }
        public int IsActiveStatus { get; set; }
        public DateTime? StatusChangedOn { get; set; }
        public DateTime? ChangedOn { get; set; }
        public Guid? ChangedByID { get; set; }
        public string? ChangedByName { get; set; }
        public Guid? ChangedAt { get; set; }
        public string? ChangedAtLocation { get; set; }
        public int IsDeleted { get; set; }
        public int IsIv { get; set; }
        public int IsFlex { get; set; }
    }
}
