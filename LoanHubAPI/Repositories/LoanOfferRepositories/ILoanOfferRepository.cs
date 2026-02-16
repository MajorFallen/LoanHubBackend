using LoanHubAPI.Models.Entities;
namespace LoanHubAPI.Repositories.LoanOfferRepositories;

public interface ILoanOfferRepository
{
    IEnumerable<LoanOffer> GetAll();
    LoanOffer GetById(int id);
    LoanOffer Add(LoanOffer loanOffer);
    LoanOffer Update(LoanOffer loanOffer);
    void Delete(int id);
}