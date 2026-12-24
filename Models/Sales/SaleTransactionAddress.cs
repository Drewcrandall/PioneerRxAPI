namespace PioneerRxAPI.Models.Sales
{
    /// <summary>
    /// The address on a Point of Sale transaction, as PioneerRx gives it to the UPS, FedEx and USPS software.
    /// </summary>
    public class SaleTransactionAddress
    {
        public Guid SaleTransactionID { get; set; }
        public int? SaleReceiptNumber { get; set; }
        public int? OrderNum { get; set; }
        public string? Barcode { get; set; }
        public string? PatientFullNameFirstThenLast { get; set; }
        public string? PatientAddress { get; set; }
        public string? PatientCityStateZip { get; set; }
        public string? City { get; set; }
        public string? StateCode { get; set; }
        public string? ZipCode { get; set; }
        public string? PatientPhone { get; set; }
        public string? PatientCellPhone { get; set; }
        public string? Email { get; set; }
        public Guid? DeliveryShopperID { get; set; }
        public decimal? ShippingDeclaredValue { get; set; }
        public int? UseDeclaredValue { get; set; }

        /// <summary>1 = the sale is paid for, so a proof of delivery can complete it.</summary>
        public int? AllowSaleTransactionPODToComplete { get; set; }

        public string? PatientSaleComment { get; set; }
        public string? PatientDeliveryMethodComment { get; set; }
    }
}
