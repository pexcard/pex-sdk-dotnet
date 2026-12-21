using System.Collections.Generic;

namespace PexCard.Api.Client.Core.Models
{
    public class BusinessSettingsModel
    {
        public List<CardType> SupportedCardType { get; set; }
        public bool UseBusinessBalance { get; set; }
        public bool UseRemoteDecision { get; set; }
        public bool BlockCardDefunding { get; set; }
        public bool UseCardholderGroup { get; set; }
        public bool TagsEnabled { get; set; }
        public bool AllocationTagsEnabled { get; set; }
        public FundingSource FundingSource { get; set; }
        public int? CardLimit { get; set; }
        public int? VendorLimit { get; set; }
        public decimal? DefaultDailyLimit { get; set; }
        public bool UseReimbursements { get; set; }
        public bool UseBillPay { get; set; }
        public bool UseTagDependencies { get; set; }
        public bool? FullMetadataRequired { get; set; }
        public decimal? FullMetadataThresholdAmount { get; set; }
        public bool? RequiredNotesEnabled { get; set; }
        public decimal? RequiredNotesThresholdAmount { get; set; }
        public bool? ReceiptReminderEnabled { get; set; }
        public decimal? ReceiptReminderThresholdAmount { get; set; }

        /// <summary>
        /// Whether callback subscriptions are allowed for the business: true when allowed,
        /// false when not allowed, null when the response does not report it.
        /// </summary>
        /// <remarks>
        /// When false, callbacks are not delivered to any subscription of the business.
        /// Treat null as unknown, not as false.
        /// </remarks>
        public bool? AllowCallbacks { get; set; }
    }
}