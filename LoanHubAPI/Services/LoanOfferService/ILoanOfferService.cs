using LoanHubAPI.Models.Entities;
using LoanHubAPI.Models.Requests;

namespace LoanHubAPI.Services.LoanOfferService;

public interface ILoanOfferService
{
    IEnumerable<LoanOffer> GetAll();
    LoanOffer? GetById(int id);
    LoanOffer Create(LoanOfferRequest request);
    LoanOffer? Update(int id, LoanOfferRequest request);
    bool Delete(int id);
    IEnumerable<LoanOffer> GetPassingOffers(decimal amount, int instalments, int? userData);
}