using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ShoppingBasket.Product.API.Domain.Entities;
using ShoppingBasket.Shared.Contracts.Product;
using ShoppingBasket.Shared.Domain.ValueObjects;

using Entities = ShoppingBasket.Product.API.Domain.Entities;

namespace ShoppingBasket.Product.API.Controllers
{
    /// <summary>
    /// Controller for managing products
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly List<Entities.Product> _products = new();
        private readonly ILogger<ProductsController> _logger;
        
        public ProductsController(ILogger<ProductsController> logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            
            // Seed some sample products
            _products.Add(new Entities.Product("Laptop", "High-performance laptop", new Money(999.99m)));
            _products.Add(new Entities.Product("Mouse", "Wireless mouse", new Money(29.99m)));
            _products.Add(new Entities.Product("Keyboard", "Mechanical keyboard", new Money(79.99m)));
            
            _logger.LogInformation("ProductsController : Constructor - Product catalog initialized with {ProductCount} products", _products.Count);
        }
        
        /// <summary>
        /// Gets all products
        /// </summary>
        [HttpGet]
        public ActionResult<IEnumerable<ProductDto>> GetProducts()
        {
            try
            {
                var products = _products.Where(p => p.IsActive).Select(MapToDto).ToList();
                _logger.LogInformation("ProductsController : GetProducts - Retrieved {ProductCount} active products", products.Count);
                return Ok(products);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ProductsController : GetProducts - Failed to retrieve products");
                throw;
            }
        }
        
        /// <summary>
        /// Gets a product by ID
        /// </summary>
        [HttpGet("{id}")]
        public ActionResult<ProductDto> GetProduct(Guid id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id && p.IsActive);
            if (product == null)
                return NotFound();
            
            return Ok(MapToDto(product));
        }
        
        private ProductDto MapToDto(Entities.Product product)
        {
            return new ProductDto(
                product.Id,
                product.Name,
                product.Description,
                product.Price.Amount,
                product.Price.Currency,
                product.IsActive,
                product.CreatedAt,
                product.UpdatedAt
            );
        }
    }
}
