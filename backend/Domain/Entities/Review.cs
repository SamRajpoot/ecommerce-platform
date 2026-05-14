namespace Ecommerce.Api.Domain.Entities
{
    public class Review : BaseEntity
    {
        public int ProductId { get; set; }
        public int UserId { get; set; }
        public int Rating { get; set; } // 1-5
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public int HelpfulCount { get; set; } = 0;
        
        // Navigation properties
        public Product Product { get; set; } = null!;
        public User User { get; set; } = null!;
    }
}
