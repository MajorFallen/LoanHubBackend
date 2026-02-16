using System.Collections.Immutable;
using LoanHubAPI.Data;
using LoanHubAPI.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace LoanHubAPI.Repositories.UserRepositories;

public class DatabaseUserRepository : IUserRepository
{
    private readonly LoanHubDbContext _db;
    
    public DatabaseUserRepository(LoanHubDbContext db)
    {
        _db = db;
    }

    public IReadOnlyCollection<User> GetAll()
        => _db.Users.ToImmutableList();

    public User? GetById(int id)
        => _db.Users.FirstOrDefault(u => id == u.Id);
    
    public User? GetByLogin(string login)
        => _db.Users.Include(u => u.PersonalData)
            .FirstOrDefault(u => u.Login == login);

    public User? GetByEmail(string email)
        => _db.Users.Include(u => u.PersonalData)
            .FirstOrDefault(u => u.PersonalData.Email == email);

    public bool Add(User user)
    {
        if (_db.Users.Any(u => user.Id == u.Id))
            return false;
        
        try
        {
            _db.Users.Add(user);
            _db.SaveChanges();
        }
        catch
        {
            return false;
        }
        
        return true;
    }

    public bool Update(User user)
    {
        var dbUser = _db.Users.FirstOrDefault(u => u.Id == user.Id);

        if (dbUser == null)
            return false;

        dbUser.Login = user.Login;
        dbUser.PasswordHash = user.PasswordHash;
        dbUser.PersonalData = user.PersonalData;

        try
        {
            _db.SaveChanges();
        }
        catch
        {
            return false;
        }

        return true;
    }

    public bool Delete(int id)
    {
        var dbUser = _db.Users.FirstOrDefault(u => u.Id == id);

        if (dbUser == null)
            return false;

        try
        {
            _db.Users.Remove(dbUser);
            _db.SaveChanges();
        }
        catch
        {
            return false;
        }

        return true;
    }
}