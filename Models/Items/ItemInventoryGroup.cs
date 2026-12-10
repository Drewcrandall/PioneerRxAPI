using Newtonsoft.Json;

namespace PioneerRxAPI.Models.Items
{
    /// <summary>One inventory group an item is in, with its quantities and costs.</summary>
    public class ItemInventoryGroup
    {
        public Guid ItemID { get; set; }
        public Guid? InventoryGroupID { get; set; }
        public Guid? InventoryGroupTypeID { get; set; }
        public string? InventoryGroupTypeUserDefinedTypeText { get; set; }
        public int? InventoryGroupTypeEnum { get; set; }
        public decimal? OnHandQuantity { get; set; }
        public decimal? OnOrderQuantity { get; set; }

        // Spelled this way in the PioneerRx response.
        [JsonProperty("equivelantOnHandQuantity")]
        public decimal? EquivalentOnHandQuantity { get; set; }

        [JsonProperty("equivelantOnOrderQuantity")]
        public decimal? EquivalentOnOrderQuantity { get; set; }

        public int? InventoryMethodID { get; set; }
        public string? InventoryMethodText { get; set; }
        public decimal? PreferredCostForProfit { get; set; }
        public decimal? PreferredCostForPricing { get; set; }
        public decimal? AverageReceivedCost { get; set; }
        public decimal? LastCostPaid { get; set; }
        public DateTime? LastCostPaidDate { get; set; }
        public decimal? PreferredWAC { get; set; }
        public decimal? PreferredAWP { get; set; }
        public decimal? PreferredRebateCost { get; set; }
        public decimal? MFP { get; set; }
        public Guid? InventoryGroupStatusTypeID { get; set; }
        public string? InventoryGroupStatusTypeText { get; set; }
        public DateTime? InventoryGroupStatusChangedOn { get; set; }
    }
}
