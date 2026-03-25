namespace PriorityIntegration.Api.Models
{
    public class OrderEntity
    {
        public int Id { get; set; }
        public string ExternalOrderId { get; set; } = string.Empty;
        public string CustomerId { get; set; } = string.Empty;
        public string PayloadJson { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string? PriorityDocumentId { get; set; }
        public string? ErrorMessage { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
