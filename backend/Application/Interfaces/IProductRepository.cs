using Ecommerce.Api.Domain.Entities;

namespace Ecommerce.Api.Application.Interfaces
{
    public interface IProductRepository : IRepository<Product>
    {
        Task<Product?> GetProductWithImagesAsync(int id);
        Task<IEnumerable<Product>> GetProductsByCategoryAsync(int categoryId);
        Task<IEnumerable<Product>> SearchProductsAsync(string searchTerm);
        Task<IEnumerable<Product>> GetProductsWithPaginationAsync(int pageNumber, int pageSize);
        Task<IEnumerable<Product>> GetProductsWithFilterAsync(string? category, decimal? minPrice, decimal? maxPrice, string? sortBy);
        Task<Product?> GetBySkuAsync(string sku);
    }
}
