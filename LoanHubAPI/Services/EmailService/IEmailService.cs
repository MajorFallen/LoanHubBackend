public interface IEmailService
{
    Task SendLoanRequestEmailsAsync(string userEmail);
    void SendLoanRequestEmails(string userEmail) { SendLoanRequestEmailsAsync(userEmail).GetAwaiter().GetResult(); }
    Task SendContractEmailAsync(string userEmail);
    void SendContractEmail(string userEmail) { SendContractEmailAsync(userEmail).GetAwaiter().GetResult(); }

    Task SendEmailAsync(
        string from,
        string to,
        string subject,
        string plainTextContent,
        string? htmlContent = null
    );
}
