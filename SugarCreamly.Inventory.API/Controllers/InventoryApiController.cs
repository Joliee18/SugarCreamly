using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SugarCreamly.Domain.Entities;
using SugarCreamly.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SugarCreamly.Inventory.API.Controllers
{
    [ApiController]
    [Route("api/inventory")]
    [Authorize]
    public class InventoryApiController : ControllerBase
    {
        private readonly IInventoryService _inventoryService;
        private readonly INotificationService _notificationService;

        public InventoryApiController(IInventoryService inventoryService, INotificationService notificationService)
        {
            _inventoryService = inventoryService;
            _notificationService = notificationService;
        }

        // GET: api/inventory
        [HttpGet]
        public async Task<ActionResult<IEnumerable<InventoryItem>>> GetInventory()
        {
            var items = await _inventoryService.GetAllInventoryAsync();
            return Ok(items);
        }

        // GET: api/inventory/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<InventoryItem>> GetInventoryItem(string id)
        {
            var item = await _inventoryService.GetInventoryItemByIdAsync(id);
            if (item == null)
            {
                return NotFound();
            }
            return Ok(item);
        }

        // PUT: api/inventory
        [HttpPut]
        public async Task<IActionResult> UpdateInventoryItem([FromBody] UpdateInventoryItemRequest request)
        {
            if (request == null)
            {
                return BadRequest("Invalid request.");
            }

            try
            {
                await _inventoryService.UpdateInventoryItemAsync(request.Id, request.Quantity, request.MinimumStock);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred during inventory update: {ex.Message}");
            }
        }

        // POST: api/inventory/consume
        [HttpPost("consume")]
        public async Task<ActionResult<ConsumeResponse>> ConsumeIngredients([FromBody] List<IngredientRequirement> requirements)
        {
            if (requirements == null || requirements.Count == 0)
            {
                return BadRequest("Invalid requirements list.");
            }

            try
            {
                var formattedRequirements = requirements.Select(r => (r.IngredientId, r.Quantity)).ToList();
                var result = await _inventoryService.TryReserveIngredientsAsync(formattedRequirements);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ConsumeResponse
                {
                    Success = false,
                    Message = $"Error durante la reserva de inventario: {ex.Message}"
                });
            }
        }

        // POST: api/inventory/notify
        [HttpPost("notify")]
        public async Task<IActionResult> SendEmail([FromBody] SendEmailRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.Destination))
            {
                return BadRequest("Invalid email request.");
            }

            try
            {
                await _notificationService.SendEmailAsync(request.Destination, request.Subject, request.Message);
                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred while sending email: {ex.Message}");
            }
        }

        // POST: api/inventory/notify-sms
        [HttpPost("notify-sms")]
        public async Task<IActionResult> SendSms([FromBody] SendSmsRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.Number))
            {
                return BadRequest("Invalid SMS request.");
            }

            try
            {
                await _notificationService.SendSmsAsync(request.Number, request.Message);
                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred while sending SMS: {ex.Message}");
            }
        }

        // POST: api/inventory/notify-admin
        [HttpPost("notify-admin")]
        public async Task<IActionResult> SendAdminAlert([FromBody] SendAdminAlertRequest request)
        {
            if (request == null)
            {
                return BadRequest("Invalid admin alert request.");
            }

            try
            {
                await _notificationService.SendAdminAlertAsync(request.Subject ?? "Alerta de Administración", request.Message);
                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred while sending admin alert: {ex.Message}");
            }
        }

        // GET: api/inventory/notifications
        [HttpGet("notifications")]
        public async Task<ActionResult<IEnumerable<NotificationLog>>> GetSentNotifications()
        {
            var logs = await _notificationService.GetSentNotificationsAsync();
            return Ok(logs);
        }
    }

    public class IngredientRequirement
    {
        public string IngredientId { get; set; } = string.Empty;
        public double Quantity { get; set; }
    }

    public class UpdateInventoryItemRequest
    {
        public string Id { get; set; } = string.Empty;
        public double Quantity { get; set; }
        public double MinimumStock { get; set; }
    }

    public class SendEmailRequest
    {
        public string Destination { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }

    public class SendSmsRequest
    {
        public string Number { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }

    public class SendAdminAlertRequest
    {
        public string Subject { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }
}
