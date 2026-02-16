using LoanHubAPI.Models.Entities;
using LoanHubAPI.Models.Requests;
using LoanHubAPI.Services.JobTypeServices;
using LoanHubAPI.Services.PersonalDataUserServices;
using Microsoft.AspNetCore.Mvc;

namespace LoanHubAPI.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class PersonalDataUserController : ControllerBase
{
    private readonly IPersonalDataUserService _personalDataUserService;
    private readonly IJobTypeService _jobTypeService;

    public PersonalDataUserController(
        IPersonalDataUserService personalDataUserService,
        IJobTypeService jobTypeService)
    {
        _personalDataUserService = personalDataUserService;
        _jobTypeService = jobTypeService;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        var users = _personalDataUserService.GetAll();
        return Ok(users);
    }

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var user = _personalDataUserService.GetById(id);
        return user == null ? NotFound() : Ok(user);
    }

    [HttpPost]
    public IActionResult Create([FromBody] PersonalDataUserRequest request)
    {
        var entity = new PersonalDataUser
        {
            MonthlyIncome = request.MonthlyIncome,
            LivingCosts = request.LivingCosts,
            DependentsNumber = request.DependentsNumber,
            Name = request.Name,
            Surname = request.Surname,
            Email = request.Email,
            PhoneNumber = request.PhoneNumber,
            DateOfBirth = request.DateOfBirth,
            Street = request.Street,
            HouseNumber = request.HouseNumber,
            FlatNumber = request.FlatNumber,
            PostCode = request.PostCode,
            City = request.City,
            Country = request.Country,
            //DocumentTypeId = request.DocumentTypeId,
            DocumentNumber = request.DocumentNumber
        };

        var success = _personalDataUserService.Add(entity);
        if (!success)
            return BadRequest("Could not create PersonalDataUser");

        return Ok(new { id = entity.Id });
    }

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, [FromBody] PersonalDataUserRequest request)
    {
        var existing = _personalDataUserService.GetById(id);
        if (existing == null)
            return NotFound();

        existing.MonthlyIncome = request.MonthlyIncome;
        existing.LivingCosts = request.LivingCosts;
        existing.DependentsNumber = request.DependentsNumber;
        existing.Name = request.Name;
        existing.Surname = request.Surname;
        existing.Email = request.Email;
        existing.PhoneNumber = request.PhoneNumber;
        existing.DateOfBirth = request.DateOfBirth;
        existing.Street = request.Street;
        existing.HouseNumber = request.HouseNumber;
        existing.FlatNumber = request.FlatNumber;
        existing.PostCode = request.PostCode;
        existing.City = request.City;
        existing.Country = request.Country;
        //existing.DocumentTypeId = request.DocumentTypeId;
        existing.DocumentNumber = request.DocumentNumber;

        var success = _personalDataUserService.Update(existing);
        return success ? Ok(existing) : BadRequest("Update failed");
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var success = _personalDataUserService.Delete(id);
        return success ? Ok() : NotFound();
    }

    [HttpPost("{personalDataUserId:int}/jobtype/{jobTypeId:int}")]
    public IActionResult AddJobType(int personalDataUserId, int jobTypeId)
    {
        var success = _personalDataUserService.AddJobType(personalDataUserId, jobTypeId);
        return success ? Ok() : BadRequest("Could not add JobType");
    }

    [HttpDelete("{personalDataUserId:int}/jobtype/{jobTypeId:int}")]
    public IActionResult RemoveJobType(int personalDataUserId, int jobTypeId)
    {
        var success = _personalDataUserService.RemoveJobType(personalDataUserId, jobTypeId);
        return success ? Ok() : BadRequest("Could not remove JobType");
    }

}
