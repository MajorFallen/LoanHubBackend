using LoanHubAPI.Models.Entities;
using LoanHubAPI.Models.Requests;
using LoanHubAPI.Repositories.LoanOfferRepositories;

namespace LoanHubAPI.Services.LoanOfferService;

public class LoanOfferService : ILoanOfferService
{
    private readonly ILoanOfferRepository _repo;
    private readonly IPersonalDataUserRepository _personalDataUserRepo;

    public LoanOfferService(ILoanOfferRepository repo, IPersonalDataUserRepository personalDataUserRepo)
    {
        _repo = repo;
        _personalDataUserRepo = personalDataUserRepo;
    }

    public IEnumerable<LoanOffer> GetAll()
    {
        return _repo.GetAll();
    }

    public LoanOffer? GetById(int id)
    {
        return _repo.GetById(id);
    }

    public LoanOffer Create(LoanOfferRequest request)
    {
        var offer = new LoanOffer
        {
            BankName = request.BankName,
            InterestRate = request.InterestRate,
            Commission = request.Commission,
            MaxAmount = request.MaxAmount,
            MinMonths = request.MinMonths,
            MaxMonths = request.MaxMonths,
        };
        return _repo.Add(offer);
    }

    public LoanOffer? Update(int id, LoanOfferRequest request)
    {
        var existing = _repo.GetById(id);
        if (existing == null) return null;
        
        existing.BankName = request.BankName;
        existing.InterestRate = request.InterestRate;
        existing.Commission = request.Commission;
        existing.MaxAmount = request.MaxAmount;
        existing.MinMonths = request.MinMonths;
        existing.MaxMonths = request.MaxMonths;
        
        return _repo.Update(existing);
    }

    public bool Delete(int id)
    {
        var existing = _repo.GetById(id);
        if (existing == null) return false;
        
        _repo.Delete(id);
        return true;
    }

    
    private bool HasCompleteData(PersonalDataUser data)
    {
        return data.MonthlyIncome > 0 &&
               data.LivingCosts > 0 &&
               data.DependentsNumber >= 0 &&
               !string.IsNullOrWhiteSpace(data.Name) &&
               !string.IsNullOrWhiteSpace(data.Surname) &&
               !string.IsNullOrWhiteSpace(data.Email) &&
               !string.IsNullOrWhiteSpace(data.PhoneNumber) &&
               !string.IsNullOrWhiteSpace(data.Street) &&
               !string.IsNullOrWhiteSpace(data.HouseNumber) &&
               !string.IsNullOrWhiteSpace(data.PostCode) &&
               !string.IsNullOrWhiteSpace(data.City) &&
               !string.IsNullOrWhiteSpace(data.Country);
    }



    public IEnumerable<LoanOffer> GetPassingOffers(decimal amount, int instalments, int? personalDataId)
    {
        PersonalDataUser? userData = null;

        if (personalDataId.HasValue)
            userData = _personalDataUserRepo.GetById(personalDataId.Value);

        var offers = _repo.GetAll()
            .Where(o => o.MaxAmount >= amount)
            .Where(o => instalments >= o.MinMonths && instalments <= o.MaxMonths)
            .ToList();

        if (userData == null || !HasCompleteData(userData))
            return offers;

        return offers
            .Where(o => userData.MonthlyIncome - userData.LivingCosts > 1000)
            .ToList();
    }

}