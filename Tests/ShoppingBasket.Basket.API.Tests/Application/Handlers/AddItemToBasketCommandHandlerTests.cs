using FluentAssertions;
using MediatR;
using NSubstitute;
using ShoppingBasket.Basket.API.Application.Commands;
using ShoppingBasket.Basket.API.Application.Handlers;
using ShoppingBasket.Basket.API.Domain.Repositories;
using ShoppingBasket.Basket.API.Domain.Entities;
using ShoppingBasket.Shared.Domain.ValueObjects;
using Xunit;

namespace ShoppingBasket.Basket.API.Tests.Application.Handlers
{
    public class AddItemToBasketCommandHandlerTests
    {
        private readonly IBasketRepository _mockRepository;
        private readonly AddItemToBasketCommandHandler _handler;

        public AddItemToBasketCommandHandlerTests()
        {
            _mockRepository = Substitute.For<IBasketRepository>();
            _handler = new AddItemToBasketCommandHandler(_mockRepository);
        }

        [Fact]
        public async Task Handle_WithValidBasket_ShouldAddItemAndUpdateBasket()
        {
            // Arrange
            var basketId = Guid.NewGuid();
            var productId = Guid.NewGuid();
            var productName = "Laptop";
            var unitPrice = new Money(999.99m);
            var quantity = 1;
            
            var command = new AddItemToBasketCommand(basketId, productId, productName, unitPrice, quantity);
            var basket = new ShoppingBasket.Basket.API.Domain.Entities.Basket();
            
            _mockRepository.GetByIdAsync(basketId).Returns(basket);
            _mockRepository.UpdateAsync(Arg.Any<ShoppingBasket.Basket.API.Domain.Entities.Basket>()).Returns(basket);

            // Act
            await _handler.Handle(command, CancellationToken.None);

            // Assert
            await _mockRepository.Received(1).GetByIdAsync(basketId);
            await _mockRepository.Received(1).UpdateAsync(Arg.Any<ShoppingBasket.Basket.API.Domain.Entities.Basket>());
            basket.Items.Should().HaveCount(1);
        }

        [Fact]
        public async Task Handle_WithNonExistentBasket_ShouldThrowInvalidOperationException()
        {
            // Arrange
            var basketId = Guid.NewGuid();
            var productId = Guid.NewGuid();
            var productName = "Laptop";
            var unitPrice = new Money(999.99m);
            var quantity = 1;
            
            var command = new AddItemToBasketCommand(basketId, productId, productName, unitPrice, quantity);
            
            _mockRepository.GetByIdAsync(basketId).Returns((ShoppingBasket.Basket.API.Domain.Entities.Basket?)null);

            // Act & Assert
            var action = async () => await _handler.Handle(command, CancellationToken.None);
            await action.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage($"Basket with ID {basketId} not found");
        }

        [Fact]
        public void Constructor_WithNullRepository_ShouldThrowArgumentNullException()
        {
            // Act & Assert
            var action = () => new AddItemToBasketCommandHandler(null!);
            action.Should().Throw<ArgumentNullException>();
        }

        [Fact]
        public async Task Handle_WhenRepositoryThrowsException_ShouldPropagateException()
        {
            // Arrange
            var basketId = Guid.NewGuid();
            var productId = Guid.NewGuid();
            var productName = "Laptop";
            var unitPrice = new Money(999.99m);
            var quantity = 1;
            
            var command = new AddItemToBasketCommand(basketId, productId, productName, unitPrice, quantity);
            
            _mockRepository.GetByIdAsync(basketId)
                .Returns(Task.FromException<ShoppingBasket.Basket.API.Domain.Entities.Basket?>(new Exception("Database error")));

            // Act & Assert
            var action = async () => await _handler.Handle(command, CancellationToken.None);
            await action.Should().ThrowAsync<Exception>()
                .WithMessage("Database error");
        }
    }
}