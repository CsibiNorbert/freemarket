using ShoppingBasket.Shared.Domain.Common;
using ShoppingBasket.Shared.Domain.ValueObjects;

namespace ShoppingBasket.Basket.API.Domain.Entities
{
    /// <summary>
    /// Basket item entity
    /// </summary>
    public class BasketItem : Entity
    {
        public Guid ProductId { get; private set; }
        public string ProductName { get; private set; } = string.Empty;
        public Money UnitPrice { get; private set; } = Money.Zero();
        public int Quantity { get; private set; }
        public bool IsDiscounted { get; private set; }
        
        public Money TotalPrice => UnitPrice.Multiply(Quantity);
        
        private BasketItem() { } // For EF Core
        
        public BasketItem(Guid productId, string productName, Money unitPrice, int quantity)
        {
            ProductId = productId;
            ProductName = productName;
            UnitPrice = unitPrice;
            Quantity = quantity;
            IsDiscounted = false;
        }
        
        public void UpdateQuantity(int newQuantity)
        {
            if (newQuantity <= 0) throw new ArgumentException("Quantity must be greater than zero");
            Quantity = newQuantity;
        }
        
        public void MarkAsDiscounted()
        {
            IsDiscounted = true;
        }
    }
}
