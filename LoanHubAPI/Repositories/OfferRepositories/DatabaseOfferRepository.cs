using System.Collections.Immutable;
using LoanHubAPI.Data;
using LoanHubAPI.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace LoanHubAPI.Repositories.OfferRepositories;

public class DatabaseOfferRepository : IOfferRepository
{
    private readonly LoanHubDbContext _db;
    
    public DatabaseOfferRepository(LoanHubDbContext db)
    {
        _db = db;
    }

    public IReadOnlyCollection<Offer> GetAll()
        => _db.Offers
            .Include(o => o.Client)
            .Include(o => o.PersonalDataOffer)
                .ThenInclude(pd => pd.JobTypes)
            .ToImmutableList();

    public Offer? GetById(int id)
        => _db.Offers
            .Include(o => o.Client)
            .Include(o => o.PersonalDataOffer)
                .ThenInclude(pd => pd.JobTypes)
            .FirstOrDefault(o => o.Id == id);

    public bool Add(Offer offer)
    {
        try
        {
            _db.Offers.Add(offer);
            _db.SaveChanges();
        }
        catch
        {
            return false;
        }
        
        return true;
    }

    public bool Update(Offer offer)
    {
        var dbOffer = _db.Offers.FirstOrDefault(o => o.Id == offer.Id);

        if (dbOffer == null)
            return false;

        dbOffer.ClientId = offer.ClientId;
        dbOffer.PersonalDataUserId = offer.PersonalDataUserId;
        
        dbOffer.LoanOfferId = offer.LoanOfferId;
        
        dbOffer.RequestedAmount = offer.RequestedAmount;
        dbOffer.InstalmentNumber = offer.InstalmentNumber;
        dbOffer.InstalmentAmount = offer.InstalmentAmount;
        
        dbOffer.Chosen = offer.Chosen;
        dbOffer.Accepted = offer.Accepted;
        dbOffer.SignedByClient = offer.SignedByClient;
        dbOffer.Approved = offer.Approved;
        dbOffer.Rejected = offer.Rejected;

        try
        {
            _db.SaveChanges();
        }
        catch
        {
            return false;
        }
        return true;
    }

    public bool Delete(int id)
    {
        var dbOffer = _db.Offers.FirstOrDefault(o => o.Id == id);

        if (dbOffer == null)
            return false;

        try
        {
            _db.Offers.Remove(dbOffer);
            _db.SaveChanges();
        }
        catch
        {
            return false;
        }

        return true;
    }

    public IReadOnlyCollection<Offer> GetByUserId(int userId)
    {
        return _db.Offers
            .Where(o => o.ClientId == userId)
            .Include(o => o.Client)
            .Include(o => o.PersonalDataOffer)
            .ToImmutableList();
    }

    public int CountOffers()
        => _db.Offers.Count();

    public IReadOnlyCollection<Offer> GetByDate(DateTime from, DateTime to)
        => _db.Offers
            .Where(o => o.CreatedAt >= from && o.CreatedAt <= to)
            .ToImmutableList();
}