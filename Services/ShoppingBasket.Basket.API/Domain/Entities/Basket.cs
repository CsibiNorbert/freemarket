using ShoppingBasket.Shared.Domain.Common;
using ShoppingBasket.Shared.Domain.ValueObjects;
using ShoppingBasket.Basket.API.Domain.ValueObjects;

namespace ShoppingBasket.Basket.API.Domain.Entities
{
    /// <summary>
    /// Basket aggregate root
    /// </summary>
    public class Basket : Entity
    {
        private readonly List<BasketItem> _items = new();
        private readonly List<Guid> _appliedDiscountCodes = new();
        
        public IReadOnlyCollection<BasketItem> Items => _items.AsReadOnly();
        public IReadOnlyCollection<Guid> AppliedDiscountCodes => _appliedDiscountCodes.AsReadOnly();
        public ShippingAddress? ShippingAddress { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime UpdatedAt { get; private set; }
        
        public Money SubTotal => new(_items.Sum(x => x.TotalPrice.Amount));
        public Money ShippingCost { get; private set; } = Money.Zero();
        
        public Basket()
        {
            CreatedAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
        }
        
        public void AddItem(Guid productId, string productName, Money unitPrice, int quantity)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(productName, nameof(productName));
            ArgumentNullException.ThrowIfNull(unitPrice, nameof(unitPrice));
            
            if (quantity <= 0) throw new ArgumentException("Quantity must be greater than zero", nameof(quantity));
            
            var existingItem = _items.FirstOrDefault(x => x.ProductId == productId);
            if (existingItem != null)
            {
                existingItem.UpdateQuantity(existingItem.Quantity + quantity);
            }
            else
            {
                _items.Add(new BasketItem(productId, productName, unitPrice, quantity));
            }
            
            UpdatedAt = DateTime.UtcNow;
        }
        
        public void UpdateItemQuantity(Guid productId, int newQuantity)
        {
            var item = _items.FirstOrDefault(x => x.ProductId == productId) 
                ?? throw new InvalidOperationException("Item not found in basket");
            
            item.UpdateQuantity(newQuantity);
            UpdatedAt = DateTime.UtcNow;
        }
        
        public void RemoveItem(Guid productId)
        {
            var item = _items.FirstOrDefault(x => x.ProductId == productId) 
                ?? throw new InvalidOperationException("Item not found in basket");
            
            _items.Remove(item);
            UpdatedAt = DateTime.UtcNow;
        }
        
        public void AddDiscountedItem(Guid productId, string productName, Money unitPrice, int quantity)
        {
            AddItem(productId, productName, unitPrice, quantity);
            var item = _items.FirstOrDefault(x => x.ProductId == productId);
            item?.MarkAsDiscounted();
        }
        
        public void ApplyDiscountCode(Guid discountCodeId)
        {
            if (_appliedDiscountCodes.Contains(discountCodeId))
                throw new InvalidOperationException("Discount code is already applied");
            
            _appliedDiscountCodes.Add(discountCodeId);
            UpdatedAt = DateTime.UtcNow;
        }
        
        public void RemoveDiscountCode(Guid discountCodeId)
        {
            var removed = _appliedDiscountCodes.Remove(discountCodeId);
            if (!removed)
                throw new InvalidOperationException("Discount code not found in basket");
            
            UpdatedAt = DateTime.UtcNow;
        }
        
        public void SetShippingAddress(ShippingAddress address)
        {
            ArgumentNullException.ThrowIfNull(address, nameof(address));
            ShippingAddress = address;
            ShippingCost = CalculateShippingCost(address);
            UpdatedAt = DateTime.UtcNow;
        }
        
        private Money CalculateShippingCost(ShippingAddress address)
        {
            return address.IsUkAddress 
                ? new Money(5.00m) 
                : new Money(15.00m);
        }
    }
}
