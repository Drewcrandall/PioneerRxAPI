using Newtonsoft.Json.Linq;
using PioneerRxAPI.Models.Sales;
using PioneerRxAPI.Models.Request;

namespace PioneerRxAPI.Methods.Sales
{
    /// <summary>
    /// Finds Point of Sale transactions, e.g. by the barcode on a receipt. At least one criterion is
    /// required. Criteria are ANDed together, and a % in ReceiptBarcode switches it from equals to LIKE.
    /// </summary>
    public class SaleTransactionSearch : PioneerRxMethod<List<SaleTransactionSearchResult>>
    {
        /// <summary>The barcode as scanned, including the leading S (e.g. "S0000444073").</summary>
        public string? ReceiptBarcode { get; set; }

        public int? SaleReceiptNumber { get; set; }
        public DateOnly? PostingDateBegin { get; set; }
        public DateOnly? PostingDateEnd { get; set; }
        public DateTime? SaleCompletedOnBegin { get; set; }
        public DateTime? SaleCompletedOnEnd { get; set; }

        protected override string MethodName => nameof(SaleTransactionSearch);

        protected override void AddParameters(List<Parameter> parameters)
        {
            Add(parameters, "ReceiptBarcode", ReceiptBarcode);
            Add(parameters, "SaleReceiptNumber", SaleReceiptNumber);
            Add(parameters, "PostingDateBegin", PostingDateBegin);
            Add(parameters, "PostingDateEnd", PostingDateEnd);
            Add(parameters, "SaleCompletedOnBegin", SaleCompletedOnBegin);
            Add(parameters, "SaleCompletedOnEnd", SaleCompletedOnEnd);
        }

        protected override List<SaleTransactionSearchResult> Parse(JObject results)
            => Set<SaleTransactionSearchResult>(results, "saleTransactionSearchResults");
    }
}
