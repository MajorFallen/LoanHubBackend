using System.Security.Claims;
using LoanHubAPI.Models.Entities;
using LoanHubAPI.Models.Requests;
using LoanHubAPI.Services.PersonalDataUserServices;
using LoanHubAPI.Services.UserServices;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LoanHubAPI.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class LoginController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly IPersonalDataUserService _personalDataUserService;

    public LoginController(IUserService userService, IPersonalDataUserService personalDataUserService)
    {
        _userService = userService;
        _personalDataUserService = personalDataUserService;
    }

    [HttpGet("whoAmI")]
    public IActionResult WhoAmI()
    {
        if (!(HttpContext.User.Identity?.IsAuthenticated ?? false))
            return Unauthorized("You are not logged in");

        var email = HttpContext.User.FindFirst(ClaimTypes.Email)?.Value;
        User? user;
        if (email == null || (user = _userService.GetByEmail(email)) == null)
            return StatusCode(500, "Internal server error");

        return Ok(user);
    }

    [HttpGet("checkAdmin")]
    public IActionResult CheckAdmin()
    {
        if (!(HttpContext.User.Identity?.IsAuthenticated ?? false))
            return Unauthorized();

        return HttpContext.User.FindFirst(ClaimTypes.Role)?.Value == "Admin" ? Ok() : Unauthorized();
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest loginRequest)
    {
        if (loginRequest.Login == null || loginRequest.Password == null)
            return BadRequest("Invalid username or password!");
        
        if (HttpContext.User.Identity?.IsAuthenticated ?? false)
            return BadRequest("You are already logged in.");
        
        var user = _userService.TryLogin(loginRequest.Login, loginRequest.Password);
        if (user == null)
            return BadRequest("Invalid username or password!");

        List<Claim> claims =
        [
            new Claim(ClaimTypes.Email, user.PersonalData.Email),
            new Claim(ClaimTypes.Name, user.Login),
        ];
        var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, claimsPrincipal,
            new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(30),
            });
        
        return Ok(user);
    }

    [HttpGet("loginOpenIdGoogle")]
    public IActionResult LoginOpenIdGoogle()
        => (HttpContext.User.Identity?.IsAuthenticated ?? false) ? BadRequest("You are already logged in.")
            : Challenge(new AuthenticationProperties { RedirectUri = "https://loanhubfrontend.z1.web.core.windows.net" }, "OpenIdConnect");

    [HttpGet("logout")]
    public async Task<IActionResult> Logout()
    {
        if (!(HttpContext.User.Identity?.IsAuthenticated ?? false))
            return BadRequest("You are not logged in.");
        
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return Ok();
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        if (HttpContext.User.Identity?.IsAuthenticated ?? false)
            return BadRequest("You are already logged in.");
        
        if (request?.Email == "")
            return BadRequest("Email is required!");
        
        if (_personalDataUserService.GetByEmail(request.Email) != null)
            return BadRequest("Email is already registered!");

        if (request?.Login.Length < 5)
            return BadRequest("Invalid login -- should have at least 6 characters.");
        
        if (_userService.GetByLogin(request.Login) != null)
            return BadRequest("Login is already registered!");

        if (request?.Password.Length < 5)
            return BadRequest("Password should be at least 6 characters long!");

        var user = _userService.RegisterUser(request);
        if (user == null)
            return StatusCode(500, "Internal server error");

        List<Claim> claims =
        [
            new Claim(ClaimTypes.Email, user.PersonalData.Email),
            new Claim(ClaimTypes.Name, user.Login),
        ];
        var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, claimsPrincipal,
            new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(30),
            });
        
        return Ok(user);
    }
}