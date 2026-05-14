using Ecommerce.Api.Application.Interfaces;
using Ecommerce.Api.Domain.Entities;
using Ecommerce.Api.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Stripe;

namespace Ecommerce.Api.Infrastructure.Services
{
    public class StripePaymentService : IPaymentService
    {
        private readonly EcommerceDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly IInvoiceService _invoiceService;

        public StripePaymentService(EcommerceDbContext context, IConfiguration configuration, IInvoiceService invoiceService)
        {
            _context = context;
            _configuration = configuration;
            _invoiceService = invoiceService;

            var stripeKey = _configuration["Stripe:SecretKey"];
            if (!string.IsNullOrEmpty(stripeKey))
            {
                StripeConfiguration.ApiKey = stripeKey;
            }
        }

        public async Task<StripePaymentSessionResponse?> CreatePaymentSessionAsync(int orderId, decimal amount, string currency = "usd")
        {
            var order = await _context.Orders.FindAsync(orderId);
            if (order == null) return null;

            var options = new PaymentIntentCreateOptions
            {
                Amount = (long)(amount * 100),
                Currency = currency,
                AutomaticPaymentMethods = new PaymentIntentAutomaticPaymentMethodsOptions
                {
                    Enabled = true
                },
                Metadata = new Dictionary<string, string>
                {
                    { "order_id", orderId.ToString() }
                }
            };

            var service = new PaymentIntentService();
            var intent = await service.CreateAsync(options);

            var payment = new Payment
            {
                OrderId = orderId,
                TransactionId = intent.Id,
                PaymentMethod = "Stripe",
                Status = MapStripeStatus(intent.Status),
                Amount = amount,
                ProcessedAt = DateTime.UtcNow
            };

            await _context.Payments.AddAsync(payment);
            await _context.SaveChangesAsync();

            return new StripePaymentSessionResponse
            {
                PaymentId = payment.Id,
                OrderId = orderId,
                PaymentIntentId = intent.Id,
                ClientSecret = intent.ClientSecret ?? string.Empty,
                PublishableKey = _configuration["Stripe:PublishableKey"] ?? string.Empty,
                Amount = amount,
                Currency = currency,
                Status = payment.Status
            };
        }

        public async Task<bool> UpdatePaymentStatusAsync(string transactionId, string status, string? failureReason = null)
        {
            var payment = await _context.Payments.FirstOrDefaultAsync(p => p.TransactionId == transactionId);
            if (payment == null) return false;

            payment.Status = MapStripeStatus(status);
            payment.FailureReason = failureReason;
            payment.ProcessedAt = DateTime.UtcNow;

            _context.Payments.Update(payment);

            var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == payment.OrderId);
            if (order != null)
            {
                order.Status = payment.Status == "Completed" ? "Confirmed" : payment.Status == "Failed" ? "Cancelled" : order.Status;
                _context.Orders.Update(order);

                await _context.OrderStatusHistory.AddAsync(new OrderStatusHistory
                {
                    OrderId = order.Id,
                    Status = order.Status,
                    Note = failureReason ?? $"Payment {payment.Status.ToLowerInvariant()}",
                    ChangedByName = "Stripe Webhook"
                });

                if (payment.Status == "Completed")
                {
                    await _invoiceService.GenerateInvoiceAsync(order.Id);
                }
            }

            await _context.SaveChangesAsync();
            return true;
        }

        private static string MapStripeStatus(string stripeStatus)
        {
            return stripeStatus.ToLowerInvariant() switch
            {
                "succeeded" => "Completed",
                "processing" => "Pending",
                "requires_payment_method" => "Failed",
                "canceled" => "Cancelled",
                _ => stripeStatus
            };
        }
    }
}
