namespace Ecommerce.Api.Domain.Entities
{
    public class Payment : BaseEntity
    {
        public int OrderId { get; set; }
        public string TransactionId { get; set; } = string.Empty;
        public string PaymentMethod { get; set; } = "Stripe"; // Stripe, Card, PayPal, etc.
        public string Status { get; set; } = "Pending"; // Pending, Completed, Failed, Refunded
        public decimal Amount { get; set; }
        public DateTime? ProcessedAt { get; set; }
        public string? FailureReason { get; set; }
        
        // Navigation properties
        public Order Order { get; set; } = null!;
    }
}
