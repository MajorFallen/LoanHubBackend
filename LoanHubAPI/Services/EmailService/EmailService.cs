using Azure;
using Azure.Communication.Email;
using System.Net.Mail;

public class EmailService : IEmailService
{
    private readonly EmailClient _client;
    private readonly string _defaultSender;
    private readonly string _bankEmail = "3kbankemployee@gmail.com";
    private readonly IBlobStorageService _blobStorageService;

    public EmailService(string connectionString, string defaultSender, IBlobStorageService blobStorageService)
    {
        _client = new EmailClient(connectionString);
        _defaultSender = defaultSender;
        _blobStorageService = blobStorageService;
    }

    public async Task SendLoanRequestEmailsAsync(string userEmail)
    {
        var subjectUser = "Potwierdzenie z³o¿enia wniosku po¿yczkowego";
        var textUser = "Dziêkujemy za z³o¿enie wniosku. Skontaktujemy siê wkrótce.";

        await SendEmailAsync(_defaultSender, userEmail, subjectUser, textUser);
        await SendEmailAsync(_defaultSender, _bankEmail, subjectUser, textUser);
    }
    public async Task SendContractEmailAsync(string userEmail)
    {
        var contractLink = _blobStorageService.GenerateSasLink("LoanContract.pdf", TimeSpan.FromHours(24));
        var subject = "Twoja umowa po¿yczkowa jest gotowa";
        var text = $"Twój wniosek zosta³ zaakceptowany. Pobierz umowê i przeœlij podpisany dokument: {contractLink}";

        await SendEmailAsync(_defaultSender, userEmail, subject, text);
    }


    public async Task SendEmailAsync(
    string from,
    string to,
    string subject,
    string plainTextContent,
    string? htmlContent = null
)
    {
        var content = new EmailContent(subject)
        {
            PlainText = plainTextContent,
            Html = htmlContent
        };

        var recipients = new EmailRecipients(new List<EmailAddress>
    {
        new EmailAddress(to)
    });

        var message = new EmailMessage(from, recipients, content);

        await _client.SendAsync(WaitUntil.Completed, message);
    }

}
