using MediatR;
using ShoppingBasket.Shared.Domain.ValueObjects;

namespace ShoppingBasket.Basket.API.Application.Commands
{
    /// <summary>
    /// Command to add an item to the basket
    /// </summary>
    public class AddItemToBasketCommand : IRequest
    {
        public Guid BasketId { get; }
        public Guid ProductId { get; }
        public string ProductName { get; }
        public Money UnitPrice { get; }
        public int Quantity { get; }
        
        public AddItemToBasketCommand(Guid basketId, Guid productId, string productName, Money unitPrice, int quantity)
        {
            BasketId = basketId;
            ProductId = productId;
            ProductName = productName;
            UnitPrice = unitPrice;
            Quantity = quantity;
        }
    }
}
