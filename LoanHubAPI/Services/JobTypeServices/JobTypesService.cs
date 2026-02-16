using LoanHubAPI.Models.Entities;

namespace LoanHubAPI.Services.JobTypeServices;

public class JobTypeService : IJobTypeService
{
    private readonly IJobTypeRepository _repository;

    public JobTypeService(IJobTypeRepository repository)
    {
        _repository = repository;
    }

    public IReadOnlyCollection<JobType> GetAll()
        => _repository.GetAll();

    public JobType? GetById(int id)
        => _repository.GetById(id);

    public bool Add(JobType jobType)
        => _repository.Add(jobType);

    public bool Update(JobType jobType)
        => _repository.Update(jobType);

    public bool Delete(int id)
        => _repository.Delete(id);
}