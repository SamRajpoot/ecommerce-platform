using Ecommerce.Api.Domain.Entities;

namespace Ecommerce.Api.Application.Interfaces
{
    public interface IOrderService
    {
        Task<Order> PlaceOrderAsync(int userId, IEnumerable<CartItem> cartItems, string currency = "usd");
        Task<IEnumerable<Order>> GetOrdersByUserAsync(int userId);
        Task<Order?> GetOrderByIdAsync(int orderId, int userId);
        Task<IEnumerable<OrderStatusHistory>> GetOrderHistoryAsync(int orderId, int userId);
        Task<Order?> UpdateOrderStatusAsync(int orderId, string status, string? note = null, int? changedByUserId = null, string? changedByName = null);
    }
}
