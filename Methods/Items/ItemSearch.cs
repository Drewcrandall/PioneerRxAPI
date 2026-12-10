using Newtonsoft.Json.Linq;
using PioneerRxAPI.Models.Items;
using PioneerRxAPI.Models.Request;

namespace PioneerRxAPI.Methods.Items
{
    /// <summary>
    /// At least one criterion is required. Criteria are ANDed together, and a % in any value switches that
    /// criterion from equals to LIKE (e.g. NDC = "69315%").
    /// </summary>
    public class ItemSearch : PioneerRxMethod<List<ItemSearchResult>>
    {
        public string? AlternateID { get; set; }
        public int? DeaSchedule { get; set; }
        public Guid? DepartmentID { get; set; }
        public int? DispensingUnitID { get; set; }
        public int? DrugClassID { get; set; }
        public string? GCN { get; set; }
        public int? IsActive { get; set; }
        public int? IsDeleted { get; set; }
        public string? ItemGroup { get; set; }
        public Guid? ItemID { get; set; }
        public string? ItemName { get; set; }
        public string? ItemPrintName { get; set; }
        public int? ItemTypeID { get; set; }
        public int? LabelTypeID { get; set; }
        public string? LegacyNumber { get; set; }

        /// <summary>Sent as "Manufacture", the parameter name PioneerRx documents.</summary>
        public string? Manufacturer { get; set; }

        public string? NDC { get; set; }
        public Guid? StatusTypeID { get; set; }
        public string? UPC { get; set; }
        public string? Upc12WithCheckDigit { get; set; }

        protected override string MethodName => nameof(ItemSearch);

        protected override void AddParameters(List<Parameter> parameters)
        {
            Add(parameters, "AlternateID", AlternateID);
            Add(parameters, "DeaSchedule", DeaSchedule);
            Add(parameters, "DepartmentID", DepartmentID);
            Add(parameters, "DispensingUnitID", DispensingUnitID);
            Add(parameters, "DrugClassID", DrugClassID);
            Add(parameters, "GCN", GCN);
            Add(parameters, "IsActive", IsActive);
            Add(parameters, "IsDeleted", IsDeleted);
            Add(parameters, "ItemGroup", ItemGroup);
            Add(parameters, "ItemID", ItemID);
            Add(parameters, "ItemName", ItemName);
            Add(parameters, "ItemPrintName", ItemPrintName);
            Add(parameters, "ItemTypeID", ItemTypeID);
            Add(parameters, "LabelTypeID", LabelTypeID);
            Add(parameters, "LegacyNumber", LegacyNumber);
            Add(parameters, "Manufacture", Manufacturer);
            Add(parameters, "NDC", NDC);
            Add(parameters, "StatusTypeID", StatusTypeID);
            Add(parameters, "UPC", UPC);
            Add(parameters, "Upc12WithCheckDigit", Upc12WithCheckDigit);
        }

        protected override List<ItemSearchResult> Parse(JObject results) => Set<ItemSearchResult>(results, "itemSearchResults");
    }
}
