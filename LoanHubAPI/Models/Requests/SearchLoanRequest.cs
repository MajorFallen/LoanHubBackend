namespace LoanHubAPI.Models.Requests
{
    public class SearchLoanRequest
    {
        public decimal Amount { get; set; }
        public int DurationInMonths { get; set; }

        public decimal? MonthlyIncome { get; set; }
        public decimal? MonthlyCosts { get; set; }
        public int? Dependents { get; set; } 
    }
}