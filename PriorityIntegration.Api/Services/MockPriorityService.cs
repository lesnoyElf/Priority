using PriorityIntegration.Api.Models;

namespace PriorityIntegration.Api.Services
{
    public class MockPriorityService : IPriorityService
    {
        public Task<bool> CheckCustomerExists(string customerId)
        {
            return Task.FromResult(customerId != "NEW-CUSTOMER");
        }

        public Task<string> CreateCustomer(string customerId, string customerName)
        {
            return Task.FromResult("CUST-AUTO-1001");
        }

        public Task<string> CreateOrder(OrderImportRequest request)
        {
            return Task.FromResult("ORD-PRI-1001");
        }
    }
}