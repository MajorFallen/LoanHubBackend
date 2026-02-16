namespace LoanHubAPI.Models.Requests;

public class LoanOfferRequest
{
   public string BankName { get; set; } = string.Empty;
   public decimal InterestRate { get; set; }
   public decimal Commission { get; set; }
   public decimal MaxAmount { get; set; }
   public int MinMonths { get; set; }
   public int MaxMonths { get; set; }
}