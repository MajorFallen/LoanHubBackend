using LoanHubAPI.Models.Entities;
using LoanHubAPI.Models.Requests;

namespace LoanHubAPI.Services.UserServices;

public interface IUserService
{
    User? GetById(int id);
    User? GetByLogin(string login);
    User? GetByEmail(string email);
    ICollection<Offer>? GetOffersByUserId(int id);
    User? TryLogin(string login, string password);
    User AddOrFetchUserAfterOpenIdLogin(string email);
    bool Add(User user); 
    bool Update(User user); 
    bool Delete(int id);
    User? RegisterUser(RegisterRequest request, bool passwordDisabled = false);
}