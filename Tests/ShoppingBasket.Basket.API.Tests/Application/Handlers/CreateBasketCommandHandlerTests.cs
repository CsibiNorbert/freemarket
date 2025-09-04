using FluentAssertions;
using MediatR;
using Microsoft.Extensions.Logging;
using NSubstitute;
using ShoppingBasket.Basket.API.Application.Commands;
using ShoppingBasket.Basket.API.Application.Handlers;
using ShoppingBasket.Basket.API.Domain.Repositories;
using ShoppingBasket.Basket.API.Domain.Entities;
using Xunit;

namespace ShoppingBasket.Basket.API.Tests.Application.Handlers
{
    public class CreateBasketCommandHandlerTests
    {
        private readonly IBasketRepository _mockRepository;
        private readonly ILogger<CreateBasketCommandHandler> _mockLogger;
        private readonly CreateBasketCommandHandler _handler;

        public CreateBasketCommandHandlerTests()
        {
            _mockRepository = Substitute.For<IBasketRepository>();
            _mockLogger = Substitute.For<ILogger<CreateBasketCommandHandler>>();
            _handler = new CreateBasketCommandHandler(_mockRepository, _mockLogger);
        }

        [Fact]
        public async Task Handle_ShouldCreateBasketAndReturnId()
        {
            // Arrange
            var command = new CreateBasketCommand();
            
            // Setup the repository to capture the basket that gets added
            ShoppingBasket.Basket.API.Domain.Entities.Basket? capturedBasket = null;
            _mockRepository.AddAsync(Arg.Any<ShoppingBasket.Basket.API.Domain.Entities.Basket>())
                .Returns(callInfo =>
                {
                    capturedBasket = callInfo.Arg<ShoppingBasket.Basket.API.Domain.Entities.Basket>();
                    return Task.FromResult(capturedBasket);
                });

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().Be(capturedBasket!.Id);
            await _mockRepository.Received(1).AddAsync(Arg.Any<ShoppingBasket.Basket.API.Domain.Entities.Basket>());
            
            // Verify logging
            _mockLogger.Received(1).Log(
                LogLevel.Information,
                Arg.Any<EventId>(),
                Arg.Is<object>(v => v.ToString()!.Contains("CreateBasketCommandHandler : Handle - Basket created with ID")),
                Arg.Any<Exception>(),
                Arg.Any<Func<object, Exception?, string>>());
        }

        [Fact]
        public void Constructor_WithNullRepository_ShouldThrowArgumentNullException()
        {
            // Act & Assert
            var action = () => new CreateBasketCommandHandler(null!, _mockLogger);
            action.Should().Throw<ArgumentNullException>();
        }

        [Fact]
        public void Constructor_WithNullLogger_ShouldThrowArgumentNullException()
        {
            // Act & Assert
            var action = () => new CreateBasketCommandHandler(_mockRepository, null!);
            action.Should().Throw<ArgumentNullException>();
        }

        [Fact]
        public async Task Handle_WhenRepositoryThrowsException_ShouldPropagateException()
        {
            // Arrange
            var command = new CreateBasketCommand();
            var exception = new Exception("Database error");
            _mockRepository.AddAsync(Arg.Any<ShoppingBasket.Basket.API.Domain.Entities.Basket>())
                .Returns(Task.FromException<ShoppingBasket.Basket.API.Domain.Entities.Basket>(exception));

            // Act & Assert
            var action = async () => await _handler.Handle(command, CancellationToken.None);
            await action.Should().ThrowAsync<Exception>()
                .WithMessage("Database error");
                
            // Verify error logging
            _mockLogger.Received(1).Log(
                LogLevel.Error,
                Arg.Any<EventId>(),
                Arg.Is<object>(v => v.ToString()!.Contains("CreateBasketCommandHandler : Handle - Failed to create basket")),
                Arg.Is<Exception>(ex => ex == exception),
                Arg.Any<Func<object, Exception?, string>>());
        }
    }
}