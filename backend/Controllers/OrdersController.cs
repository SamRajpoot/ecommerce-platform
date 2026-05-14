using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Ecommerce.Api.Application.Interfaces;
using Ecommerce.Api.Application.Interfaces;
using System.Security.Claims;
using Ecommerce.Api.Application.DTOs;

namespace Ecommerce.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly ICartRepository _cartRepository;

        public OrdersController(IOrderService orderService, ICartRepository cartRepository)
        {
            _orderService = orderService;
            _cartRepository = cartRepository;
        }

        [Authorize]
        [HttpPost("place")]
        public async Task<IActionResult> PlaceOrder()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var cartItems = await _cartRepository.GetCartByUserIdAsync(userId);
            if (!cartItems.Any())
                return BadRequest(new { message = "Cart is empty" });

            var order = await _orderService.PlaceOrderAsync(userId, cartItems);
            return Ok(order);
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetUserOrders()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var orders = await _orderService.GetOrdersByUserAsync(userId);
            return Ok(orders);
        }

        [Authorize]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrderById(int id)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var order = await _orderService.GetOrderByIdAsync(id, userId);
            if (order == null)
                return NotFound();
            return Ok(order);
        }

        [Authorize]
        [HttpGet("{id}/history")]
        public async Task<IActionResult> GetOrderHistory(int id)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var history = await _orderService.GetOrderHistoryAsync(id, userId);
            var response = history.Select(item => new OrderStatusHistoryResponse
            {
                Id = item.Id,
                OrderId = item.OrderId,
                Status = item.Status,
                Note = item.Note,
                ChangedByUserId = item.ChangedByUserId,
                ChangedByName = item.ChangedByName,
                ChangedAt = item.ChangedAt
            });

            return Ok(response);
        }
    }
}
