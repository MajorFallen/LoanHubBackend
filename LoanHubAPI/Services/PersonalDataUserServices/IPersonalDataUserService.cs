using LoanHubAPI.Models.Entities;

namespace LoanHubAPI.Services.PersonalDataUserServices;

public interface IPersonalDataUserService
{
    IReadOnlyCollection<PersonalDataUser> GetAll();
    PersonalDataUser? GetById(int id);
    PersonalDataUser? GetByEmail(string email);

    bool Add(PersonalDataUser personalDataUser);
    bool Update(PersonalDataUser personalDataUser);
    bool Delete(int id);

    bool AddJobType(int personalDataUserId, int jobTypeId);
    bool RemoveJobType(int personalDataUserId, int jobTypeId);

}
