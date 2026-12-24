namespace PioneerRxAPI.Models.Sales
{
    public class SaleTransactionLineItem
    {
        public Guid SaleTransactionID { get; set; }
        public Guid? SaleTransactionDetailID { get; set; }
        public int? ReferenceTypeEnum { get; set; }
        public decimal? Quantity { get; set; }

        /// <summary>RxNumber-RefillNumber for a prescription, the item name for an OTC item.</summary>
        public string? LineItemDescription { get; set; }
    }
}
