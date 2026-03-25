namespace PriorityIntegration.Api.Models
{
    public class IntegrationLogEntity
    {
        public int Id { get; set; }
        public int? OrderId { get; set; }
        public string Level { get; set; } = string.Empty;
        public string Step { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public OrderEntity? Order { get; set; }
    }
}
