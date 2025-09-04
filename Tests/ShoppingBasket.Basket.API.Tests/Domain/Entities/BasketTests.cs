using FluentAssertions;
using ShoppingBasket.Basket.API.Domain.Entities;
using ShoppingBasket.Basket.API.Domain.ValueObjects;
using ShoppingBasket.Shared.Domain.ValueObjects;
using Xunit;

namespace ShoppingBasket.Basket.API.Tests.Domain.Entities
{
    public class BasketTests
    {
        [Fact]
        public void Constructor_ShouldCreateBasketWithValidProperties()
        {
            // Act
            var basket = new ShoppingBasket.Basket.API.Domain.Entities.Basket();

            // Assert
            basket.Id.Should().NotBeEmpty();
            basket.Items.Should().BeEmpty();
            basket.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
            basket.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        }

        [Fact]
        public void AddItem_WithValidItem_ShouldAddItemToBasket()
        {
            // Arrange
            var basket = new ShoppingBasket.Basket.API.Domain.Entities.Basket();
            var productId = Guid.NewGuid();
            var productName = "Laptop";
            var unitPrice = new Money(999.99m);
            var quantity = 1;

            // Act
            basket.AddItem(productId, productName, unitPrice, quantity);

            // Assert
            basket.Items.Should().HaveCount(1);
            var item = basket.Items.First();
            item.ProductId.Should().Be(productId);
            item.ProductName.Should().Be(productName);
            item.UnitPrice.Should().Be(unitPrice);
            item.Quantity.Should().Be(quantity);
            item.IsDiscounted.Should().BeFalse();
        }

        [Fact]
        public void AddItem_WithExistingProduct_ShouldUpdateQuantity()
        {
            // Arrange
            var basket = new ShoppingBasket.Basket.API.Domain.Entities.Basket();
            var productId = Guid.NewGuid();
            var productName = "Laptop";
            var unitPrice = new Money(999.99m);

            // Act
            basket.AddItem(productId, productName, unitPrice, 1);
            basket.AddItem(productId, productName, unitPrice, 2);

            // Assert
            basket.Items.Should().HaveCount(1);
            var item = basket.Items.First();
            item.Quantity.Should().Be(3);
        }

        [Fact]
        public void AddItem_WithInvalidQuantity_ShouldThrowArgumentException()
        {
            // Arrange
            var basket = new ShoppingBasket.Basket.API.Domain.Entities.Basket();
            var productId = Guid.NewGuid();
            var productName = "Laptop";
            var unitPrice = new Money(999.99m);

            // Act & Assert
            var action = () => basket.AddItem(productId, productName, unitPrice, 0);
            action.Should().Throw<ArgumentException>()
                .WithMessage("Quantity must be greater than zero*");
        }

        [Fact]
        public void AddItem_WithNullProductName_ShouldThrowArgumentException()
        {
            // Arrange
            var basket = new ShoppingBasket.Basket.API.Domain.Entities.Basket();
            var productId = Guid.NewGuid();
            var unitPrice = new Money(999.99m);

            // Act & Assert
            var action = () => basket.AddItem(productId, null!, unitPrice, 1);
            action.Should().Throw<ArgumentException>();
        }

        [Fact]
        public void AddItem_WithNullUnitPrice_ShouldThrowArgumentNullException()
        {
            // Arrange
            var basket = new ShoppingBasket.Basket.API.Domain.Entities.Basket();
            var productId = Guid.NewGuid();
            var productName = "Laptop";

            // Act & Assert
            var action = () => basket.AddItem(productId, productName, null!, 1);
            action.Should().Throw<ArgumentNullException>();
        }

        [Fact]
        public void UpdateItemQuantity_WithValidQuantity_ShouldUpdateItem()
        {
            // Arrange
            var basket = new ShoppingBasket.Basket.API.Domain.Entities.Basket();
            var productId = Guid.NewGuid();
            var productName = "Laptop";
            var unitPrice = new Money(999.99m);
            basket.AddItem(productId, productName, unitPrice, 1);

            // Act
            basket.UpdateItemQuantity(productId, 5);

            // Assert
            var item = basket.Items.First();
            item.Quantity.Should().Be(5);
        }

