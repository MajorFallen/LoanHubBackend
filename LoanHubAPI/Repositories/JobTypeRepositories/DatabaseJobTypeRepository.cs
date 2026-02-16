using System.Collections.Immutable;
using LoanHubAPI.Data;
using LoanHubAPI.Models.Entities;

namespace LoanHubAPI.Repositories.JobTypeRepositories;

public class DatabaseJobTypeRepository : IJobTypeRepository
{
    private readonly LoanHubDbContext _db;

    public DatabaseJobTypeRepository(LoanHubDbContext db)
    {
        _db = db;
    }

    public IReadOnlyCollection<JobType> GetAll()
        => _db.JobTypes.ToImmutableList();

    public JobType? GetById(int id)
        => _db.JobTypes.FirstOrDefault(j => j.Id == id);

    public bool Add(JobType jobType)
    {
        try
        {
            _db.JobTypes.Add(jobType);
            _db.SaveChanges();
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " +ex.Message);
            //throw; // USUNAC KONIECNIE POZNIEJ
            return false;
        }
    }

    public bool Update(JobType jobType)
    {
        var dbEntity = _db.JobTypes.FirstOrDefault(j => j.Id == jobType.Id);
        if (dbEntity == null)
            return false;

        dbEntity.Name = jobType.Name;
        dbEntity.Description = jobType.Description;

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
        var dbEntity = _db.JobTypes.FirstOrDefault(j => j.Id == id);
        if (dbEntity == null)
            return false;

        try
        {
            _db.JobTypes.Remove(dbEntity);
            _db.SaveChanges();
            return true;
        }
        catch
        {
            return false;
        }
    }
}