namespace PioneerRxAPI.Models.Sales
{
    /// <summary>
    /// SaleTransactionAddressGet returns the address, plus the sale's line items when they are asked for.
    /// </summary>
    public class SaleTransactionAddressDetail
    {
        public List<SaleTransactionAddress> Addresses { get; set; } = [];

        /// <summary>Empty unless IncludeSaleTransactionLineItems was 1.</summary>
        public List<SaleTransactionLineItem> LineItems { get; set; } = [];

        public SaleTransactionAddress? Address => Addresses.FirstOrDefault();
    }
}
