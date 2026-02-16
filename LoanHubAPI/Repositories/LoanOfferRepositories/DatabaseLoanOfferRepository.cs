using LoanHubAPI.Data;
using LoanHubAPI.Models.Entities;
using Microsoft.EntityFrameworkCore;
namespace LoanHubAPI.Repositories.LoanOfferRepositories;

public class DatabaseLoanOfferRepository: ILoanOfferRepository
{
    private readonly LoanHubDbContext _db;

    public DatabaseLoanOfferRepository(LoanHubDbContext db)
    {
        _db = db;
    }

    public IEnumerable<LoanOffer> GetAll()
    {
        return _db.LoanOffers.AsNoTracking().ToList();
    }

    public LoanOffer? GetById(int id)
    {
        return _db.LoanOffers.FirstOrDefault(o => o.Id == id);
    }

    public LoanOffer? Add(LoanOffer loanOffer)
    {
        _db.LoanOffers.Add(loanOffer);
        _db.SaveChanges();
        return loanOffer;
    }

    public LoanOffer Update(LoanOffer loanOffer)
    {
        _db.LoanOffers.Update(loanOffer);
        _db.SaveChanges();
        return loanOffer;
    }

    public void Delete(int id)
    {
        var loanOffer = _db.LoanOffers.FirstOrDefault(o => o.Id == id);
        if (loanOffer != null)
        {
            _db.LoanOffers.Remove(loanOffer);
            _db.SaveChanges();
        }
    }
}