using FluentAssertions;
using ShoppingBasket.Product.API.Domain.Entities;
using ShoppingBasket.Shared.Domain.ValueObjects;
using Xunit;

namespace ShoppingBasket.Product.API.Tests.Domain.Entities
{
    public class ProductTests
    {
        [Fact]
        public void Constructor_WithValidParameters_ShouldCreateProduct()
        {
            // Arrange
            var name = "Laptop";
            var description = "High-performance laptop";
            var price = new Money(999.99m);

            // Act
            var product = new ShoppingBasket.Product.API.Domain.Entities.Product(name, description, price);

            // Assert
            product.Id.Should().NotBeEmpty();
            product.Name.Should().Be(name);
            product.Description.Should().Be(description);
            product.Price.Should().Be(price);
            product.IsActive.Should().BeTrue();
            product.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
            product.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        }

        [Fact]
        public void Constructor_WithNullName_ShouldThrowArgumentException()
        {
            // Arrange
            var description = "High-performance laptop";
            var price = new Money(999.99m);

            // Act & Assert
            var action = () => new ShoppingBasket.Product.API.Domain.Entities.Product(null!, description, price);
            action.Should().Throw<ArgumentException>();
        }

        [Fact]
        public void Constructor_WithEmptyName_ShouldThrowArgumentException()
        {
            // Arrange
            var description = "High-performance laptop";
            var price = new Money(999.99m);

            // Act & Assert
            var action = () => new ShoppingBasket.Product.API.Domain.Entities.Product("", description, price);
            action.Should().Throw<ArgumentException>();
        }

        [Fact]
        public void Constructor_WithNullDescription_ShouldThrowArgumentException()
        {
            // Arrange
            var name = "Laptop";
            var price = new Money(999.99m);

            // Act & Assert
            var action = () => new ShoppingBasket.Product.API.Domain.Entities.Product(name, null!, price);
            action.Should().Throw<ArgumentException>();
        }

        [Fact]
        public void Constructor_WithNullPrice_ShouldThrowArgumentNullException()
        {
            // Arrange
            var name = "Laptop";
            var description = "High-performance laptop";

            // Act & Assert
            var action = () => new ShoppingBasket.Product.API.Domain.Entities.Product(name, description, null!);
            action.Should().Throw<ArgumentNullException>();
        }

        [Fact]
        public void UpdatePrice_WithValidPrice_ShouldUpdatePrice()
        {
            // Arrange
            var product = new ShoppingBasket.Product.API.Domain.Entities.Product("Laptop", "High-performance laptop", new Money(999.99m));
            var newPrice = new Money(899.99m);

            // Act
            product.UpdatePrice(newPrice);

            // Assert
            product.Price.Should().Be(newPrice);
            product.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        }

        [Fact]
        public void UpdatePrice_WithNullPrice_ShouldThrowArgumentNullException()
        {
            // Arrange
            var product = new ShoppingBasket.Product.API.Domain.Entities.Product("Laptop", "High-performance laptop", new Money(999.99m));

            // Act & Assert
            var action = () => product.UpdatePrice(null!);
            action.Should().Throw<ArgumentNullException>();
        }

        [Fact]
        public void Deactivate_ShouldSetIsActiveToFalse()
        {
            // Arrange
            var product = new ShoppingBasket.Product.API.Domain.Entities.Product("Laptop", "High-performance laptop", new Money(999.99m));

            // Act
            product.Deactivate();

            // Assert
            product.IsActive.Should().BeFalse();
            product.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        }

        [Fact]
        public void Deactivate_WhenAlreadyInactive_ShouldRemainInactive()
        {
            // Arrange
            var product = new ShoppingBasket.Product.API.Domain.Entities.Product("Laptop", "High-performance laptop", new Money(999.99m));
            product.Deactivate();

            // Act
            product.Deactivate();

            // Assert
            product.IsActive.Should().BeFalse();
        }
    }
}