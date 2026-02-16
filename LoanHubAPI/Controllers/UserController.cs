using LoanHubAPI.Models.Entities;
using LoanHubAPI.Services.UserServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Win32.SafeHandles;
using BCrypt.Net;

namespace LoanHubAPI.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;

    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet("{id:int}/offers")]
    public IActionResult GetUsersOffers([FromRoute] int id)
    {
        var offers = _userService.GetOffersByUserId(id);
        return offers == null ? (IActionResult)NotFound() : Ok(offers);
    }

    [HttpPost]
    public IActionResult Create([FromBody] UserRequest request)
    {
        var user = new User
        {
            Login = request.Login,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password), 
            PersonalDataUserId = request.PersonalDataUserId 
        };

        var success = _userService.Add(user);
        if (!success)
            return BadRequest("Could not create user!");
        
        return Ok(new {id = user.Id});
    }

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, [FromBody] UserRequest request)
    {
        var existing = _userService.GetById(id);
        if (existing == null)
            return NotFound();
        existing.Login = request.Login;
        existing.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);
        existing.PersonalDataUserId = request.PersonalDataUserId;
        
        var success = _userService.Update(existing);
        return success ? NoContent() : BadRequest("Updated failed!");
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var success = _userService.Delete(id);
        return success ? Ok() : NotFound("Could not delete user!");
    }

    [HttpGet("{id:int}")]
    public IActionResult GetUser(int id)
    {
        var user = _userService.GetById(id);
        return user == null ? NotFound() : Ok(user);
    }
}