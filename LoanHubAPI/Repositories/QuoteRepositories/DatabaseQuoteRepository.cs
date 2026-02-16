using System.Collections.Immutable;
using LoanHubAPI.Data;
using LoanHubAPI.Models.Entities;

namespace LoanHubAPI.Repositories.QuoteRepositories;

public class DatabaseQuoteRepository : IQuoteRepository
{
    private readonly LoanHubDbContext _db;
    
    public DatabaseQuoteRepository(LoanHubDbContext db)
    {
        _db = db;
    }

    public IReadOnlyCollection<Quote> GetAll()
        => _db.Quotes.ToImmutableList();

    public Quote? GetById(int id)
        => _db.Quotes.FirstOrDefault(q => id == q.Id);

    public bool Add(Quote quote)
    {
        if (_db.Quotes.Any(q => quote.Id == q.Id))
            return false;
        
        try
        {
            _db.Quotes.Add(quote);
            _db.SaveChanges();
        }
        catch
        {
            return false;
        }
        
        return true;
    }

    public bool Update(Quote quote)
    {
        var dbQuote = _db.Quotes.FirstOrDefault(q => q.Id == quote.Id);

        if (dbQuote == null)
            return false;

        dbQuote.RequestedAmount = quote.RequestedAmount;
        dbQuote.InstalmentAmount = quote.InstalmentAmount;
        dbQuote.InstalmentNumber = quote.InstalmentNumber;
        dbQuote.CreatedAt = quote.CreatedAt;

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
        var dbQuote = _db.Quotes.FirstOrDefault(q => q.Id == id);

        if (dbQuote == null)
            return false;

        try
        {
            _db.Quotes.Remove(dbQuote);
            _db.SaveChanges();
        }
        catch
        {
            return false;
        }

        return true;
    }
}