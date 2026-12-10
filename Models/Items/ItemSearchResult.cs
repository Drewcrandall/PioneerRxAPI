namespace PioneerRxAPI.Models.Items
{
    public class ItemSearchResult
    {
        public Guid ItemID { get; set; }
        public int? ItemTypeID { get; set; }
        public string? ItemTypeText { get; set; }
        public string? ItemName { get; set; }
        public string? PrintName { get; set; }
        public string? ItemGroup { get; set; }
        public string? Upc { get; set; }
        public string? Upc12WithCheckDigit { get; set; }
        public string? Ndc { get; set; }
        public Guid? DepartmentID { get; set; }
        public string? DepartmentName { get; set; }
        public int? LabelTypeID { get; set; }
        public string? LabelTypeText { get; set; }
        public int? DrugClassID { get; set; }
        public string? DrugClassText { get; set; }
        public int? DeaSchedule { get; set; }
        public string? Manufacturer { get; set; }
        public string? Gcn { get; set; }
        public string? LegacyNumber { get; set; }
        public int? DispensingUnitID { get; set; }
        public string? DispensingUnitText { get; set; }
        public decimal? StockSize { get; set; }
        public string? Strength { get; set; }
        public Guid? StatusTypeID { get; set; }
        public string? StatusTypeText { get; set; }
        public int IsActiveStatus { get; set; }
        public int IsDeleted { get; set; }
    }
}
