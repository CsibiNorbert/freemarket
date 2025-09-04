using MediatR;

namespace ShoppingBasket.Basket.API.Application.Commands
{
    /// <summary>
    /// Command to create a new basket
    /// </summary>
    public class CreateBasketCommand : IRequest<Guid>
    {
    }
}
