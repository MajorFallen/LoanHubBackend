namespace LoanHubAPI.Models.Requests;

public class PersonalDataUserRequest
{
    public decimal? MonthlyIncome { get; set; }
    public decimal? LivingCosts { get; set; }
    public int? DependentsNumber { get; set; }

    public string Name { get; set; }
    public string Surname { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; }
    public DateTime? DateOfBirth { get; set; }

    public string Street { get; set; }
    public string HouseNumber { get; set; }
    public string FlatNumber { get; set; }
    public string PostCode { get; set; }
    public string City { get; set; }
    public string Country { get; set; }

    public int DocumentTypeId { get; set; }
    public string DocumentNumber { get; set; }
}