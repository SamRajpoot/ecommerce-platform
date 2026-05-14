using Ecommerce.Api.Application.Interfaces;
using Ecommerce.Api.Domain.Entities;
using Ecommerce.Api.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Api.Infrastructure.Services
{
    public class OrderService : IOrderService
    {
        private readonly EcommerceDbContext _context;

        public OrderService(EcommerceDbContext context)
        {
            _context = context;
        }

        public async Task<Order> PlaceOrderAsync(int userId, IEnumerable<CartItem> cartItems, string currency = "usd")
        {
            var order = new Order
            {
                UserId = userId,
                OrderNumber = $"ORD-{DateTime.UtcNow:yyyyMMddHHmmss}-{userId}",
                SubTotal = cartItems.Sum(i => i.UnitPrice * i.Quantity),
                Tax = 0m, // TODO: calculate taxes
                ShippingCost = 0m, // TODO: calculate shipping
                TotalAmount = cartItems.Sum(i => i.UnitPrice * i.Quantity),
                Status = "Pending",
                ShippingAddressLine1 = string.Empty,
                ShippingCity = string.Empty,
                ShippingState = string.Empty,
                ShippingZipCode = string.Empty,
                ShippingCountry = string.Empty,
                BillingAddressLine1 = string.Empty,
                BillingCity = string.Empty,
                BillingState = string.Empty,
                BillingZipCode = string.Empty,
                BillingCountry = string.Empty
            };

            await _context.Orders.AddAsync(order);
            await _context.SaveChangesAsync();

            await _context.OrderStatusHistory.AddAsync(new OrderStatusHistory
            {
                OrderId = order.Id,
                Status = order.Status,
                Note = "Order created",
                ChangedByUserId = userId,
                ChangedByName = "Customer"
            });

            foreach (var item in cartItems)
            {
                var orderItem = new OrderItem
                {
                    OrderId = order.Id,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    LineTotal = item.UnitPrice * item.Quantity
                };
                await _context.OrderItems.AddAsync(orderItem);
            }

            // Remove cart items
            _context.CartItems.RemoveRange(cartItems);

            await _context.SaveChangesAsync();
            return order;
        }

        public async Task<IEnumerable<Order>> GetOrdersByUserAsync(int userId)
        {
            return await _context.Orders
                .Where(o => o.UserId == userId && !o.IsDeleted)
                .Include(o => o.OrderItems)
                .ToListAsync();
        }

        public async Task<Order?> GetOrderByIdAsync(int orderId, int userId)
        {
            return await _context.Orders
                .Where(o => o.Id == orderId && o.UserId == userId && !o.IsDeleted)
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<OrderStatusHistory>> GetOrderHistoryAsync(int orderId, int userId)
        {
            var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == userId && !o.IsDeleted);
            if (order == null)
            {
                return Enumerable.Empty<OrderStatusHistory>();
            }

            return await _context.OrderStatusHistory
                .Where(h => h.OrderId == orderId)
                .OrderByDescending(h => h.ChangedAt)
                .ToListAsync();
        }

        public async Task<Order?> UpdateOrderStatusAsync(int orderId, string status, string? note = null, int? changedByUserId = null, string? changedByName = null)
        {
            var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == orderId && !o.IsDeleted);
            if (order == null)
            {
                return null;
            }

            order.Status = status;
            order.UpdatedAt = DateTime.UtcNow;

            await _context.OrderStatusHistory.AddAsync(new OrderStatusHistory
            {
                OrderId = order.Id,
                Status = status,
                Note = note,
                ChangedByUserId = changedByUserId,
                ChangedByName = changedByName ?? "System",
                ChangedAt = DateTime.UtcNow
            });

            _context.Orders.Update(order);
            await _context.SaveChangesAsync();
            return order;
        }
    }
}
