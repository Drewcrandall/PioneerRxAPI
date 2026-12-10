namespace PioneerRxAPI.Models.Prescriptions
{
    public class RxTransactionIdResult
    {
        public int? RxNumber { get; set; }
        public Guid? RxID { get; set; }
        public int? RefillNumber { get; set; }
        public Guid? RxTransactionID { get; set; }
    }
}
