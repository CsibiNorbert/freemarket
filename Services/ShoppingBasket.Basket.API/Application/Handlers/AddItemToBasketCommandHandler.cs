using MediatR;
using ShoppingBasket.Basket.API.Application.Commands;
using ShoppingBasket.Basket.API.Domain.Repositories;

namespace ShoppingBasket.Basket.API.Application.Handlers
{
    /// <summary>
    /// Handler for adding an item to the basket
    /// </summary>
    public class AddItemToBasketCommandHandler : IRequestHandler<AddItemToBasketCommand>
    {
        private readonly IBasketRepository _basketRepository;
        
        public AddItemToBasketCommandHandler(IBasketRepository basketRepository)
        {
            _basketRepository = basketRepository ?? throw new ArgumentNullException(nameof(basketRepository));
        }
        
        public async Task Handle(AddItemToBasketCommand request, CancellationToken cancellationToken)
        {
            var basket = await _basketRepository.GetByIdAsync(request.BasketId);
            if (basket == null)
                throw new InvalidOperationException($"Basket with ID {request.BasketId} not found");
            
            basket.AddItem(request.ProductId, request.ProductName, request.UnitPrice, request.Quantity);
            await _basketRepository.UpdateAsync(basket);
        }
    }
}
