using Newtonsoft.Json.Linq;
using PioneerRxAPI.Models.Shipments;
using PioneerRxAPI.Models.Request;

namespace PioneerRxAPI.Methods.Shipments
{
    /// <summary>Returns one shipment; an empty list when PioneerRx has no shipment with that ID.</summary>
    public class ShipmentGet : PioneerRxMethod<List<Shipment>>
    {
        public Guid ShipmentID { get; set; }

        protected override string MethodName => nameof(ShipmentGet);

        protected override void AddParameters(List<Parameter> parameters)
        {
            Add(parameters, "ShipmentID", ShipmentID);
        }

        protected override List<Shipment> Parse(JObject results) => Set<Shipment>(results, "shipmentInformation");
    }
}
