using Microsoft.EntityFrameworkCore;
using Ecommerce.Api.Domain.Entities;
using Ecommerce.Api.Infrastructure.Data;
using Ecommerce.Api.Application.Interfaces;

namespace Ecommerce.Api.Infrastructure.Repositories
{
    public class ProductRepository : Repository<Product>, IProductRepository
    {
        public ProductRepository(EcommerceDbContext context) : base(context) { }

        public async Task<Product?> GetProductWithImagesAsync(int id)
        {
            return await _dbSet
                .Include(p => p.Images)
                .Include(p => p.Category)
                .Include(p => p.Reviews)
                .FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted);
        }

        public async Task<IEnumerable<Product>> GetProductsByCategoryAsync(int categoryId)
        {
            return await _dbSet
                .Where(p => p.CategoryId == categoryId && !p.IsDeleted)
                .Include(p => p.Images)
                .ToListAsync();
        }

        public async Task<IEnumerable<Product>> SearchProductsAsync(string searchTerm)
        {
            return await _dbSet
                .Where(p => (p.Name.Contains(searchTerm) || p.Description.Contains(searchTerm)) && !p.IsDeleted)
                .Include(p => p.Images)
                .ToListAsync();
        }

        public async Task<IEnumerable<Product>> GetProductsWithPaginationAsync(int pageNumber, int pageSize)
        {
            return await _dbSet
                .Where(p => !p.IsDeleted)
                .Include(p => p.Images)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<IEnumerable<Product>> GetProductsWithFilterAsync(
            string? category, decimal? minPrice, decimal? maxPrice, string? sortBy)
        {
            IQueryable<Product> query = _dbSet.Where(p => !p.IsDeleted).Include(p => p.Images);

            if (!string.IsNullOrEmpty(category))
            {
                var categoryId = int.Parse(category);
                query = query.Where(p => p.CategoryId == categoryId);
            }

            if (minPrice.HasValue)
                query = query.Where(p => p.Price >= minPrice);

            if (maxPrice.HasValue)
                query = query.Where(p => p.Price <= maxPrice);

            query = sortBy switch
            {
                "price_asc" => query.OrderBy(p => p.Price),
                "price_desc" => query.OrderByDescending(p => p.Price),
                "newest" => query.OrderByDescending(p => p.CreatedAt),
                "rating" => query.OrderByDescending(p => p.AverageRating),
                _ => query.OrderByDescending(p => p.CreatedAt)
            };

            return await query.ToListAsync();
        }

        public async Task<Product?> GetBySkuAsync(string sku)
        {
            return await _dbSet
                .FirstOrDefaultAsync(p => p.SKU == sku && !p.IsDeleted);
        }
    }
}
