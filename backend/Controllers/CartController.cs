using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Ecommerce.Api.Application.Interfaces;
using Ecommerce.Api.Domain.Entities;
using System.Security.Claims;

namespace Ecommerce.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CartController : ControllerBase
    {
        private readonly ICartRepository _cartRepository;
        private readonly IProductRepository _productRepository;

        public CartController(ICartRepository cartRepository, IProductRepository productRepository)
        {
            _cartRepository = cartRepository;
            _productRepository = productRepository;
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetCart()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var cart = await _cartRepository.GetCartByUserIdAsync(userId);
            return Ok(cart);
        }

        [Authorize]
        [HttpPost("add")]
        public async Task<IActionResult> AddToCart([FromBody] CartItem request)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var product = await _productRepository.GetByIdAsync(request.ProductId);
            if (product == null)
                return BadRequest(new { message = "Product not found" });

            var existing = await _cartRepository.GetCartItemAsync(userId, request.ProductId);
            if (existing != null)
            {
                existing.Quantity += request.Quantity;
                await _cartRepository.UpdateAsync(existing);
                return Ok(existing);
            }

            var cartItem = new CartItem
            {
                UserId = userId,
                ProductId = request.ProductId,
                Quantity = request.Quantity,
                UnitPrice = product.Price
            };

            var result = await _cartRepository.AddAsync(cartItem);
            return Ok(result);
        }

        [Authorize]
        [HttpPost("update")]
        public async Task<IActionResult> UpdateCartItem([FromBody] CartItem request)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var existing = await _cartRepository.GetCartItemAsync(userId, request.ProductId);
            if (existing == null)
                return NotFound();

            existing.Quantity = request.Quantity;
            await _cartRepository.UpdateAsync(existing);
            return Ok(existing);
        }

        [Authorize]
        [HttpDelete("remove/{productId}")]
        public async Task<IActionResult> RemoveFromCart(int productId)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var existing = await _cartRepository.GetCartItemAsync(userId, productId);
            if (existing == null)
                return NotFound();

            await _cartRepository.DeleteAsync(existing.Id);
            return NoContent();
        }
    }
}
