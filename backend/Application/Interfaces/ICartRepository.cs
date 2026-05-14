using Ecommerce.Api.Domain.Entities;

namespace Ecommerce.Api.Application.Interfaces
{
    public interface ICartRepository : IRepository<CartItem>
    {
        Task<IEnumerable<CartItem>> GetCartByUserIdAsync(int userId);
        Task<CartItem?> GetCartItemAsync(int userId, int productId);
    }
}
