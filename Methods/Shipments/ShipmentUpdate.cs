using Newtonsoft.Json.Linq;
using PioneerRxAPI.Models.Request;

namespace PioneerRxAPI.Methods.Shipments
{
    /// <summary>
    /// Replaces the tracking number, carrier and status on an existing shipment. PioneerRx requires every
    /// field. It returns nothing, so Data is true whenever the call succeeds.
    /// </summary>
    public class ShipmentUpdate : PioneerRxMethod<bool>
    {
        public Guid ShipmentID { get; set; }

        /// <summary>Up to 40 characters.</summary>
        public string TrackingNumber { get; set; } = string.Empty;

        /// <summary>The carrier, e.g. "UPS". Up to 15 characters.</summary>
        public string ShipperName { get; set; } = string.Empty;

        /// <summary>1 = unknown, 5 = pending, 6 = in transit.</summary>
        public int ShipperStatusTypeID { get; set; } = 1;

        /// <summary>
        /// 0 = imported by a service such as this one, 1 = typed in by a person. Leave it at 0 when a sale
        /// has more than one box: with 1, PioneerRx deletes every other shipment on the same receipt.
        /// </summary>
        public int ManualEntry { get; set; }

        protected override string MethodName => nameof(ShipmentUpdate);

        protected override void AddParameters(List<Parameter> parameters)
        {
            Add(parameters, "ShipmentID", ShipmentID);
            Add(parameters, "TrackingNumber", TrackingNumber);
            Add(parameters, "ShipperName", ShipperName);
            Add(parameters, "ShipperStatusTypeID", ShipperStatusTypeID);
            Add(parameters, "ManualEntry", ManualEntry);
        }

        protected override bool Parse(JObject results) => true;
    }
}
