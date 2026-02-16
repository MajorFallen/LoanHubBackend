using LoanHubAPI.Models.Requests;
using LoanHubAPI.Services.QuoteServices;
using Microsoft.AspNetCore.Mvc;

namespace LoanHubAPI.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class QuoteController : ControllerBase
{
    private readonly IQuoteService _quoteService;

    public QuoteController(IQuoteService quoteService)
    {
        _quoteService = quoteService;
    }

    [HttpPost]
    public IActionResult CreateQuote([FromBody] QuoteRequest request)
    {
        var quote = _quoteService.Create(request);
        if (quote == null)
            return UnprocessableEntity("Invalid input! Make sure that 0 < amount < 500_000 " +
                                       "and 0 < instalments < 60");

        return Ok(new
        {
            quoteId = quote.Id,
            instalmentAmount = quote.InstalmentAmount,
        });
    }
        
    [HttpGet("{id:int}")]
    public IActionResult GetQuote(int id)
    {
        var quote = _quoteService.GetById(id);
        return quote == null ? NotFound() : Ok(quote);
    }
}