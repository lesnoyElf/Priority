namespace PriorityIntegration.Api.Models
{
    public class ImportResultDto
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string? PriorityDocumentId { get; set; }
    }
}
