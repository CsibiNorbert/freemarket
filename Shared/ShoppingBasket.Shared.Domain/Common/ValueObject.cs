using System;
using System.Collections.Generic;
using System.Linq;

namespace ShoppingBasket.Shared.Domain.Common
{
    /// <summary>
    /// Base class for value objects
    /// </summary>
    public abstract class ValueObject
    {
        protected static bool EqualOperator(ValueObject? one, ValueObject? two)
        {
            if (one is null ^ two is null) return false;
            return one is null || one.Equals(two);
        }
        
        protected static bool NotEqualOperator(ValueObject? one, ValueObject? two)
        {
            return !EqualOperator(one, two);
        }
        
        protected abstract IEnumerable<object> GetEqualityComponents();
        
        public override bool Equals(object? obj)
        {
            if (obj == null || obj.GetType() != GetType())
                return false;
                
            var other = (ValueObject)obj;
            return GetEqualityComponents().SequenceEqual(other.GetEqualityComponents());
        }
        
        public override int GetHashCode()
        {
            return GetEqualityComponents()
                .Select(x => x != null ? x.GetHashCode() : 0)
                .Aggregate((hash, next) => hash ^ next);
        }
        
        public static bool operator ==(ValueObject? one, ValueObject? two) => EqualOperator(one, two);
        public static bool operator !=(ValueObject? one, ValueObject? two) => NotEqualOperator(one, two);
    }
}
