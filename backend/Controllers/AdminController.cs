using Ecommerce.Api.Application.DTOs;
using Ecommerce.Api.Application.Interfaces;
using Ecommerce.Api.Domain.Entities;
using Ecommerce.Api.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Api.Controllers
{
    [ApiController]
    [Route("api/admin")]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly EcommerceDbContext _context;
        private readonly UserManager<User> _userManager;
        private readonly IOrderService _orderService;
        private readonly IInvoiceService _invoiceService;

        public AdminController(
            EcommerceDbContext context,
            UserManager<User> userManager,
            IOrderService orderService,
            IInvoiceService invoiceService)
        {
            _context = context;
            _userManager = userManager;
            _orderService = orderService;
            _invoiceService = invoiceService;
        }

        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboard()
        {
            var totalUsers = await _userManager.Users.CountAsync();
            var totalOrders = await _context.Orders.CountAsync(o => !o.IsDeleted);
            var revenue = await _context.Orders.Where(o => !o.IsDeleted).SumAsync(o => (decimal?)o.TotalAmount) ?? 0m;

            var topSellingProducts = await _context.OrderItems
                .Include(oi => oi.Product)
                .Where(oi => !oi.IsDeleted)
                .GroupBy(oi => new { oi.ProductId, oi.Product.Name })
                .Select(group => new TopSellingProductResponse
                {
                    ProductId = group.Key.ProductId,
                    ProductName = group.Key.Name,
                    QuantitySold = group.Sum(item => item.Quantity),
                    Revenue = group.Sum(item => item.LineTotal)
                })
                .OrderByDescending(item => item.QuantitySold)
                .Take(5)
                .ToListAsync();

            var monthlySales = await _context.Orders
                .Where(o => !o.IsDeleted)
                .GroupBy(o => new { o.CreatedAt.Year, o.CreatedAt.Month })
                .Select(group => new MonthlySalesResponse
                {
                    Month = $"{group.Key.Year}-{group.Key.Month:00}",
                    Revenue = group.Sum(order => order.TotalAmount),
                    Orders = group.Count()
                })
                .OrderBy(item => item.Month)
                .Take(6)
                .ToListAsync();

            return Ok(new AdminDashboardResponse
            {
                TotalUsers = totalUsers,
                TotalOrders = totalOrders,
                Revenue = revenue,
                TopSellingProducts = topSellingProducts,
                MonthlySales = monthlySales
            });
        }

        [HttpGet("orders")]
        public async Task<IActionResult> GetOrders()
        {
            var orders = await _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                .Where(o => !o.IsDeleted)
                .OrderByDescending(o => o.CreatedAt)
                .Select(o => new AdminOrderResponse
                {
                    Id = o.Id,
                    OrderNumber = o.OrderNumber,
                    CustomerName = $"{o.User.FirstName} {o.User.LastName}".Trim(),
                    CustomerEmail = o.User.Email ?? string.Empty,
                    TotalAmount = o.TotalAmount,
                    Status = o.Status,
                    CreatedAt = o.CreatedAt,
                    ItemCount = o.OrderItems.Count
                })
                .ToListAsync();

            return Ok(orders);
        }

        [HttpGet("users")]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _userManager.Users.ToListAsync();
            var responses = new List<AdminUserResponse>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                responses.Add(new AdminUserResponse
                {
                    Id = user.Id,
                    Email = user.Email ?? string.Empty,
                    UserName = user.UserName ?? string.Empty,
                    FullName = $"{user.FirstName} {user.LastName}".Trim(),
                    IsActive = user.IsActive,
                    Roles = roles.ToList(),
                    CreatedAt = user.CreatedAt
                });
            }

            return Ok(responses);
        }

        [HttpPut("orders/{id}/status")]
        public async Task<IActionResult> UpdateOrderStatus(int id, [FromBody] UpdateOrderStatusRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Status))
            {
                return BadRequest(new { message = "Status is required" });
            }

            var adminId = int.Parse(User.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier")!.Value);
            var adminName = User.Identity?.Name ?? "Admin";

            var order = await _orderService.UpdateOrderStatusAsync(id, request.Status, request.Note, adminId, adminName);
            if (order == null)
            {
                return NotFound(new { message = "Order not found" });
            }

            if (request.Status.Equals("Delivered", StringComparison.OrdinalIgnoreCase) ||
                request.Status.Equals("Confirmed", StringComparison.OrdinalIgnoreCase))
            {
                await _invoiceService.GenerateInvoiceAsync(id);
            }

            return Ok(order);
        }
    }
}
