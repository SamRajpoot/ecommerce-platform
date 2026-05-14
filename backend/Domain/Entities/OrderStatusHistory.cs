namespace Ecommerce.Api.Domain.Entities
{
    public class OrderStatusHistory : BaseEntity
    {
        public int OrderId { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? Note { get; set; }
        public int? ChangedByUserId { get; set; }
        public string ChangedByName { get; set; } = string.Empty;
        public DateTime ChangedAt { get; set; } = DateTime.UtcNow;

        public Order Order { get; set; } = null!;
    }
}
