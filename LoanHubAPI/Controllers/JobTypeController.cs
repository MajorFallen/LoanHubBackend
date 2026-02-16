using LoanHubAPI.Models.Entities;
using LoanHubAPI.Models.Requests;
using LoanHubAPI.Services.JobTypeServices;
using Microsoft.AspNetCore.Mvc;

namespace LoanHubAPI.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class JobTypeController : ControllerBase
{
    private readonly IJobTypeService _jobTypeService;

    public JobTypeController(IJobTypeService jobTypeService)
    {
        _jobTypeService = jobTypeService;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        var jobTypes = _jobTypeService.GetAll();
        return Ok(jobTypes);
    }

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var jobType = _jobTypeService.GetById(id);
        return jobType == null ? NotFound() : Ok(jobType);
    }

    [HttpPost]
    public IActionResult Create([FromBody] JobTypeRequest request)
    {
        var entity = new JobType
        {
            Name = request.Name,
            Description = request.Description
        };

        var success = _jobTypeService.Add(entity);
        if (!success)
            return BadRequest("Could not create JobType");

        return Ok(new { id = entity.Id });
    }

    // znow nwm czy te dwa sa potrzebne
    [HttpPut("{id:int}")]
    public IActionResult Update(int id, [FromBody] JobTypeRequest request)
    {
        var existing = _jobTypeService.GetById(id);
        if (existing == null)
            return NotFound();

        existing.Name = request.Name;
        existing.Description = request.Description;

        var success = _jobTypeService.Update(existing);
        return success ? Ok(existing) : BadRequest("Update failed");
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var success = _jobTypeService.Delete(id);
        return success ? Ok() : NotFound();
    }
}