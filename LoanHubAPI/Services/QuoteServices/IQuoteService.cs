using LoanHubAPI.Models.Entities;
using LoanHubAPI.Models.Requests;

namespace LoanHubAPI.Services.QuoteServices;

public interface IQuoteService
{
    Quote? Create(QuoteRequest request);
    Quote? GetById(int id);
}