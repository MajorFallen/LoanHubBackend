namespace LoanHubAPI.Models.External
{
    public class MoneyDto
    {
        public decimal amount { get; set; }
        public string currencyCode { get; set; } = "PLN";
    }

    public class QuoteRequestDto
    {
        public MoneyDto requestedAmount { get; set; } = new();
        public int instalmentNumber { get; set; }
    }

    public class QuoteResponseDto
    {
        public int quoteId { get; set; }
        public MoneyDto instalmentAmount { get; set; } = new();
        public DateTime createDate { get; set; }
    }

    public class QuoteStatusResponseDto
    {
        public int quoteId { get; set; }
        public DateTime createDate { get; set; }
        public int statusId { get; set; }
        public string statusDescription { get; set; } = string.Empty;
        public int offerId { get; set; }
    }
}