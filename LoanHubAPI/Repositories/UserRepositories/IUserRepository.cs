using LoanHubAPI.Models.Entities;

namespace LoanHubAPI.Repositories.UserRepositories;

public interface IUserRepository
{
    IReadOnlyCollection<User> GetAll();
    User? GetById(int id);
    User? GetByLogin(string login);
    User? GetByEmail(string email);
    bool Add(User user);
    bool Update(User user);
    bool Delete(int id);
}