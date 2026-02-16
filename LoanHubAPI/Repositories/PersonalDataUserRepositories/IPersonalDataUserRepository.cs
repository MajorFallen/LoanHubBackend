namespace LoanHubAPI.Models.Entities;

public interface IPersonalDataUserRepository
{
    IReadOnlyCollection<PersonalDataUser> GetAll();
    PersonalDataUser? GetById(int id);
    PersonalDataUser? GetByEmail(string email);
    
    bool Add(PersonalDataUser personalDataUser);
    bool Update(PersonalDataUser personalDataUser);
    bool Delete(int id);
    public PersonalDataUser? GetByIdWithJobTypes(int id);

    public JobType? GetJobTypeById(int jobTypeId);
}