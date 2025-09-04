using MediatR;
using Microsoft.Extensions.Logging;
using ShoppingBasket.Basket.API.Application.Commands;
using ShoppingBasket.Basket.API.Domain.Entities;
using ShoppingBasket.Basket.API.Domain.Repositories;
using Entities = ShoppingBasket.Basket.API.Domain.Entities;

namespace ShoppingBasket.Basket.API.Application.Handlers
{
    /// <summary>
    /// Handler for creating a new basket
    /// </summary>
    public class CreateBasketCommandHandler : IRequestHandler<CreateBasketCommand, Guid>
    {
        private readonly IBasketRepository _basketRepository;
        private readonly ILogger<CreateBasketCommandHandler> _logger;
        
        public CreateBasketCommandHandler(IBasketRepository basketRepository, ILogger<CreateBasketCommandHandler> logger)
        {
            _basketRepository = basketRepository ?? throw new ArgumentNullException(nameof(basketRepository));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }
        
        public async Task<Guid> Handle(CreateBasketCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var basket = new Entities.Basket();
                await _basketRepository.AddAsync(basket);
                
                _logger.LogInformation("CreateBasketCommandHandler : Handle - Basket created with ID: {BasketId}", basket.Id);
                return basket.Id;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "CreateBasketCommandHandler : Handle - Failed to create basket");
                throw;
            }
        }
    }
}
