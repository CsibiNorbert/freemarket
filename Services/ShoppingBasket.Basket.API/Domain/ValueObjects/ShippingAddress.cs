using ShoppingBasket.Shared.Domain.Common;

namespace ShoppingBasket.Basket.API.Domain.ValueObjects
{
    /// <summary>
    /// Shipping address value object
    /// </summary>
    public class ShippingAddress : ValueObject
    {
        public string Street { get; }
        public string City { get; }
        public string Country { get; }
        public string PostalCode { get; }
        
        public bool IsUkAddress => Country.Equals("UK", StringComparison.OrdinalIgnoreCase);
        
        public ShippingAddress(string street, string city, string country, string postalCode)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(street, nameof(street));
            ArgumentException.ThrowIfNullOrWhiteSpace(city, nameof(city));
            ArgumentException.ThrowIfNullOrWhiteSpace(country, nameof(country));
            ArgumentException.ThrowIfNullOrWhiteSpace(postalCode, nameof(postalCode));
            
            Street = street;
            City = city;
            Country = country;
            PostalCode = postalCode;
        }
        
        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Street;
            yield return City;
            yield return Country;
            yield return PostalCode;
        }
    }
}
