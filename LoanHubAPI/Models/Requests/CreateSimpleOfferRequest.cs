namespace LoanHubAPI.Models.Requests;

public class CreateSimpleOfferRequest
{
    public int QuoteId { get; set; }
    public int PersonalDataUserId { get; set; }
    public int? ClientId { get; set; }
    
    public int LoanOfferId { get; set; }

    public decimal RequestedAmount { get; set; }
    public int InstalmentNumber { get; set; }
    public decimal InstalmentAmount { get; set; }

    public string BankName { get; set; }
    public decimal InterestRate { get; set; }
    public decimal Commission { get; set; }
}
