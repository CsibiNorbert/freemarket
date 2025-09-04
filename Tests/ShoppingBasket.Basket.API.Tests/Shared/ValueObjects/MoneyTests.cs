using FluentAssertions;
using ShoppingBasket.Shared.Domain.ValueObjects;
using Xunit;

namespace ShoppingBasket.Basket.API.Tests.Shared.ValueObjects
{
    public class MoneyTests
    {
        [Fact]
        public void Constructor_WithValidAmount_ShouldCreateMoney()
        {
            // Act
            var money = new Money(100.50m);

            // Assert
            money.Amount.Should().Be(100.50m);
            money.Currency.Should().Be("GBP");
        }

        [Fact]
        public void Constructor_WithValidAmountAndCurrency_ShouldCreateMoney()
        {
            // Act
            var money = new Money(100.50m, "USD");

            // Assert
            money.Amount.Should().Be(100.50m);
            money.Currency.Should().Be("USD");
        }

        [Fact]
        public void Constructor_WithNegativeAmount_ShouldThrowArgumentException()
        {
            // Act & Assert
            var action = () => new Money(-10m);
            action.Should().Throw<ArgumentException>()
                .WithMessage("Amount cannot be negative*");
        }

        [Fact]
        public void Constructor_WithNullCurrency_ShouldThrowArgumentException()
        {
            // Act & Assert
            var action = () => new Money(100m, null!);
            action.Should().Throw<ArgumentException>()
                .WithMessage("Currency cannot be null or empty*");
        }

        [Fact]
        public void Constructor_WithEmptyCurrency_ShouldThrowArgumentException()
        {
            // Act & Assert
            var action = () => new Money(100m, "");
            action.Should().Throw<ArgumentException>()
                .WithMessage("Currency cannot be null or empty*");
        }

        [Fact]
        public void Zero_ShouldReturnZeroAmount()
        {
            // Act
            var zero = Money.Zero();

            // Assert
            zero.Amount.Should().Be(0m);
            zero.Currency.Should().Be("GBP");
        }

        [Fact]
        public void Add_WithSameCurrency_ShouldAddAmounts()
        {
            // Arrange
            var money1 = new Money(100m);
            var money2 = new Money(50m);

            // Act
            var result = money1.Add(money2);

            // Assert
            result.Amount.Should().Be(150m);
            result.Currency.Should().Be("GBP");
        }

        [Fact]
        public void Add_WithDifferentCurrencies_ShouldThrowInvalidOperationException()
        {
            // Arrange
            var money1 = new Money(100m, "GBP");
            var money2 = new Money(50m, "USD");

            // Act & Assert
            var action = () => money1.Add(money2);
            action.Should().Throw<InvalidOperationException>()
                .WithMessage("Cannot add different currencies");
        }

        [Fact]
        public void Subtract_WithSameCurrency_ShouldSubtractAmounts()
        {
            // Arrange
            var money1 = new Money(100m);
            var money2 = new Money(30m);

            // Act
            var result = money1.Subtract(money2);

            // Assert
            result.Amount.Should().Be(70m);
            result.Currency.Should().Be("GBP");
        }

        [Fact]
        public void Subtract_WithDifferentCurrencies_ShouldThrowInvalidOperationException()
        {
            // Arrange
            var money1 = new Money(100m, "GBP");
            var money2 = new Money(30m, "USD");

            // Act & Assert
            var action = () => money1.Subtract(money2);
            action.Should().Throw<InvalidOperationException>()
                .WithMessage("Cannot subtract different currencies");
        }

        [Fact]
        public void Multiply_ShouldMultiplyAmount()
        {
            // Arrange
            var money = new Money(100m);

            // Act
            var result = money.Multiply(1.5m);

            // Assert
            result.Amount.Should().Be(150m);
            result.Currency.Should().Be("GBP");
        }

        [Fact]
        public void ToString_ShouldReturnFormattedString()
        {
            // Arrange
            var money = new Money(123.45m, "GBP");

            // Act
            var result = money.ToString();

            // Assert
            result.Should().Be("123.45 GBP");
        }

        [Fact]
        public void Equals_WithSameAmountAndCurrency_ShouldReturnTrue()
        {
            // Arrange
            var money1 = new Money(100m, "GBP");
            var money2 = new Money(100m, "GBP");

            // Act & Assert
            money1.Should().Be(money2);
        }

        [Fact]
        public void Equals_WithDifferentAmount_ShouldReturnFalse()
        {
            // Arrange
            var money1 = new Money(100m, "GBP");
            var money2 = new Money(200m, "GBP");

            // Act & Assert
            money1.Should().NotBe(money2);
        }

        [Fact]
        public void Equals_WithDifferentCurrency_ShouldReturnFalse()
        {
            // Arrange
            var money1 = new Money(100m, "GBP");
            var money2 = new Money(100m, "USD");

            // Act & Assert
            money1.Should().NotBe(money2);
        }
    }
}
