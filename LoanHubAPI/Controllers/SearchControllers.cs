using LoanHubAPI.Models.Requests;
using LoanHubAPI.Services.LecturerLoanService;
using Microsoft.AspNetCore.Mvc;

namespace LoanHubAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SearchController : ControllerBase
{
    private readonly ILecturerLoanService _lecturerLoanService;

    public SearchController(ILecturerLoanService lecturerLoanService)
    {
        _lecturerLoanService = lecturerLoanService;
    }

    [HttpPost]
    public async Task<IActionResult> Search([FromBody] SearchLoanRequest request, CancellationToken cancellationToken)
    {
        var offer = await _lecturerLoanService.GetQuoteAsync(request, cancellationToken);

        // docelowo tu będzie lista z 3 providerów ale jak na razie dziala jeden kinda
        return offer == null
            ? StatusCode(StatusCodes.Status502BadGateway, "Nie udało się uzyskać oferty od API prowadzącego.")
            : Ok(new[] { offer });
    }
}