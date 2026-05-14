using Ecommerce.Api.Domain.Entities;

namespace Ecommerce.Api.Application.Interfaces
{
    public interface IPaymentService
    {
        Task<StripePaymentSessionResponse?> CreatePaymentSessionAsync(int orderId, decimal amount, string currency = "usd");
        Task<bool> UpdatePaymentStatusAsync(string transactionId, string status, string? failureReason = null);
    }

    public class StripePaymentSessionResponse
    {
        public int PaymentId { get; set; }
        public int OrderId { get; set; }
        public string PaymentIntentId { get; set; } = string.Empty;
        public string ClientSecret { get; set; } = string.Empty;
        public string PublishableKey { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Currency { get; set; } = "usd";
        public string Status { get; set; } = string.Empty;
    }
}
