using LoanHubAPI.Models.External;

namespace LoanHubAPI.Services.LecturerLoanService.LecturerApi;

public class LecturerQuoteClient
{
    private readonly HttpClient _httpClient;

    public LecturerQuoteClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<QuoteResponseDto?> CreateQuoteAsync(QuoteRequestDto request, CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.PostAsJsonAsync("/api/v1/Quote", request, cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
                
            //TODO lets add some loggin and error handleing 
            return null;
        }

        return await response.Content.ReadFromJsonAsync<QuoteResponseDto>(cancellationToken: cancellationToken);
    }

    public async Task<QuoteStatusResponseDto?> GetQuoteStatusAsync(int quoteId, CancellationToken cancellationToken = default)
    {
        return await _httpClient.GetFromJsonAsync<QuoteStatusResponseDto>($"/api/v1/Quote/{quoteId}", cancellationToken);
    }
}