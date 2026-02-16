namespace LoanHubAPI.Models.Entities;

public class User
{
    public int Id { get; set; }
    public string Login { get; set; }
    public string PasswordHash { get; set; }
    
    public int PersonalDataUserId { get; set; }
    public PersonalDataUser PersonalData { get; set; }
    public ICollection<Offer> Offers { get; set; }
}