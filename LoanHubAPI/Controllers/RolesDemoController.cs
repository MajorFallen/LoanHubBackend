using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LoanHubAPI.Controllers;

// TODO: remove on production

[ApiController]
[Route("api/v1/[controller]")]
public class RolesDemoController : ControllerBase
{
    [HttpGet("forEveryone")]
    [AllowAnonymous]
    public IActionResult ForEveryone()
    {
        return Ok("secret for everyone");
    }

    [HttpGet("forAuthorized")]
    [Authorize]
    public IActionResult ForAuthorized()
    {
        return Ok("secret for authorized");
    }

    [HttpGet("forAdmins")]
    [Authorize(Roles = "Admin")]
    public IActionResult ForAdmins()
    {
        return Ok("secret for admins");
    }
}