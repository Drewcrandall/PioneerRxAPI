namespace PioneerRxAPI.Models.Sales
{
    public class SaleTransactionSearchResult
    {
        public Guid SaleTransactionID { get; set; }
        public DateTime? PostingDate { get; set; }
        public int? TransactionStatusID { get; set; }
        public string? TransactionStatusText { get; set; }
        public int? SaleReceiptNumber { get; set; }
        public string? ReceiptBarCode { get; set; }
        public DateTime? SaleCompletedOn { get; set; }
        public int? DeliveryStatusTypeID { get; set; }
        public string? DeliveryStatusTypeText { get; set; }
    }
}
