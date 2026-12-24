namespace PioneerRxAPI.Models.Shipments
{
    public class Shipment
    {
        public Guid ShipmentID { get; set; }
        public DateTime? CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public int? ShipperStatusTypeID { get; set; }
        public string? ShipperStatusTypeText { get; set; }
        public string? SaleReceiptString { get; set; }
        public string? TrackingNumber { get; set; }
        public string? ShipperName { get; set; }
        public int? ManualEntry { get; set; }
        public Guid? CreatedBy { get; set; }
        public string? CreatedByName { get; set; }
        public Guid? ChangedBy { get; set; }
        public string? ChangedByName { get; set; }
    }
}
