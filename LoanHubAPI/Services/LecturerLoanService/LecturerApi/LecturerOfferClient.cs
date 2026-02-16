using LoanHubAPI.Models.External;

namespace LoanHubAPI.Services.LecturerLoanService.LecturerApi;

public class LecturerOfferClient
{
    private readonly HttpClient _httpClient;

    public LecturerOfferClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<OfferResponseDto?> CreateOfferAsync(OfferRequestDto request, CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.PostAsJsonAsync("/api/v1/Offer", request, cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            // TODO hanle errors??
            return null;
        }

        return await response.Content.ReadFromJsonAsync<OfferResponseDto>(cancellationToken: cancellationToken);
    }

    public async Task<OfferResponseDto?> GetOfferAsync(int offerId, CancellationToken cancellationToken = default)
    {
        return await _httpClient.GetFromJsonAsync<OfferResponseDto>($"/api/v1/Offer/{offerId}", cancellationToken);
    }
}