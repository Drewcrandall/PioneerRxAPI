using Newtonsoft.Json.Linq;
using PioneerRxAPI.Models.Sales;
using PioneerRxAPI.Models.Request;

namespace PioneerRxAPI.Methods.Sales
{
    /// <summary>
    /// Returns the address on a Point of Sale transaction. It comes from the first patient on the sale; a
    /// patient with only a primary address gets that one back for both address types.
    /// </summary>
    public class SaleTransactionAddressGet : PioneerRxMethod<SaleTransactionAddressDetail>
    {
        public Guid SaleTransactionID { get; set; }

        /// <summary>1 = mailing (shipping), 2 = delivery.</summary>
        public int ReturnAddressTypeID { get; set; } = 1;

        /// <summary>1 = also return the sale's line items, 0 = address only (PioneerRx default).</summary>
        public int? IncludeSaleTransactionLineItems { get; set; }

        /// <summary>
        /// 1 = return nothing when the sale isn't paid for, 0 = return it anyway (PioneerRx default).
        /// </summary>
        public int? BlockIfCanNotCompletePOD { get; set; }

        protected override string MethodName => nameof(SaleTransactionAddressGet);

        protected override void AddParameters(List<Parameter> parameters)
        {
            Add(parameters, "SaleTransactionID", SaleTransactionID);
            Add(parameters, "ReturnAddressTypeID", ReturnAddressTypeID);
            Add(parameters, "IncludeSaleTransactionLineItems", IncludeSaleTransactionLineItems);
            Add(parameters, "BlockIfCanNotCompletePOD", BlockIfCanNotCompletePOD);
        }

        protected override SaleTransactionAddressDetail Parse(JObject results) => new()
        {
            Addresses = Set<SaleTransactionAddress>(results, "saleTransactionAddressGet"),
            LineItems = Set<SaleTransactionLineItem>(results, "saleTransactionLineItems")
        };
    }
}
