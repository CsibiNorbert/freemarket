using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using NSubstitute;
using ShoppingBasket.Product.API.Controllers;
using ShoppingBasket.Shared.Contracts.Product;
using Xunit;

namespace ShoppingBasket.Product.API.Tests.Controllers
{
    public class ProductsControllerTests
    {
        private readonly ProductsController _controller;
        private readonly ILogger<ProductsController> _logger;

        public ProductsControllerTests()
        {
            _logger = Substitute.For<ILogger<ProductsController>>();
            _controller = new ProductsController(_logger);
        }

        [Fact]
        public void GetProducts_ShouldReturnAllActiveProducts()
        {
            // Act
            var result = _controller.GetProducts();

            // Assert
            result.Result.Should().BeOfType<OkObjectResult>();
            var okResult = result.Result as OkObjectResult;
            var products = okResult!.Value as IEnumerable<ProductDto>;
            products.Should().NotBeNull();
            products.Should().HaveCount(3);
            products.Should().OnlyContain(p => p.IsActive);
            
            // Verify logging
            _logger.Received(1).Log(
                LogLevel.Information,
                Arg.Any<EventId>(),
                Arg.Is<object>(v => v.ToString()!.Contains("ProductsController : GetProducts - Retrieved")),
                Arg.Any<Exception>(),
                Arg.Any<Func<object, Exception?, string>>());
        }

        [Fact]
        public void GetProducts_ShouldReturnCorrectProductData()
        {
            // Act
            var result = _controller.GetProducts();

            // Assert
            result.Result.Should().BeOfType<OkObjectResult>();
            var okResult = result.Result as OkObjectResult;
            var products = okResult!.Value as IEnumerable<ProductDto>;
            
            var laptop = products!.FirstOrDefault(p => p.Name == "Laptop");
            laptop.Should().NotBeNull();
            laptop!.Price.Should().Be(999.99m);
            laptop.Currency.Should().Be("GBP");
            laptop.IsActive.Should().BeTrue();
        }

        [Fact]
        public void GetProduct_WithValidId_ShouldReturnProduct()
        {
            // Arrange
            var products = GetProductsFromController();
            var productId = products.First().Id;

            // Act
            var result = _controller.GetProduct(productId);

            // Assert
            result.Result.Should().BeOfType<OkObjectResult>();
            var okResult = result.Result as OkObjectResult;
            var product = okResult!.Value as ProductDto;
            product.Should().NotBeNull();
            product!.Id.Should().Be(productId);
        }

        [Fact]
        public void GetProduct_WithInvalidId_ShouldReturnNotFound()
        {
            // Arrange
            var invalidId = Guid.NewGuid();

            // Act
            var result = _controller.GetProduct(invalidId);

            // Assert
            result.Result.Should().BeOfType<NotFoundResult>();
        }

        [Fact]
        public void GetProduct_WithEmptyGuid_ShouldReturnNotFound()
        {
            // Arrange
            var emptyId = Guid.Empty;

            // Act
            var result = _controller.GetProduct(emptyId);

            // Assert
            result.Result.Should().BeOfType<NotFoundResult>();
        }

        private List<ProductDto> GetProductsFromController()
        {
            var result = _controller.GetProducts();
            var okResult = result.Result as OkObjectResult;
            return (okResult!.Value as IEnumerable<ProductDto>)!.ToList();
        }
    }
}
