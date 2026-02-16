using System.Collections.Immutable;
using LoanHubAPI.Data;
using LoanHubAPI.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace LoanHubAPI.Repositories.PersonalDataUserRepositories;

public class DatabasePersonalDataUserRepository : IPersonalDataUserRepository
{
    private readonly LoanHubDbContext _db;

    public DatabasePersonalDataUserRepository(LoanHubDbContext db)
    {
        _db = db;
    }

    public IReadOnlyCollection<PersonalDataUser> GetAll()
        => _db.PersonalDataUsers
            .Include(p => p.JobTypes)
            .ToList();

    public PersonalDataUser? GetById(int id)
        => _db.PersonalDataUsers
            .Include(p => p.JobTypes)
            .FirstOrDefault(p => p.Id == id);

    public PersonalDataUser? GetByEmail(string email)
        => _db.PersonalDataUsers
            .Include(p => p.JobTypes)
            .FirstOrDefault(p => p.Email == email);

    public bool Add(PersonalDataUser personalDataUser)
    {
        try
        {
            foreach (var jt in personalDataUser.JobTypes)
            {
                _db.Entry(jt).State = EntityState.Unchanged;
            }
            _db.PersonalDataUsers.Add(personalDataUser);
            _db.SaveChanges();
            return true;
        }
        catch(Exception ex)
        {
            Console.WriteLine(ex);
            return false;
        }
    }

    public bool Update(PersonalDataUser personalDataUser)
    {
        var dbEntity = _db.PersonalDataUsers.FirstOrDefault(p => p.Id == personalDataUser.Id);
        if (dbEntity == null)
            return false;

        dbEntity.MonthlyIncome = personalDataUser.MonthlyIncome;
        dbEntity.LivingCosts = personalDataUser.LivingCosts;
        dbEntity.DependentsNumber = personalDataUser.DependentsNumber;
        dbEntity.Name = personalDataUser.Name;
        dbEntity.Surname = personalDataUser.Surname;
        dbEntity.Email = personalDataUser.Email;
        dbEntity.PhoneNumber = personalDataUser.PhoneNumber;
        dbEntity.DateOfBirth = personalDataUser.DateOfBirth;
        dbEntity.Street = personalDataUser.Street;
        dbEntity.HouseNumber = personalDataUser.HouseNumber;
        dbEntity.FlatNumber = personalDataUser.FlatNumber;
        dbEntity.PostCode = personalDataUser.PostCode;
        dbEntity.City = personalDataUser.City;
        dbEntity.Country = personalDataUser.Country;
        dbEntity.DocumentNumber = personalDataUser.DocumentNumber;
        //dbEntity.JobTypes = personalDataUser.JobTypes; // lol ta linijka usunie mi wszytsko 

        try
        {
            _db.SaveChanges();
            return true;
        }
        catch
        {
            return false;
        }
    }

    public bool Delete(int id)
    {
        var dbEntity = _db.PersonalDataUsers.FirstOrDefault(p => p.Id == id);
        if (dbEntity == null)
            return false;

        try
        {
            _db.PersonalDataUsers.Remove(dbEntity);
            _db.SaveChanges();
            return true;
        }
        catch
        {
            return false;
        }
    }

    public PersonalDataUser? GetByIdWithJobTypes(int id)
    {
        return _db.PersonalDataUsers
            .Include(p => p.JobTypes)
            .FirstOrDefault(p => p.Id == id);
    }

    public JobType? GetJobTypeById(int jobTypeId)
    {
        return _db.JobTypes.FirstOrDefault(j => j.Id == jobTypeId);
    }
    
}
