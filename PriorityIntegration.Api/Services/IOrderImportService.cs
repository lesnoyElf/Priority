using PriorityIntegration.Api.Models;

namespace PriorityIntegration.Api.Services
{
    public interface IOrderImportService
    {
        Task<ImportResultDto> ImportAsync(OrderImportRequest request);
    }
}
