using Microsoft.EntityFrameworkCore;
using Ecommerce.Api.Application.Interfaces;
using Ecommerce.Api.Domain.Entities;
using Ecommerce.Api.Infrastructure.Data;

namespace Ecommerce.Api.Infrastructure.Repositories
{
    public class CartRepository : Repository<CartItem>, ICartRepository
    {
        public CartRepository(EcommerceDbContext context) : base(context)
        {
        }

        public async Task<CartItem?> GetCartItemAsync(int userId, int productId)
        {
            return await _dbSet.FirstOrDefaultAsync(c => c.UserId == userId && c.ProductId == productId && !c.IsDeleted);
        }

        public async Task<IEnumerable<CartItem>> GetCartByUserIdAsync(int userId)
        {
            return await _dbSet
                .Where(c => c.UserId == userId && !c.IsDeleted)
                .Include(c => c.Product)
                .ThenInclude(p => p.Images)
                .ToListAsync();
        }
    }
}
