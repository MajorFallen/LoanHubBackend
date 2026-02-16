using LoanHubAPI.Models.External;
using LoanHubAPI.Models.Requests;
using LoanHubAPI.Models.Responses;
using LoanHubAPI.Services.LecturerLoanService.LecturerApi;

namespace LoanHubAPI.Services.LecturerLoanService;

public class LecturerLoanService : ILecturerLoanService
{
    private readonly LecturerQuoteClient _quoteClient;

    public LecturerLoanService(LecturerQuoteClient quoteClient)
    {
        _quoteClient = quoteClient;
    }

    public async Task<LoanOfferSummaryResponse?> GetQuoteAsync(SearchLoanRequest request, CancellationToken cancellationToken = default)
    {
        var quoteRequest = new QuoteRequestDto
        {
            requestedAmount = new MoneyDto
            {
                amount = request.Amount,
                currencyCode = "PLN"
            },
            instalmentNumber = request.DurationInMonths
        };

        var quoteResponse = await _quoteClient.CreateQuoteAsync(quoteRequest, cancellationToken);
        if (quoteResponse == null)
            return null;

        return new LoanOfferSummaryResponse
        {
            ProviderName = "LecturerBank",
            QuoteId = quoteResponse.quoteId,
            MonthlyInstallment = quoteResponse.instalmentAmount.amount,
            Currency = quoteResponse.instalmentAmount.currencyCode,
            RequestedAmount = quoteRequest.requestedAmount.amount,
            InstalmentNumber = quoteRequest.instalmentNumber
        };
    }
}