namespace LoanHubAPI.Models.Entities;

public class LoanOffer
{
   public int Id { get; set; }
   public string BankName { get; set; }
   public decimal InterestRate { get; set; }
   public decimal Commission { get; set; }
   public decimal MaxAmount { get; set; }
   public int MaxMonths { get; set; }
   public int MinMonths { get; set; }
}