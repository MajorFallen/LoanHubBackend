using LoanHubAPI.Models.Entities;
using LoanHubAPI.Models.Requests;
using LoanHubAPI.Services.JobTypeServices;
using LoanHubAPI.Services.OfferServices;
using LoanHubAPI.Services.PersonalDataUserServices;
using LoanHubAPI.Services.QuoteServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LoanHubAPI.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class OfferController : ControllerBase
{
    private readonly IOfferService _offerService;
    private readonly IQuoteService _quoteService;
    private readonly IPersonalDataUserService _personalDataService;
    private readonly IJobTypeService _jobTypeService;
    private readonly IEmailService _emailService;

    public OfferController(
        IOfferService offerService,
        IQuoteService quoteService,
        IPersonalDataUserService personalDataService,
        IJobTypeService jobTypeService,
        IEmailService emailService)
    {
        _offerService = offerService;
        _quoteService = quoteService;
        _personalDataService = personalDataService;
        _jobTypeService = jobTypeService;
        _emailService = emailService;
    }

    [HttpPost]
    public IActionResult CreateOffer([FromBody] OfferRequest request)
    {
        var quote = _quoteService.GetById(request.QuoteId);
        if (quote == null)
            return NotFound($"Quote with id {request.QuoteId} not found");

        var jobType = _jobTypeService.GetById(request.JobTypeId);
        if (jobType == null)
            return NotFound($"JobType with id {request.JobTypeId} not found");

        var personalData = new PersonalDataUser
        {
            Name = request.Name,
            Surname = request.Surname,
            Email = request.Email,
            PhoneNumber = request.PhoneNumber,
            DateOfBirth = request.BirthDate,

            MonthlyIncome = request.MonthlyIncome,
            LivingCosts = request.LivingCosts,
            DependentsNumber = request.DependentsNumber,

            Street = request.Street,
            HouseNumber = request.HouseNumber,
            FlatNumber = request.FlatNumber,
            PostCode = request.PostalCode,
            City = request.City,
            Country = request.Country,

            DocumentNumber = request.DocumentNumber,

            JobTypes = new List<JobType> { jobType }
        };

        var personalDataCreated = _personalDataService.Add(personalData);
        if (!personalDataCreated)
            return StatusCode(500, "Failed to create personal data");

        var offer = new Offer
        {
            PersonalDataOffer = personalData,
            PersonalDataUserId = personalData.Id,

            RequestedAmount = quote.RequestedAmount,
            InstalmentNumber = quote.InstalmentNumber,
            InstalmentAmount = quote.InstalmentAmount,
            CreatedAt = DateTime.UtcNow,

            Chosen = false,
            Accepted = false,
            SignedByClient = false,
            Approved = false,
            Rejected = false
        };

        var offerCreated = _offerService.Add(offer);
        if (!offerCreated)
            return StatusCode(500, "Offer creation failed");

        return CreatedAtAction(nameof(GetById), new { id = offer.Id }, offer);
    }



    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var offer = _offerService.GetById(id);
        return offer == null ? NotFound() : Ok(offer);
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        var offers = _offerService.GetAll();
        return Ok(offers);
    }

    [HttpGet("count")]
    public IActionResult CountOffers()
        => Ok(_offerService.CountOffers());

    [HttpPost("simple")]
    public IActionResult CreateSimpleOffer([FromBody] CreateSimpleOfferRequest request)
    {
        var personalData = _personalDataService.GetById(request.PersonalDataUserId);
        if (personalData == null)
            return NotFound($"PersonalDataUser with id {request.PersonalDataUserId} not found");

        var offer = new Offer
        {
            PersonalDataUserId = request.PersonalDataUserId,
            PersonalDataOffer = personalData,

            ClientId = request.ClientId,
            LoanOfferId = request.LoanOfferId,

            RequestedAmount = request.RequestedAmount,
            InstalmentNumber = request.InstalmentNumber,
            InstalmentAmount = request.InstalmentAmount,

            CreatedAt = DateTime.UtcNow,
            Chosen = false,
            Accepted = false,
            SignedByClient = false,
            Approved = false,
            Rejected = false
        };

        var created = _offerService.Add(offer);
        if (!created)
            return StatusCode(500, "Offer creation failed");

        _emailService.SendLoanRequestEmailsAsync(personalData.Email);

        return CreatedAtAction(nameof(GetById), new { id = offer.Id }, offer);
    }

    [HttpGet("by-user/{userId}")]
    public IActionResult GetOffersByUserId(int userId)
    {
        var offers = _offerService.GetAll()
            .Where(o => o.ClientId == userId)
            .ToList();

        return Ok(offers);
    }

    [HttpGet("by-date/{fromDate:datetime}/{toDate:datetime}")]
    [Authorize(Roles = "Admin")]
    public IActionResult GetOffersByDate(DateTime fromDate, DateTime toDate)
        => Ok(_offerService.GetByDate(fromDate, toDate));

    [HttpGet("accept/{id:int}")]
    [Authorize(Roles = "Admin")]
    public IActionResult Accept(int id)
    {
        _offerService.Accept(id);
        var offer = _offerService.GetById(id);
        if (offer != null)
        {
            var email = offer.PersonalDataOffer.Email;
            _emailService.SendContractEmail(email);
        }
        return Ok();
    }

    [HttpGet("approve/{id:int}")]
    [Authorize(Roles = "Admin")]
    public IActionResult Approve(int id)
    {
        _offerService.Approve(id);
        return Ok();
    }

    [HttpGet("reject/{id:int}")]
    [Authorize(Roles = "Admin")]
    public IActionResult Reject(int id)
    {
        _offerService.Reject(id);
        return Ok();
    }

    [HttpPost("upload-signed-contract")]
    public IActionResult UploadSignedContract(IFormFile file, Guid loanRequestId)
    {
        return Ok();
    }

    [HttpGet("choose/{id:int}")]
    public IActionResult ChooseOffer(int id)
    {
        var offer = _offerService.GetById(id);
        if (offer is null)
            return NotFound();

        offer.Chosen = true;
        _offerService.Update(offer);
        return Ok();
    }
    
    [HttpPost("signOffer/{id:int}")]
    public IActionResult SignOffer(int id)
    {
        var offer = _offerService.GetById(id);
        if (offer is null)
            return NotFound();

        offer.SignedByClient = true;
        _offerService.Update(offer);
        return Ok();
    }

    



}

