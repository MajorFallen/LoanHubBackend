using LoanHubAPI.Models.Entities;

namespace LoanHubAPI.Repositories.OfferRepositories;

public interface IOfferRepository
{
    IReadOnlyCollection<Offer> GetAll();
    Offer? GetById(int id);
    bool Add(Offer offer);
    bool Update(Offer offer);
    bool Delete(int id);
    IReadOnlyCollection<Offer> GetByUserId(int userId);
    int CountOffers();
    IReadOnlyCollection<Offer> GetByDate(DateTime from, DateTime to);
}