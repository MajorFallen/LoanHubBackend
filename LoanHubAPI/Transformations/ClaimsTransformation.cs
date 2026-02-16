using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;

namespace LoanHubAPI.Transformations;

public class ClaimsTransformation : IClaimsTransformation
{
    // TODO: move to database (new column)
    private static readonly IReadOnlyCollection<string> AdminsEmails =
    [
        "konel@animefans.it",
        "kamileczus@gmail.com",
        "majorfallen@szkolaorlat.deblin.pl",
        "kddzieza@gmail.com",
    ];
    
    public Task<ClaimsPrincipal> TransformAsync(ClaimsPrincipal principal)
    {
        if (principal.Identity is not ClaimsIdentity identity)
            return Task.FromResult(principal);
        
        var email = identity.FindFirst(ClaimTypes.Email)?.Value;
        
        if (email != null && AdminsEmails.Contains(email))
            identity.AddClaim(new Claim(ClaimTypes.Role, "Admin"));
        else
            identity.AddClaim(new Claim(ClaimTypes.Role, "User"));
        
        return Task.FromResult(principal);
    }
}