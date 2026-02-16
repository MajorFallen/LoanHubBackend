using LoanHubAPI.Models.Entities;
using LoanHubAPI.Repositories.OfferRepositories;

namespace LoanHubAPI.Services.OfferServices;

public class OfferService : IOfferService
{
    private IOfferRepository _repository;
    
    public OfferService(IOfferRepository repository)
    {
        _repository = repository;
    }

    public IReadOnlyCollection<Offer> GetAll()
        => _repository.GetAll();

    public Offer? GetById(int id)
        => _repository.GetById(id);

    public bool Add(Offer offer)
        => _repository.Add(offer);

    public bool Update(Offer offer)
        => _repository.Update(offer);

    public bool Delete(int id)
        => _repository.Delete(id);
    
    public IReadOnlyCollection<Offer> GetByUserId(int userId)
        => _repository.GetByUserId(userId);

    public int CountOffers()
        => _repository.CountOffers();

    public IReadOnlyCollection<Offer> GetByDate(DateTime from, DateTime to)
        => _repository.GetByDate(from, to);

    public void Accept(int id)
    {
        Offer? offer = GetById(id);
        if (offer == null) 
            return;
        
        offer.Accepted = true;
        Update(offer);
    }

    public void Approve(int id)
    {
        var offer = GetById(id);
        if (offer == null)
            return;

        offer.Approved = true;
        Update(offer);
    }

    public void Reject(int id)
    {
        var offer = GetById(id);
        if (offer == null)
            return;

        offer.Rejected = true;
        Update(offer);
    }
}