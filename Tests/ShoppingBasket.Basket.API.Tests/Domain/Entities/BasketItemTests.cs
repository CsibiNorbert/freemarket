using FluentAssertions;
using ShoppingBasket.Basket.API.Domain.Entities;
using ShoppingBasket.Shared.Domain.ValueObjects;
using Xunit;

namespace ShoppingBasket.Basket.API.Tests.Domain.Entities
{
    public class BasketItemTests
    {
        [Fact]
        public void Constructor_WithValidParameters_ShouldCreateBasketItem()
        {
            // Arrange
            var productId = Guid.NewGuid();
            var productName = "Laptop";
            var unitPrice = new Money(999.99m);
            var quantity = 2;

            // Act
            var basketItem = new ShoppingBasket.Basket.API.Domain.Entities.BasketItem(productId, productName, unitPrice, quantity);

            // Assert
            basketItem.Id.Should().NotBeEmpty();
            basketItem.ProductId.Should().Be(productId);
            basketItem.ProductName.Should().Be(productName);
            basketItem.UnitPrice.Should().Be(unitPrice);
            basketItem.Quantity.Should().Be(quantity);
            basketItem.IsDiscounted.Should().BeFalse();
        }

        [Fact]
        public void TotalPrice_ShouldCalculateCorrectTotal()
        {
            // Arrange
            var productId = Guid.NewGuid();
            var productName = "Laptop";
            var unitPrice = new Money(999.99m);
            var quantity = 2;
            var basketItem = new ShoppingBasket.Basket.API.Domain.Entities.BasketItem(productId, productName, unitPrice, quantity);

            // Act
            var totalPrice = basketItem.TotalPrice;

            // Assert
            totalPrice.Amount.Should().Be(1999.98m);
            totalPrice.Currency.Should().Be("GBP");
        }

        [Fact]
        public void UpdateQuantity_WithValidQuantity_ShouldUpdateQuantity()
        {
            // Arrange
            var productId = Guid.NewGuid();
            var productName = "Laptop";
            var unitPrice = new Money(999.99m);
            var basketItem = new BasketItem(productId, productName, unitPrice, 1);

            // Act
            basketItem.UpdateQuantity(5);

            // Assert
            basketItem.Quantity.Should().Be(5);
        }

        [Fact]
        public void UpdateQuantity_WithZeroQuantity_ShouldThrowArgumentException()
        {
            // Arrange
            var productId = Guid.NewGuid();
            var productName = "Laptop";
            var unitPrice = new Money(999.99m);
            var basketItem = new BasketItem(productId, productName, unitPrice, 1);

            // Act & Assert
            var action = () => basketItem.UpdateQuantity(0);
            action.Should().Throw<ArgumentException>()
                .WithMessage("Quantity must be greater than zero*");
        }

        [Fact]
        public void UpdateQuantity_WithNegativeQuantity_ShouldThrowArgumentException()
        {
            // Arrange
            var productId = Guid.NewGuid();
            var productName = "Laptop";
            var unitPrice = new Money(999.99m);
            var basketItem = new BasketItem(productId, productName, unitPrice, 1);

            // Act & Assert
            var action = () => basketItem.UpdateQuantity(-1);
            action.Should().Throw<ArgumentException>()
                .WithMessage("Quantity must be greater than zero*");
        }

        [Fact]
        public void MarkAsDiscounted_ShouldSetIsDiscountedToTrue()
        {
            // Arrange
            var productId = Guid.NewGuid();
            var productName = "Laptop";
            var unitPrice = new Money(999.99m);
            var basketItem = new BasketItem(productId, productName, unitPrice, 1);

            // Act
            basketItem.MarkAsDiscounted();

            // Assert
            basketItem.IsDiscounted.Should().BeTrue();
        }

        [Fact]
        public void MarkAsDiscounted_WhenAlreadyDiscounted_ShouldRemainDiscounted()
        {
            // Arrange
            var productId = Guid.NewGuid();
            var productName = "Laptop";
            var unitPrice = new Money(999.99m);
            var basketItem = new BasketItem(productId, productName, unitPrice, 1);
            basketItem.MarkAsDiscounted();

            // Act
            basketItem.MarkAsDiscounted();

            // Assert
            basketItem.IsDiscounted.Should().BeTrue();
        }
    }
}