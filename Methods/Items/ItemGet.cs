using Newtonsoft.Json.Linq;
using PioneerRxAPI.Models.Items;
using PioneerRxAPI.Models.Request;

namespace PioneerRxAPI.Methods.Items
{
    public class ItemGet : PioneerRxMethod<List<Item>>
    {
        public Guid ItemID { get; set; }

        protected override string MethodName => nameof(ItemGet);

        protected override void AddParameters(List<Parameter> parameters)
        {
            Add(parameters, "ItemID", ItemID);
        }

        protected override List<Item> Parse(JObject results) => Set<Item>(results, "item");
    }
}
