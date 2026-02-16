using LoanHubAPI.Models.Entities;
using LoanHubAPI.Repositories.PersonalDataUserRepositories;

namespace LoanHubAPI.Services.PersonalDataUserServices;

public class PersonalDataUserService : IPersonalDataUserService
{
    private readonly IPersonalDataUserRepository _repository;

    public PersonalDataUserService(IPersonalDataUserRepository repository)
    {
        _repository = repository;
    }

    public IReadOnlyCollection<PersonalDataUser> GetAll()
        => _repository.GetAll();

    public PersonalDataUser? GetById(int id)
        => _repository.GetById(id);

    public PersonalDataUser? GetByEmail(string email)
        => _repository.GetByEmail(email);

    public bool Add(PersonalDataUser personalDataUser)
        => _repository.Add(personalDataUser);

    public bool Update(PersonalDataUser personalDataUser)
        => _repository.Update(personalDataUser);

    public bool Delete(int id)
        => _repository.Delete(id);

    public bool AddJobType(int personalDataUserId, int jobTypeId)
    {
        var user = _repository.GetByIdWithJobTypes(personalDataUserId);
        if (user == null)
            return false;

        var jobType = _repository.GetJobTypeById(jobTypeId);
        if (jobType == null)
            return false;

        if (user.JobTypes.Any(j => j.Id == jobTypeId))
            return true;

        user.JobTypes.Add(jobType);

        return _repository.Update(user);
    }

    public bool RemoveJobType(int personalDataUserId, int jobTypeId)
    {
        var user = _repository.GetByIdWithJobTypes(personalDataUserId);
        if (user == null)
            return false;

        var jobType = user.JobTypes.FirstOrDefault(j => j.Id == jobTypeId);
        if (jobType == null)
            return false;

        user.JobTypes.Remove(jobType);

        return _repository.Update(user);
    }

}
