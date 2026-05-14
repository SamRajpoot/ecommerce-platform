namespace Ecommerce.Api.Domain.Entities
{
    public class ProductImage : BaseEntity
    {
        public int ProductId { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public bool IsMain { get; set; } = false;
        public int DisplayOrder { get; set; } = 0;
        
        // Navigation properties
        public Product Product { get; set; } = null!;
    }
}
