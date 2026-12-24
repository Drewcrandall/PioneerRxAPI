using Newtonsoft.Json.Linq;
using PioneerRxAPI.Models.Request;

namespace PioneerRxAPI.Methods.Shipments
{
    /// <summary>
    /// Adds a tracking number to a sale and returns the ShipmentID. A sale can have several shipments, one
    /// per box. Read it back with ShipmentGet to be sure PioneerRx kept it.
    /// </summary>
    public class ShipmentAdd : PioneerRxMethod<Guid?>
    {
        public Guid SaleTransactionID { get; set; }

        /// <summary>Up to 40 characters.</summary>
        public string TrackingNumber { get; set; } = string.Empty;

        /// <summary>The carrier, e.g. "UPS". Up to 15 characters.</summary>
        public string ShipperName { get; set; } = string.Empty;

        /// <summary>
        /// PioneerRx makes one up when this isn't set. Set it to make a retry safe: PioneerRx rejects an ID
        /// it already has, so the same shipment can't be added twice.
        /// </summary>
        public Guid? ShipmentID { get; set; }

        /// <summary>1 = unknown (PioneerRx default), 5 = pending.</summary>
        public int? ShipperStatusTypeID { get; set; }

        /// <summary>0 = imported by a service such as this one (PioneerRx default), 1 = typed in by a person.</summary>
        public int? ManualEntry { get; set; }

        protected override string MethodName => nameof(ShipmentAdd);

        protected override void AddParameters(List<Parameter> parameters)
        {
            Add(parameters, "SaleTransactionID", SaleTransactionID);
            Add(parameters, "TrackingNumber", TrackingNumber);
            Add(parameters, "ShipperName", ShipperName);
            Add(parameters, "ShipmentID", ShipmentID);
            Add(parameters, "ShipperStatusTypeID", ShipperStatusTypeID);
            Add(parameters, "ManualEntry", ManualEntry);
        }

        protected override Guid? Parse(JObject results)
            => (Guid?)results.SelectToken("shipment[0].shipmentID");
    }
}
