namespace LoanHubAPI.Models.External
{
    public class OfferRequestDto
    {
        public int quoteId { get; set; }
        public PersonalDataDto personalData { get; set; } = new();
        public GovernmentDocumentDto governmentDocument { get; set; } = new();
        public JobDetailsDto jobDetails { get; set; } = new();
    }

    public class PersonalDataDto
    {
        public string firstName { get; set; } = string.Empty;
        public string lastName { get; set; } = string.Empty;
        public DateOnly birthDate { get; set; }
    }

    public class GovernmentDocumentDto
    {
        public int typeId { get; set; }
        public string number { get; set; } = string.Empty;
    }

    public class JobDetailsDto
    {
        public int typeId { get; set; }
        public DateTime jobStartDate { get; set; }
        public DateTime jobEndDate { get; set; }
        public MoneyDto income { get; set; } = new();
    }

    public class OfferResponseDto
    {
        public int id { get; set; }
        public decimal percentage { get; set; }
        public MoneyDto monthlyInstallment { get; set; } = new();
        public MoneyDto requestedAmount { get; set; } = new();
        public int requestedPeriodInMonth { get; set; }
        public int statusId { get; set; }
        public string statusDescription { get; set; } = string.Empty;
        public int inquireId { get; set; }
        public DateTime createDate { get; set; }
        public DateTime updateDate { get; set; }
        public string approvedBy { get; set; } = string.Empty;
        public string documentLink { get; set; } = string.Empty;
        public DateTime documentLinkValidDate { get; set; }
    }
}