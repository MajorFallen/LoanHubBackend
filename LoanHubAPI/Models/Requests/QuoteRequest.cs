namespace LoanHubAPI.Models.Requests;

public class QuoteRequest
{
    public decimal Amount { get; set; }
    public int Instalments { get; set; }
}