using ShoppingBasket.Shared.Domain.Common;

namespace ShoppingBasket.Shared.Domain.ValueObjects
{
    /// <summary>
    /// Represents a monetary value
    /// </summary>
    public class Money : ValueObject
    {
        public decimal Amount { get; }
        public string Currency { get; }
        
        public Money(decimal amount, string currency = "GBP")
        {
            if (amount < 0) throw new ArgumentException("Amount cannot be negative", nameof(amount));
            if (string.IsNullOrWhiteSpace(currency)) throw new ArgumentException("Currency cannot be null or empty", nameof(currency));
            
            Amount = amount;
            Currency = currency;
        }
        
        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Amount;
            yield return Currency;
        }
        
        public static Money Zero() => new(0m);
        
        public Money Add(Money other)
        {
            if (Currency != other.Currency) 
                throw new InvalidOperationException("Cannot add different currencies");
            return new Money(Amount + other.Amount, Currency);
        }
        
        public Money Subtract(Money other)
        {
            if (Currency != other.Currency) 
                throw new InvalidOperationException("Cannot subtract different currencies");
            return new Money(Amount - other.Amount, Currency);
        }
        
        public Money Multiply(decimal multiplier) => new(Amount * multiplier, Currency);
        
        public override string ToString() => $"{Amount:N2} {Currency}";
    }
}
