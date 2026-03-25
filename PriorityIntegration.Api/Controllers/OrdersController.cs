using Microsoft.AspNetCore.Mvc;
using PriorityIntegration.Api.Data;
using PriorityIntegration.Api.Models;
using PriorityIntegration.Api.Services;
using Microsoft.EntityFrameworkCore;

namespace PriorityIntegration.Api.Controllers
{
    [ApiController]
    [Route("api/orders")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderImportService _service;
        private readonly AppDbContext _db;
        private readonly IConfiguration _configuration;
        public OrdersController(IOrderImportService service,AppDbContext db,IConfiguration configuration)
        {
            _service = service;
            _db = db;
            _configuration = configuration;
        }

        [HttpPost("import")]

        public async Task<IActionResult> Import([FromHeader(Name = "X-Api-Key")] string apiKey,[FromBody] OrderImportRequest request)
        {
            var expectedApiKey = _configuration["Security:ApiKey"];
            if (string.IsNullOrWhiteSpace(apiKey) || apiKey != expectedApiKey)
            {
                return Unauthorized("Invalid API key");
            }

            if (request == null || string.IsNullOrWhiteSpace(request.ExternalOrderId))
            {
                return BadRequest("Invalid payload");
            }

            var result = await _service.ImportAsync(request);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetOrders()
        {
            var orders = await _db.Orders
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();

            return Ok(orders);
        }

        [HttpGet("{id:int}/logs")]
        public async Task<IActionResult> GetLogs(int id)
        {
            var logs = await _db.IntegrationLogs
                .Where(x => x.OrderId == id)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();

            return Ok(logs);
        }
    }
}
