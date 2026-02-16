using LoanHubAPI.Models.Entities;

namespace LoanHubAPI.Services.OfferServices;

public interface IOfferService
{
    IReadOnlyCollection<Offer> GetAll();
    Offer? GetById(int id);
    bool Add(Offer offer);
    bool Update(Offer offer);
    bool Delete(int id);
    IReadOnlyCollection<Offer> GetByUserId(int userId);
    int CountOffers();
    IReadOnlyCollection<Offer> GetByDate(DateTime from, DateTime to);
    void Accept(int id);
    void Approve(int id);
    void Reject(int id);
}