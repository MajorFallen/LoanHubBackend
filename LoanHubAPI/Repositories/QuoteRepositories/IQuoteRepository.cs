using LoanHubAPI.Models.Entities;

namespace LoanHubAPI.Repositories.QuoteRepositories;

public interface IQuoteRepository
{
    IReadOnlyCollection<Quote> GetAll();
    Quote? GetById(int id);
    bool Add(Quote quote);
    bool Update(Quote quote);
    bool Delete(int id);
}