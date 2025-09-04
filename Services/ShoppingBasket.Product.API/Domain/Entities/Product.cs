using ShoppingBasket.Shared.Domain.Common;
using ShoppingBasket.Shared.Domain.ValueObjects;

namespace ShoppingBasket.Product.API.Domain.Entities
{
    /// <summary>
    /// Product entity
    /// </summary>
    public class Product : Entity
    {
        public string Name { get; private set; } = string.Empty;
        public string Description { get; private set; } = string.Empty;
        public Money Price { get; private set; } = Money.Zero();
        public bool IsActive { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime UpdatedAt { get; private set; }
        
        private Product() { } // For EF Core
        
        public Product(string name, string description, Money price)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name, nameof(name));
            ArgumentException.ThrowIfNullOrWhiteSpace(description, nameof(description));
            ArgumentNullException.ThrowIfNull(price, nameof(price));
            
            Name = name;
            Description = description;
            Price = price;
            IsActive = true;
            CreatedAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
        }
        
        public void UpdatePrice(Money newPrice)
        {
            ArgumentNullException.ThrowIfNull(newPrice, nameof(newPrice));
            Price = newPrice;
            UpdatedAt = DateTime.UtcNow;
        }
        
        public void Deactivate()
        {
            IsActive = false;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
