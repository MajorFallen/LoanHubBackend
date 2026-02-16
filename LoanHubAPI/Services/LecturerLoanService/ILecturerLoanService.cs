using LoanHubAPI.Models.Requests;
using LoanHubAPI.Models.Responses;

namespace LoanHubAPI.Services.LecturerLoanService;

public interface ILecturerLoanService
{
    Task<LoanOfferSummaryResponse?> GetQuoteAsync(SearchLoanRequest request, CancellationToken cancellationToken = default);
}