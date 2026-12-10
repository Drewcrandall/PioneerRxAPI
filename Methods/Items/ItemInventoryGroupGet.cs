using Newtonsoft.Json.Linq;
using PioneerRxAPI.Models.Items;
using PioneerRxAPI.Models.Request;

namespace PioneerRxAPI.Methods.Items
{
    /// <summary>
    /// Returns every inventory group the item is in, with quantities and costs (AWP, WAC, last cost paid).
    /// </summary>
    public class ItemInventoryGroupGet : PioneerRxMethod<List<ItemInventoryGroup>>
    {
        public Guid ItemID { get; set; }
        public Guid? InventoryGroupID { get; set; }

        /// <summary>Valid values come from LookUpListDetailGet with LookUpListID = 52.</summary>
        public Guid? InventoryGroupTypeID { get; set; }

        /// <summary>1 = active inventory groups only (PioneerRx default), 0 = all.</summary>
        public int? ReturnActiveInventoryGroupsOnly { get; set; }

        protected override string MethodName => nameof(ItemInventoryGroupGet);

        protected override void AddParameters(List<Parameter> parameters)
        {
            Add(parameters, "ItemID", ItemID);
            Add(parameters, "InventoryGroupID", InventoryGroupID);
            Add(parameters, "InventoryGroupTypeID", InventoryGroupTypeID);
            Add(parameters, "ReturnActiveInventoryGroupsOnly", ReturnActiveInventoryGroupsOnly);
        }

        protected override List<ItemInventoryGroup> Parse(JObject results) => Set<ItemInventoryGroup>(results, "inventoryGroup");
    }
}
