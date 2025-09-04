using ShoppingBasket.Basket.API.Domain.Entities;

namespace ShoppingBasket.Basket.API.Domain.Repositories
{
    /// <summary>
    /// Repository for managing shopping baskets - handles all the CRUD operations for baskets
    /// </summary>
    public interface IBasketRepository
    {
        /// <summary>
        /// Gets a basket by its ID - returns null if not found
        /// </summary>
        /// <param name="id">The basket ID</param>
        /// <returns>The basket if found, null otherwise</returns>
        Task<Entities.Basket?> GetByIdAsync(Guid id);
        
        /// <summary>
        /// Creates a new basket in the store
        /// </summary>
        /// <param name="basket">The basket to create</param>
        /// <returns>The created basket</returns>
        Task<Entities.Basket> AddAsync(Entities.Basket basket);
        
        /// <summary>
        /// Updates an existing basket - useful when adding/removing items
        /// </summary>
        /// <param name="basket">The basket to update</param>
        /// <returns>The updated basket</returns>
        Task<Entities.Basket> UpdateAsync(Entities.Basket basket);
        
        /// <summary>
        /// Deletes a basket - probably when the user abandons their cart
        /// </summary>
        /// <param name="id">The basket ID to delete</param>
        Task DeleteAsync(Guid id);
        
        /// <summary>
        /// Checks if a basket exists - good for validation
        /// </summary>
        /// <param name="id">The basket ID to check</param>
        /// <returns>True if the basket exists, false otherwise</returns>
        Task<bool> ExistsAsync(Guid id);
    }
}
