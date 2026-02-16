using LoanHubAPI.Models.Entities;
using LoanHubAPI.Models.Requests;
using LoanHubAPI.Repositories.UserRepositories;

namespace LoanHubAPI.Services.UserServices;

public class UserService : IUserService
{
    private readonly IUserRepository _repository;
    private readonly IPersonalDataUserRepository _personalDataUserRepository;

    public UserService(IUserRepository repository, IPersonalDataUserRepository personalDataUserRepository)
    {
        _repository = repository;
        _personalDataUserRepository = personalDataUserRepository;
    }

    public User? GetById(int id)
        => _repository.GetById(id);

    public User? GetByLogin(string login)
        => _repository.GetByLogin(login);

    public User? GetByEmail(string email)
        => _repository.GetByEmail(email);

    public ICollection<Offer>? GetOffersByUserId(int id)
        => _repository.GetById(id)?.Offers;

    public User? TryLogin(string login, string password)
    {
        var user = _repository.GetByLogin(login);
        if (user == null)
            return null;

        return BCrypt.Net.BCrypt.Verify(password, user.PasswordHash) ? user : null;
    }

    public User AddOrFetchUserAfterOpenIdLogin(string email)
    {
        var user = _repository.GetByEmail(email);
        return user ?? RegisterUser(new RegisterRequest(email, email, null), true);
    }

    public bool Add(User user)
        => _repository.Add(user);

    public bool Update(User user)
        => _repository.Update(user);

    public bool Delete(int id)
        => _repository.Delete(id);

    public User? RegisterUser(RegisterRequest request, bool passwordDisabled = false)
    {
        var personalData = new PersonalDataUser
        {
            Email = request.Email,
        };

        if (!_personalDataUserRepository.Add(personalData))
            return null;

        var passwordHash = passwordDisabled ? "DISABLED" : BCrypt.Net.BCrypt.HashPassword(request.Password);
        var user = new User
        {
            Login = request.Login,
            PasswordHash = passwordHash, 
            PersonalDataUserId = personalData.Id,
        };
        
        return _repository.Add(user) ? user : null;
    }
}