using LoanHubAPI.Data;
using LoanHubAPI.Models.Entities;
using LoanHubAPI.Models.Requests;

namespace LoanHubAPI.Services.QuoteServices;

public class QuoteService : IQuoteService
{
    private readonly LoanHubDbContext _db;

    public QuoteService(LoanHubDbContext db)
    {
        _db = db;
    }

    public Quote? Create(QuoteRequest request)
    {
        if (request.Amount <= 0 || request.Amount > 500_000 || request.Instalments <= 0 || request.Instalments > 60)
            return null;
        
        decimal interestRate = 0.07m;
        decimal monthlyRate = interestRate / 12;

        decimal instalment = request.Amount;
                             //* (monthlyRate / (1 - (decimal)Math.Pow(1 + (double)monthlyRate, -request.Instalments)));

        var quote = new Quote
        {
            RequestedAmount = request.Amount,
            InstalmentNumber = request.Instalments,
            InstalmentAmount = Math.Round(instalment, 2)
        };

        _db.Quotes.Add(quote);
        _db.SaveChanges();

        return quote;
    }

    public Quote? GetById(int id)
    {
        return _db.Quotes.FirstOrDefault(q => q.Id == id);
    }
}