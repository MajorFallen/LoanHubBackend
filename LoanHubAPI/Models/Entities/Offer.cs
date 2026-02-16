namespace LoanHubAPI.Models.Entities;

public class Offer
{
    public int Id { get; set; }

    public int? ClientId { get; set; }
    public User Client { get; set; }

    public int PersonalDataUserId { get; set; }
    public PersonalDataUser PersonalDataOffer { get; set; }

    public decimal RequestedAmount { get; set; }
    public int InstalmentNumber { get; set; }
    public decimal InstalmentAmount { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public bool Chosen { get; set; }
    public bool Accepted { get; set; }
    public bool SignedByClient { get; set; }
    public bool Approved { get; set; }
    public bool Rejected { get; set; }
    
    public int LoanOfferId { get; set; }
}