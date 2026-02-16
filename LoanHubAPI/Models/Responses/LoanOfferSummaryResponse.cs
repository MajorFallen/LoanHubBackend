namespace LoanHubAPI.Models.Responses
{
    public class LoanOfferSummaryResponse
    {
        public string ProviderName { get; set; } = string.Empty; // np. "OutTeacherCoolBank"
        public int QuoteId { get; set; }
        public decimal MonthlyInstallment { get; set; }
        public string Currency { get; set; } = "PLN";
        public decimal RequestedAmount { get; set; }
        public int InstalmentNumber { get; set; }
    }
}