using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;

namespace LoanHubAPI.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class LecturerApiController : ControllerBase
{
    private string _lecturerApiName = "team2a";
    private string _lecturerApiSecret = "167F6D7C-806D-4E20-B57E-E94EBFE45519";
    private readonly HttpClient _httpClient = new();

    private class TokenResponse
    {
        [JsonPropertyName("access_token")]
        public string AccessToken { get; set; }
    }
    
    private async Task<string?> GetToken()
    {
        string tokenUrl = "https://indentitymanager.snet.com.pl/connect/token";
        
        // Odpowiednik URLSearchParams
        var parameters = new Dictionary<string, string>
        {
            { "grant_type", "client_credentials" },
            { "client_id", _lecturerApiName },       // this.name
            { "client_secret", _lecturerApiSecret } // this.secret
        };

        try
        {
            // FormUrlEncodedContent automatycznie ustawia nagłówek
            // 'Content-Type': 'application/x-www-form-urlencoded'
            using var content = new FormUrlEncodedContent(parameters);

            var response = await _httpClient.PostAsync(tokenUrl, content);

            // Ręczne sprawdzenie statusu, ponieważ HttpClient nie rzuca błędem
            // dla kodów 4xx/5xx domyślnie, w przeciwieństwie do Axios (chyba że użyjesz EnsureSuccessStatusCode)
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                Console.Error.WriteLine($"Błąd pobierania tokena: {response.StatusCode}, Detale: {errorContent}");
                return null;
            }

            var jsonString = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<TokenResponse>(jsonString);

            return result?.AccessToken;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Błąd pobierania tokena: {ex.Message}");
            return null;
        }
    }

    public record GownoArgument(string instalments, string amount);
    
    [HttpPost("postQuote")]
    public async Task<IActionResult> PostQuoteAsync([FromBody] GownoArgument argument)
    {
        var token = await GetToken();
        if (token is null)
            return StatusCode(501);

        // Konstrukcja ciała żądania (odpowiednik obiektu JS)
        var payload = new
        {
            requestedAmount = new
            {
                amount = decimal.Parse(argument.amount),
                currencyCode = "PLN"
            },
            instalmentNumber = int.Parse(argument.instalments)
        };

        // Przygotowanie żądania
        using var request = new HttpRequestMessage(HttpMethod.Post, "https://mini.loanbank.api.snet.com.pl/api/v1/Quote"); // ścieżka względem BaseAddress
        
        // Ustawienie tokena Bearer
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        
        // Serializacja do JSON i ustawienie Content-Type
        request.Content = JsonContent.Create(payload);

        // Wysłanie
        using var response = await _httpClient.SendAsync(request);
        
        // Walidacja błędów (odpowiednik catch w axios)
        response.EnsureSuccessStatusCode();

        // Zwracamy treść (w prawdziwej aplikacji warto tu użyć ReadFromJsonAsync<T>)
        return Ok(await response.Content.ReadAsStringAsync());
    }
    
    public class QuoteRequest
    {
        [JsonPropertyName("quoteId")]
        public int QuoteId { get; set; }

        [JsonPropertyName("personalData")]
        public PersonalData PersonalData { get; set; }

        [JsonPropertyName("governmentDocument")]
        public GovernmentDocument GovernmentDocument { get; set; }

        [JsonPropertyName("jobDetails")]
        public JobDetails JobDetails { get; set; }
    }

    public class PersonalData
    {
        [JsonPropertyName("firstName")]
        public string FirstName { get; set; }

        [JsonPropertyName("lastName")]
        public string LastName { get; set; }

        [JsonPropertyName("birthDate")]
        public DateTime BirthDate { get; set; }
    }

    public class GovernmentDocument
    {
        [JsonPropertyName("typeId")]
        public int TypeId { get; set; }

        [JsonPropertyName("number")]
        public string Number { get; set; }
    }

    public class JobDetails
    {
        [JsonPropertyName("typeId")]
        public int TypeId { get; set; }

        [JsonPropertyName("jobStartDate")]
        public DateTime JobStartDate { get; set; }

        [JsonPropertyName("jobEndDate")]
        public DateTime JobEndDate { get; set; }

        [JsonPropertyName("income")]
        public Income Income { get; set; }
    }

    public class Income
    {
        [JsonPropertyName("amount")]
        public decimal Amount { get; set; }

        [JsonPropertyName("currencyCode")]
        public string CurrencyCode { get; set; }
    }
    
    // 2. Metoda PostOffer
    // Przyjmuje generyczny typ T (dowolny obiekt) lub konkretną klasę DTO
    [HttpPost("postOffer")]
    public async Task<IActionResult> PostOfferAsync([FromBody] QuoteRequest json)
    {
        var token = await GetToken();
        if (token is null)
            return StatusCode(500);

        using var request = new HttpRequestMessage(HttpMethod.Post, "https://mini.loanbank.api.snet.com.pl/api/v1/Offer");
        
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        request.Content = JsonContent.Create(json);

        using var response = await _httpClient.SendAsync(request);
        
        response.EnsureSuccessStatusCode();

        return Ok(await response.Content.ReadAsStringAsync());
    }
}