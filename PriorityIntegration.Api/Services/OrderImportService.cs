using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using PriorityIntegration.Api.Data;
using PriorityIntegration.Api.Models;

namespace PriorityIntegration.Api.Services
{
    public class OrderImportService : IOrderImportService
    {
        private readonly AppDbContext _db;
        private readonly IPriorityService _priorityService;
        private readonly ILogger<OrderImportService> _logger;

        public OrderImportService(
            AppDbContext db,
            IPriorityService priorityService,
            ILogger<OrderImportService> logger)
        {
            _db = db;
            _priorityService = priorityService;
            _logger = logger;
        }

        public async Task<ImportResultDto> ImportAsync(OrderImportRequest request)
        {
            try
            {
                var result = this.ValidateRequest(request);
                if (result != null)
                    return result;

                //check duplicate
                var existing = await _db.Orders.FirstOrDefaultAsync(x => x.ExternalOrderId == request.ExternalOrderId);
                if (existing != null)
                {
                    await AddLog(existing.Id, "Warning", "Duplicate order detected", "DuplicateCheck");
                    return Fail("Duplicate order");
                }

                //check if uder exists
                var customerExists = await _priorityService.CheckCustomerExists(request.CustomerId);

                if (!customerExists)
                {
                    await AddLog( null,"Info", $"Customer {request.CustomerId} not found. Creating customer.", "CustomerValidation");
                    var createdCustomerId = await _priorityService.CreateCustomer(request.CustomerId, request.CustomerName);
                    request.CustomerId = createdCustomerId;
                    await AddLog(null,"Info", $"Customer created successfully. CustomerId={createdCustomerId}", "CustomerCreation");
                }

                //save order as pending
                var order = new OrderEntity
                {
                    ExternalOrderId = request.ExternalOrderId,
                    CustomerId = request.CustomerId,
                    PayloadJson = JsonSerializer.Serialize(request),
                    Status = "Pending",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                _db.Orders.Add(order);
                await _db.SaveChangesAsync();
                await AddLog(order.Id, "Info", "Order saved locally", "Persistence");

                //save order to Priority
                var priorityDocumentId = await _priorityService.CreateOrder(request);
                order.Status = "Imported";
                order.PriorityDocumentId = priorityDocumentId;
                order.UpdatedAt = DateTime.UtcNow;
                await _db.SaveChangesAsync();
                await AddLog(order.Id, "Info", $"Imported to Priority. DocumentId={priorityDocumentId}", "Import");

                //return result
                return new ImportResultDto
                {
                    Success = true,
                    Message = "Order imported successfully",
                    Status = "Imported",
                    PriorityDocumentId = priorityDocumentId
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Unexpected error while importing order {request.ExternalOrderId}: {ex.Message}", request.ExternalOrderId);
                await AddLog(null, "Error", $"Unexpected error while importing order {request.ExternalOrderId}: {ex.Message}", "Exception");

                return Fail("Unexpected internal error");

            }
        }

        private async Task AddLog(int? orderId, string level, string message, string step)
        {
            _db.IntegrationLogs.Add(new IntegrationLogEntity
            {
                OrderId = orderId,
                Level = level,
                Message = message,
                Step = step,
                CreatedAt = DateTime.UtcNow
            });

            await _db.SaveChangesAsync();
        }

        private ImportResultDto? ValidateRequest(OrderImportRequest request)
        {
            if (request == null)
            {
                return Fail("Request is null");
            }

            if (string.IsNullOrWhiteSpace(request.ExternalOrderId))
            {
                return Fail("ExternalOrderId is required");
            }

            if (request.ExternalOrderId.Length > 50)
            {
                return Fail("ExternalOrderId is too long");
            }

            if (!IsSafeText(request.ExternalOrderId, allowSpaces: false))
            {
                return Fail("ExternalOrderId contains invalid characters");
            }

            if (string.IsNullOrWhiteSpace(request.CustomerId))
            {
                return Fail("CustomerId is required");
            }

            if (request.CustomerId.Length > 50)
            {
                return Fail("CustomerId is too long");
            }

            if (!IsSafeText(request.CustomerId, allowSpaces: false))
            {
                return Fail("CustomerId contains invalid characters");
            }

            if (string.IsNullOrWhiteSpace(request.CustomerName))
            {
                return Fail("CustomerName is required");
            }

            if (request.CustomerName.Length > 100)
            {
                return Fail("CustomerName is too long");
            }

            if (!IsSafeText(request.CustomerName, allowSpaces: true))
            {
                return Fail("CustomerName contains invalid characters");
            }

            if (request.Items == null || !request.Items.Any())
            {
                return Fail("Order must contain at least one item");
            }

            if (request.Items.Count > 100)
            {
                return Fail("Too many items in order");
            }

            foreach (var item in request.Items)
            {
                if (string.IsNullOrWhiteSpace(item.Sku))
                {
                    return Fail("Item SKU is required");
                }

                if (item.Sku.Length > 50)
                {
                    return Fail($"SKU is too long: {item.Sku}");
                }

                if (!IsSafeText(item.Sku, allowSpaces: false))
                {
                    return Fail($"SKU contains invalid characters: {item.Sku}");
                }

                if (string.IsNullOrWhiteSpace(item.Description))
                {
                    return Fail("Item description is required");
                }

                if (item.Description.Length > 200)
                {
                    return Fail($"Item description is too long for SKU: {item.Sku}");
                }

                if (!IsSafeText(item.Description, allowSpaces: true))
                {
                    return Fail($"Item description contains invalid characters for SKU: {item.Sku}");
                }

                if (item.Quantity <= 0)
                {
                    return Fail($"Quantity must be greater than zero for SKU: {item.Sku}");
                }

            }

            var calculatedTotal = request.Items.Sum(x => x.Quantity * x.Price);

            if (calculatedTotal != request.TotalAmount)
            {
                return Fail($"Invalid pricing. Expected {calculatedTotal}, got {request.TotalAmount}");
            }

            if (request.TotalAmount <= 0)
            {
                return Fail("TotalAmount must be greater than zero");
            }

            if (request.TotalAmount > 10000000)
            {
                return Fail("TotalAmount is too large");
            }

            return null;
        }

  

        private static ImportResultDto Fail(string message)
        {
            return new ImportResultDto
            {
                Success = false,
                Message = message,
                Status = "Failed"
            };
        }

        private static bool IsSafeText(string value, bool allowSpaces)
        {
            if (string.IsNullOrWhiteSpace(value))
                return false;

            foreach (char c in value)
            {
                bool isLetterOrDigit = char.IsLetterOrDigit(c);
                bool isAllowedSymbol =
                    c == '-' ||
                    c == '_' ||
                    c == '.' ||
                    c == '/' ||
                    c == '&' ||
                    c == '(' ||
                    c == ')' ||
                    c == '+';

                bool isSpace = allowSpaces && c == ' ';

                if (!isLetterOrDigit && !isAllowedSymbol && !isSpace)
                {
                    return false;
                }
            }

            return true;
        }

    }
}