        [Fact]
        public void UpdateItemQuantity_WithNonExistentProduct_ShouldThrowInvalidOperationException()
        {
            // Arrange
            var basket = new ShoppingBasket.Basket.API.Domain.Entities.Basket();
            var nonExistentProductId = Guid.NewGuid();

            // Act & Assert
            var action = () => basket.UpdateItemQuantity(nonExistentProductId, 5);
            action.Should().Throw<InvalidOperationException>()
                .WithMessage("Item not found in basket");
        }

        [Fact]
        public void RemoveItem_WithExistingItem_ShouldRemoveItem()
        {
            // Arrange
            var basket = new ShoppingBasket.Basket.API.Domain.Entities.Basket();
            var productId = Guid.NewGuid();
            var productName = "Laptop";
            var unitPrice = new Money(999.99m);
            basket.AddItem(productId, productName, unitPrice, 1);

            // Act
            basket.RemoveItem(productId);

            // Assert
            basket.Items.Should().BeEmpty();
        }

        [Fact]
        public void RemoveItem_WithNonExistentItem_ShouldThrowInvalidOperationException()
        {
            // Arrange
            var basket = new ShoppingBasket.Basket.API.Domain.Entities.Basket();
            var nonExistentProductId = Guid.NewGuid();

            // Act & Assert
            var action = () => basket.RemoveItem(nonExistentProductId);
            action.Should().Throw<InvalidOperationException>()
                .WithMessage("Item not found in basket");
        }

        [Fact]
        public void AddDiscountedItem_ShouldAddItemAndMarkAsDiscounted()
        {
            // Arrange
            var basket = new ShoppingBasket.Basket.API.Domain.Entities.Basket();
            var productId = Guid.NewGuid();
            var productName = "Laptop";
            var unitPrice = new Money(999.99m);
            var quantity = 1;

            // Act
            basket.AddDiscountedItem(productId, productName, unitPrice, quantity);

            // Assert
            basket.Items.Should().HaveCount(1);
            var item = basket.Items.First();
            item.IsDiscounted.Should().BeTrue();
        }

        [Fact]
        public void SetShippingAddress_WithUkAddress_ShouldSetAddressAndCalculateShipping()
        {
            // Arrange
            var basket = new ShoppingBasket.Basket.API.Domain.Entities.Basket();
            var address = new ShippingAddress("123 Main St", "London", "UK", "SW1A 1AA");

            // Act
            basket.SetShippingAddress(address);

            // Assert
            basket.ShippingAddress.Should().Be(address);
            basket.ShippingCost.Amount.Should().Be(5.00m);
        }

        [Fact]
        public void SetShippingAddress_WithInternationalAddress_ShouldSetAddressAndCalculateShipping()
        {
            // Arrange
            var basket = new ShoppingBasket.Basket.API.Domain.Entities.Basket();
            var address = new ShippingAddress("123 Main St", "New York", "USA", "10001");

            // Act
            basket.SetShippingAddress(address);

            // Assert
            basket.ShippingAddress.Should().Be(address);
            basket.ShippingCost.Amount.Should().Be(15.00m);
        }

        [Fact]
        public void SetShippingAddress_WithNullAddress_ShouldThrowArgumentNullException()
        {
            // Arrange
            var basket = new ShoppingBasket.Basket.API.Domain.Entities.Basket();

            // Act & Assert
            var action = () => basket.SetShippingAddress(null!);
            action.Should().Throw<ArgumentNullException>();
        }

        [Fact]
        public void SubTotal_WithMultipleItems_ShouldCalculateCorrectTotal()
        {
            // Arrange
            var basket = new ShoppingBasket.Basket.API.Domain.Entities.Basket();
            basket.AddItem(Guid.NewGuid(), "Laptop", new Money(999.99m), 1);
            basket.AddItem(Guid.NewGuid(), "Mouse", new Money(29.99m), 2);

            // Act
            var subTotal = basket.SubTotal;

            // Assert
            subTotal.Amount.Should().Be(1059.97m);
        }

        [Fact]
        public void SubTotal_WithNoItems_ShouldReturnZero()
        {
            // Arrange
            var basket = new ShoppingBasket.Basket.API.Domain.Entities.Basket();

            // Act
            var subTotal = basket.SubTotal;

            // Assert
            subTotal.Amount.Should().Be(0m);
        }
    }
}