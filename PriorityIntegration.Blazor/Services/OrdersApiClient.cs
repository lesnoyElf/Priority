using System.Net.Http.Json;

namespace PriorityIntegration.Blazor.Services
{
    public class OrdersApiClient
    {
        private readonly HttpClient _httpClient;

        public OrdersApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<OrderViewModel>> GetOrdersAsync()
        {
            var result = await _httpClient.GetFromJsonAsync<List<OrderViewModel>>("api/orders");
            return result ?? new List<OrderViewModel>();
        }

        public async Task<List<IntegrationLogViewModel>> GetLogsAsync(int orderId)
        {
            var result = await _httpClient.GetFromJsonAsync<List<IntegrationLogViewModel>>($"api/orders/{orderId}/logs");
            return result ?? new List<IntegrationLogViewModel>();
        }
    }

    public class OrderViewModel
    {
        public int Id { get; set; }
        public string ExternalOrderId { get; set; } = string.Empty;
        public string CustomerId { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string? PriorityDocumentId { get; set; }
        public string? ErrorMessage { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class IntegrationLogViewModel
    {
        public int Id { get; set; }
        public int? OrderId { get; set; }
        public string Level { get; set; } = string.Empty;
        public string Step { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
