namespace LoanHubAPI.Models.Entities;

public interface IJobTypeRepository
{
    IReadOnlyCollection<JobType> GetAll();
    JobType? GetById(int id);
    
    bool Add(JobType jobType);
    bool Update(JobType jobType);
    bool Delete(int id);
}