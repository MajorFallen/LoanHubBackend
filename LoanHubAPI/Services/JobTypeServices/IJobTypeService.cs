namespace LoanHubAPI.Services.JobTypeServices;
using LoanHubAPI.Models.Entities;

public interface IJobTypeService
{
    IReadOnlyCollection<JobType> GetAll();
    JobType? GetById(int id);
    
    bool Add(JobType jobType);
    bool Update(JobType jobType);
    bool Delete(int id);
}