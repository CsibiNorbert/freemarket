using ShoppingBasket.Shared.Domain.Entities;

namespace ShoppingBasket.Shared.Domain.Repositories
{
    /// <summary>
    /// Handles outbox messages for reliable message delivery - basically stores messages before sending them out
    /// </summary>
    public interface IOutboxRepository
    {
        /// <summary>
        /// Adds a new message to the outbox queue
        /// </summary>
        /// <param name="message">The message to store</param>
        Task AddAsync(OutboxMessage message);
        
        /// <summary>
        /// Gets pending messages that need to be processed - useful for the background service
        /// </summary>
        /// <param name="batchSize">How many messages to fetch at once</param>
        /// <returns>List of pending messages</returns>
        Task<IEnumerable<OutboxMessage>> GetPendingMessagesAsync(int batchSize = 10);
        
        /// <summary>
        /// Updates a message after processing - marks it as sent or failed
        /// </summary>
        /// <param name="message">The message to update</param>
        Task UpdateAsync(OutboxMessage message);
        
        /// <summary>
        /// Gets a specific message by its ID - handy for debugging
        /// </summary>
        /// <param name="id">The message ID</param>
        /// <returns>The message if found, null otherwise</returns>
        Task<OutboxMessage?> GetByIdAsync(Guid id);
        
        /// <summary>
        /// Cleans up old completed messages to keep the outbox from growing too large
        /// </summary>
        /// <param name="olderThan">Delete messages older than this date</param>
        Task DeleteCompletedMessagesAsync(DateTime olderThan);
    }
}
