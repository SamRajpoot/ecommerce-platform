using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Ecommerce.Api.Application.Interfaces;
using Stripe;
using System.Security.Claims;
using System.Text;

namespace Ecommerce.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentsController : ControllerBase
    {
        private readonly IPaymentService _paymentService;
        private readonly IOrderService _orderService;
        private readonly IConfiguration _configuration;

        public PaymentsController(IPaymentService paymentService, IOrderService orderService, IConfiguration configuration)
        {
            _paymentService = paymentService;
            _orderService = orderService;
            _configuration = configuration;
        }

        [Authorize]
        [HttpPost("create/{orderId}")]
        public async Task<IActionResult> CreatePayment(int orderId)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var order = await _orderService.GetOrderByIdAsync(orderId, userId);
            if (order == null)
                return NotFound(new { message = "Order not found" });

            var paymentSession = await _paymentService.CreatePaymentSessionAsync(orderId, order.TotalAmount);
            if (paymentSession == null)
                return BadRequest(new { message = "Payment creation failed" });

            return Ok(paymentSession);
        }

        [HttpPost("webhook")]
        public async Task<IActionResult> StripeWebhook()
        {
            var json = await new StreamReader(Request.Body).ReadToEndAsync();
            var stripeSignature = Request.Headers["Stripe-Signature"];
            var webhookSecret = _configuration["Stripe:WebhookSecret"];

            if (string.IsNullOrWhiteSpace(webhookSecret))
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "Stripe webhook secret is not configured" });
            }

            Event stripeEvent;

            try
            {
                stripeEvent = EventUtility.ConstructEvent(json, stripeSignature, webhookSecret);
            }
            catch (StripeException ex)
            {
                return BadRequest(new { message = $"Webhook signature verification failed: {ex.Message}" });
            }

            switch (stripeEvent.Type)
            {
                case EventTypes.PaymentIntentSucceeded:
                case EventTypes.PaymentIntentPaymentFailed:
                {
                    var paymentIntent = stripeEvent.Data.Object as PaymentIntent;
                    if (paymentIntent == null)
                        return BadRequest(new { message = "Invalid payment intent payload" });

                    await _paymentService.UpdatePaymentStatusAsync(
                        paymentIntent.Id,
                        paymentIntent.Status,
                        paymentIntent.LastPaymentError?.Message);
                    break;
                }
            }

            return Ok();
        }

        [Authorize]
        [HttpGet("config")]
        public IActionResult GetStripeConfig()
        {
            return Ok(new
            {
                publishableKey = _configuration["Stripe:PublishableKey"]
            });
        }
    }
}
