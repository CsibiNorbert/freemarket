using System.Collections.Concurrent;
using ShoppingBasket.Basket.API.Domain.Entities;
using ShoppingBasket.Basket.API.Domain.Repositories;
using Entities = ShoppingBasket.Basket.API.Domain.Entities;

namespace ShoppingBasket.Basket.API.Infrastructure.Repositories
{
    /// <summary>
    /// In-memory implementation of basket repository
    /// </summary>
    public class InMemoryBasketRepository : IBasketRepository
    {
        private readonly ConcurrentDictionary<Guid, Entities.Basket> _baskets = new();
        
        public Task<Entities.Basket?> GetByIdAsync(Guid id)
        {
            _baskets.TryGetValue(id, out var basket);
            return Task.FromResult(basket);
        }
        
        public Task<Entities.Basket> AddAsync(Entities.Basket basket)
        {
            _baskets.TryAdd(basket.Id, basket);
            return Task.FromResult(basket);
        }
        
        public Task<Entities.Basket> UpdateAsync(Entities.Basket basket)
        {
            _baskets.AddOrUpdate(basket.Id, basket, (key, oldValue) => basket);
            return Task.FromResult(basket);
        }
        
        public Task DeleteAsync(Guid id)
        {
            _baskets.TryRemove(id, out _);
            return Task.CompletedTask;
        }
        
        public Task<bool> ExistsAsync(Guid id)
        {
            return Task.FromResult(_baskets.ContainsKey(id));
        }
    }
}
