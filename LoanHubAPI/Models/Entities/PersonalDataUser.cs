using System.ComponentModel.DataAnnotations.Schema;

namespace LoanHubAPI.Models.Entities;

public class PersonalDataUser
{
   public int Id { get; set; }
   public decimal? MonthlyIncome { get; set; }
   public decimal? LivingCosts { get; set; }
   public int? DependentsNumber { get; set; }
   
   public string? Name { get; set; }
   public string? Surname { get; set; }
   public string Email { get; set; }
   public string? PhoneNumber { get; set; }
   public DateTime? DateOfBirth { get; set; }

   public string? Street { get; set; }
   public string? HouseNumber { get; set; }
   public string? FlatNumber { get; set; }
   public string? PostCode { get; set; }
   public string? City { get; set; }
   public string? Country { get; set; }
   
   public ICollection<JobType> JobTypes { get; set; } = new List<JobType>();
   
   public string? DocumentNumber { get; set; }
}