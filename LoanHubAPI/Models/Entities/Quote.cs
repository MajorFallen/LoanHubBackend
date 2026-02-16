namespace LoanHubAPI.Models.Entities;

public class Quote
{
    public int Id { get; set; }
    
    public decimal RequestedAmount { get; set; }
    public int InstalmentNumber { get; set; }
    public decimal InstalmentAmount { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}