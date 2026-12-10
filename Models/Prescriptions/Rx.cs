using Newtonsoft.Json;

namespace PioneerRxAPI.Models.Prescriptions
{
    public class Rx
    {
        public Guid RxID { get; set; }
        public int? RxNumber { get; set; }
        public string? LegacyRxNumber { get; set; }
        public Guid? PharmacistID { get; set; }
        public Guid? PersonID { get; set; }
        public Guid? PrescriberID { get; set; }
        public Guid? SupervisorID { get; set; }
        public int? MedicationID { get; set; }
        public string? MedicationDescription { get; set; }
        public Guid? PrescribedItemID { get; set; }
        public string? Gcn { get; set; }
        public Guid? PrescribedIvID { get; set; }
        public int? PrescribedItemTypeID { get; set; }
        public string? PrescribedItemTypeText { get; set; }
        public int? DispenseAsWritten { get; set; }
        public int AutoRefill { get; set; }
        public DateTime? DateWritten { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public decimal? Quantity { get; set; }
        public int? QuantityTypeID { get; set; }
        public string? QuantityTypeText { get; set; }
        public int? NumberOfRefillsAllowed { get; set; }
        public int? NumberOfRefillsFilled { get; set; }
        public int? OriginTypeID { get; set; }
        public string? OriginTypeText { get; set; }
        public int? OriginTypeNcpdpCode { get; set; }
        public string? Directions { get; set; }
        public string? DirectionsTranslated { get; set; }
        public string? DirectionsSpanish { get; set; }
        public string? DirectionsTranslatedOther { get; set; }
        public string? TranslationLanguageTypeID { get; set; }
        public string? TranslationLanguage { get; set; }
        public string? TranslationLanguageCode { get; set; }
        public Guid? ScriptImageID { get; set; }
        public Guid? RxStatusTypeID { get; set; }
        public string? RxStatusTypeText { get; set; }
        public DateTime? RxStatusChangedOn { get; set; }
        public int IsActiveStatus { get; set; }
        public string? CriticalComment { get; set; }
        public string? InformationalComment { get; set; }
        public string? HiddenComment { get; set; }
        public string? SaleComment { get; set; }

        // The next three are spelled this way in the PioneerRx response.
        [JsonProperty("recommendedDaysSuuply")]
        public int? RecommendedDaysSupply { get; set; }

        public string? EscriptID { get; set; }
        public string? OriginAlternateID { get; set; }

        [JsonProperty("reneweFromRxID")]
        public Guid? RenewedFromRxID { get; set; }

        public string? TriplicateNumber { get; set; }
        public decimal? RxTotalQuantityRemaining { get; set; }
        public Guid? RxFillableStatusTypeID { get; set; }
        public string? RxFillableStatusTypeText { get; set; }
        public int IsFillableStatus { get; set; }
        public Guid? RxTransactionIDLatest { get; set; }
        public Guid? RxTransactionIDLatestComplete { get; set; }
        public DateTime? CounseledOn { get; set; }
        public string? CounselingStatusTypeID { get; set; }
        public string? RxCounselingStatusTypeText { get; set; }
        public Guid? CounseledByPharmacistID { get; set; }
        public string? CounselingByName { get; set; }
        public DateTime? DaysSupplyEndsOn { get; set; }
        public DateTime? DaysSupplyEndsOnFromInitialFill { get; set; }
        public DateTime? DaysSupplyEndsOnFromCompletedDate { get; set; }
        public DateTime? DaysSupplyEndsOnFromInitialCompletedDate { get; set; }
        public string? DrugUse { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int CycleFill { get; set; }
        public int ForPain { get; set; }
        public int IsPrn { get; set; }
        public string? CdtCode { get; set; }
        public string? PmpTreatmentTypeID { get; set; }
        public string? PrimaryRxIcd10Code { get; set; }

        [JsonProperty("secodaryRxIcd10Code")]
        public string? SecondaryRxIcd10Code { get; set; }

        public string? TertiaryRxIcd10Code { get; set; }
        public string? DiagnosisICD9Code { get; set; }
        public DateTime? CreatedOn { get; set; }
        public DateTime? ChangedOn { get; set; }
        public Guid? ChangedByID { get; set; }
        public string? ChangedByName { get; set; }
    }
}
