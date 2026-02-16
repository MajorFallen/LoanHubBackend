using LoanHubAPI.Models.Entities;
using LoanHubAPI.Models.Requests;
using LoanHubAPI.Services.LoanOfferService;
using Microsoft.AspNetCore.Mvc;

namespace LoanHubAPI.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class LoanOfferController : ControllerBase
{
    private readonly ILoanOfferService _service;

    public LoanOfferController(ILoanOfferService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_service.GetAll());
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var offer = _service.GetById(id);
        if (offer == null) return NotFound();
        return Ok(offer);
    }

    [HttpPost]
    public IActionResult Create([FromBody] LoanOfferRequest request)
    {
        var created = _service.Create(request);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, [FromBody] LoanOfferRequest request)
    {
        var updated = _service.Update(id, request);
        if (updated == null) return NotFound();
        return Ok(updated);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var ok = _service.Delete(id);
        if (!ok) return NotFound();
        return NoContent();
    }

    [HttpGet("passing")]
    public IActionResult GetPassing([FromQuery] decimal amount, [FromQuery] int instalments, [FromQuery] int? personalDataId)
    {
        var offers = _service.GetPassingOffers(amount, instalments, personalDataId);
        return Ok(offers);
    }
}