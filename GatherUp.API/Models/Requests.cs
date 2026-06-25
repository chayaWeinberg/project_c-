namespace GatherUp.API.Models
{
    public record LoginRequest(string Email, string Password);

    public record AddParticipantRequest(string Name, string Email, int ContactPreferences);

    public record UpdateAttendanceRequest(bool? IsAttending);

    public record MarkPaidRequest(int EventId, decimal Amount);

    public record AddVendorRequest(string Name, decimal AmountOwed);

    public record AddReceiptRequest(string ReceiptNumber, decimal Amount, DateTime Date);

    public record AddPollRequest(string Name, string Description, List<QuestionDto> Questions);

    public record QuestionDto(string QuestionText, List<string> Options);

    public record SubmitAnswerRequest(int QuestionId, int ParticipantId, int SelectedOptionIndex);

    public record PersonRequest(string Name, string Email, string Password, string Role);

    public class AddEventRequest
    {
        public string Name { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string Location { get; set; } = string.Empty;
        public int ManagerId { get; set; }
        public int HostId { get; set; }
        public string? Description { get; set; }
        public decimal PricePerParticipant { get; set; }
        public string? PaymentMethods { get; set; }
    }

    public class UpdateEventRequest
    {
        public string Name { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string Location { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal PricePerParticipant { get; set; }
        public string? PaymentMethods { get; set; }
    }
}
