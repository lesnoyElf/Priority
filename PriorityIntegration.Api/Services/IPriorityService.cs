using PriorityIntegration.Api.Models;

namespace PriorityIntegration.Api.Services
{
    public interface IPriorityService
    {
        Task<bool> CheckCustomerExists(string customerId);

        Task<string> CreateCustomer(string customerId, string customerName);

        Task<string> CreateOrder(OrderImportRequest request);
    }
}
