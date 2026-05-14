using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Ecommerce.Api.Application.DTOs;
using Ecommerce.Api.Application.Interfaces;
using Ecommerce.Api.Domain.Entities;

namespace Ecommerce.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;

        public ProductsController(IProductRepository productRepository, ICategoryRepository categoryRepository)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllProducts([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
        {
            var products = await _productRepository.GetProductsWithPaginationAsync(pageNumber, pageSize);
            return Ok(products);
        }

        [HttpGet("search")]
        public async Task<IActionResult> SearchProducts([FromQuery] string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return BadRequest(new { message = "Search term is required" });

            var products = await _productRepository.SearchProductsAsync(searchTerm);
            return Ok(products);
        }

        [HttpGet("filter")]
        public async Task<IActionResult> FilterProducts(
            [FromQuery] string? category,
            [FromQuery] decimal? minPrice,
            [FromQuery] decimal? maxPrice,
            [FromQuery] string? sortBy)
        {
            var products = await _productRepository.GetProductsWithFilterAsync(category, minPrice, maxPrice, sortBy);
            return Ok(products);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProductById(int id)
        {
            var product = await _productRepository.GetProductWithImagesAsync(id);
            if (product == null)
                return NotFound();

            return Ok(product);
        }

        [HttpGet("category/{categoryId}")]
        public async Task<IActionResult> GetProductsByCategory(int categoryId)
        {
            var products = await _productRepository.GetProductsByCategoryAsync(categoryId);
            return Ok(products);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> CreateProduct([FromBody] CreateProductRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Verify category exists
            var category = await _categoryRepository.GetByIdAsync(request.CategoryId);
            if (category == null)
                return BadRequest(new { message = "Category not found" });

            // Check SKU uniqueness
            var existingProduct = await _productRepository.GetBySkuAsync(request.SKU);
            if (existingProduct != null)
                return BadRequest(new { message = "Product with this SKU already exists" });

            var product = new Product
            {
                Name = request.Name,
                Description = request.Description,
                Price = request.Price,
                DiscountPrice = request.DiscountPrice,
                StockQuantity = request.StockQuantity,
                SKU = request.SKU,
                Brand = request.Brand,
                CategoryId = request.CategoryId
            };

            var result = await _productRepository.AddAsync(product);

            // Add images
            if (request.ImageUrls?.Count > 0)
            {
                foreach (var imageUrl in request.ImageUrls)
                {
                    var image = new ProductImage
                    {
                        ProductId = result.Id,
                        ImageUrl = imageUrl,
                        IsMain = request.ImageUrls.IndexOf(imageUrl) == 0
                    };
                    // TODO: Add to repository
                }
            }

            return CreatedAtAction(nameof(GetProductById), new { id = result.Id }, result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] UpdateProductRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
                return NotFound();

            // Verify category exists
            var category = await _categoryRepository.GetByIdAsync(request.CategoryId);
            if (category == null)
                return BadRequest(new { message = "Category not found" });

            product.Name = request.Name;
            product.Description = request.Description;
            product.Price = request.Price;
            product.DiscountPrice = request.DiscountPrice;
            product.StockQuantity = request.StockQuantity;
            product.SKU = request.SKU;
            product.Brand = request.Brand;
            product.CategoryId = request.CategoryId;

            await _productRepository.UpdateAsync(product);
            return Ok(product);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
                return NotFound();

            await _productRepository.DeleteAsync(id);
            return NoContent();
        }
    }
}
