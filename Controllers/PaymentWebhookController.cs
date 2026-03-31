using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ASM_FOOD.Data;
using ASM_FOOD.Models.Entities;
using ASM_FOOD.Models.DTOs;
using ASM_FOOD.Services;
using System.Text.Json;

namespace ASM_FOOD.Controllers
{
    /// <summary>
    /// Controller to handle Sepay payment webhook notifications
    /// </summary>
    [ApiController]
    [Route("hooks")]
    public class PaymentWebhookController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly VietQRService _vietQRService;
        private readonly ILogger<PaymentWebhookController> _logger;

        public PaymentWebhookController(
            ApplicationDbContext context,
            VietQRService vietQRService,
            ILogger<PaymentWebhookController> logger)
        {
            _context = context;
            _vietQRService = vietQRService;
            _logger = logger;
        }

        /// <summary>
        /// Webhook endpoint for Sepay payment notifications
        /// POST https://your-domain.com/hooks/sepay-payment
        /// </summary>
        [HttpPost("sepay-payment")]
        public async Task<IActionResult> SepayPaymentWebhook()
        {
            try
            {
                // Read raw body for logging
                Request.EnableBuffering();
                Request.Body.Position = 0;
                using var reader = new StreamReader(Request.Body);
                var rawBody = await reader.ReadToEndAsync();
                
                _logger.LogInformation("Received Sepay webhook raw body: {Body}", rawBody);

                // Parse JSON
                SepayWebhookDto? payload = null;
                if (!string.IsNullOrEmpty(rawBody))
                {
                    try
                    {
                        payload = JsonSerializer.Deserialize<SepayWebhookDto>(rawBody, new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });
                    }
                    catch (JsonException jsonEx)
                    {
                        _logger.LogError(jsonEx, "Failed to parse webhook JSON: {Body}", rawBody);
                        return Ok(new { success = false, message = "Invalid JSON format" });
                    }
                }

                // Check null payload
                if (payload == null)
                {
                    _logger.LogWarning("Webhook received null payload");
                    return Ok(new { success = false, message = "Empty payload" });
                }

                _logger.LogInformation("Parsed Sepay webhook: Id={Id}, Code={Code}, Amount={Amount}, Content={Content}, Description={Description}",
                    payload.Id, payload.Code, payload.TransferAmount, payload.Content, payload.Description);

                // Get content from multiple possible fields
                var paymentContent = payload.Content ?? payload.Description ?? "";

                _logger.LogInformation("Payment content to parse: '{Content}'", paymentContent);

                // Try to parse order ID from payment description
                var orderId = _vietQRService.ParseOrderIdFromDescription(paymentContent);
                Order? order = null;

                if (orderId != null)
                {
                    // Found order ID in content, look it up
                    order = await _context.Orders.FirstOrDefaultAsync(o => o.OrderId == orderId.Value);
                    _logger.LogInformation("Parsed order ID {OrderId} from content, found order: {Found}", 
                        orderId, order != null);
                }

                // Fallback: If order not found by ID, try to find by amount (for VietQR orders awaiting payment)
                if (order == null)
                {
                    _logger.LogInformation("Trying to find order by amount: {Amount}", payload.TransferAmount);
                    
                    // Find pending VietQR orders with matching amount (within 1% tolerance)
                    var minAmount = payload.TransferAmount * 0.99m;
                    var maxAmount = payload.TransferAmount * 1.01m;
                    
                    order = await _context.Orders
                        .Where(o => o.PaymentMethod == "VietQR" 
                                && o.PaymentDate == null 
                                && o.TotalAmount >= minAmount 
                                && o.TotalAmount <= maxAmount)
                        .OrderByDescending(o => o.OrderDate)
                        .FirstOrDefaultAsync();

                    if (order != null)
                    {
                        _logger.LogInformation("Found order by amount match: OrderId={OrderId}, Amount={Amount}", 
                            order.OrderId, order.TotalAmount);
                        orderId = order.OrderId;
                    }
                }

                if (order == null)
                {
                    _logger.LogWarning("Order not found. ContentParsedId={OrderId}, Amount={Amount}", orderId, payload.TransferAmount);
                    return Ok(new { success = false, message = "Order not found" });
                }

                _logger.LogInformation("Found order: OrderId={OrderId}, PaymentMethod={PaymentMethod}, Status={Status}, PaymentDate={PaymentDate}",
                    order.OrderId, order.PaymentMethod, order.Status, order.PaymentDate);

                // Check if payment method is VietQR
                if (order.PaymentMethod != "VietQR")
                {
                    _logger.LogWarning("Order {OrderId} is not VietQR payment (Method: {Method})", orderId, order.PaymentMethod);
                    return Ok(new { success = false, message = "Not a VietQR order" });
                }

                // Check if already paid
                if (order.PaymentDate != null)
                {
                    _logger.LogInformation("Order {OrderId} already paid at {PaymentDate}", orderId, order.PaymentDate);
                    return Ok(new { success = true, message = "Order already confirmed" });
                }

                // Verify amount matches (with some tolerance)
                if (payload.TransferAmount < order.TotalAmount * 0.99m)
                {
                    _logger.LogWarning("Payment amount {Amount} is less than order total {Total} for order {OrderId}",
                        payload.TransferAmount, order.TotalAmount, orderId);
                    return Ok(new { success = false, message = "Insufficient payment amount" });
                }

                // Update order status and payment info
                order.Status = OrderStatus.Shipped; // Auto change to "Đang giao" when payment confirmed
                order.TransactionId = payload.Code ?? payload.ReferenceCode ?? $"SEPAY-{payload.Id}";
                order.PaymentDate = DateTime.Now;
                order.PaymentQRCode = $"Sepay confirmed - Amount: {payload.TransferAmount}";

                await _context.SaveChangesAsync();

                _logger.LogInformation("Order {OrderId} payment confirmed. Status updated to Shipped. TransactionId={TransactionId}", 
                    orderId, order.TransactionId);

                return Ok(new { 
                    success = true, 
                    message = "Payment confirmed",
                    orderId = orderId,
                    status = "Shipped"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing Sepay webhook: {Message}\nStackTrace: {StackTrace}", 
                    ex.Message, ex.StackTrace);
                // Still return OK to Sepay to prevent retry loops, but log the error
                return Ok(new { success = false, message = $"Error: {ex.Message}" });
            }
        }

        /// <summary>
        /// Test endpoint to verify webhook is reachable
        /// </summary>
        [HttpGet("sepay-payment")]
        public IActionResult TestWebhook()
        {
            return Ok(new { 
                status = "active",
                message = "Sepay webhook endpoint is ready",
                timestamp = DateTime.Now
            });
        }
    }
}
