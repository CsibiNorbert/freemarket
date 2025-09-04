using Microsoft.Extensions.Logging;
using ShoppingBasket.Shared.Domain.Entities;
using ShoppingBasket.Shared.Domain.Repositories;
using System.Text.Json;

namespace ShoppingBasket.Shared.Infrastructure.Repositories
{
    /// <summary>
    /// In-memory implementation of outbox repository
    /// In production, this would use a database
    /// </summary>
    public class OutboxRepository : IOutboxRepository
    {
        private readonly List<OutboxMessage> _messages = new();
        private readonly ILogger<OutboxRepository> _logger;

        public OutboxRepository(ILogger<OutboxRepository> logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public Task AddAsync(OutboxMessage message)
        {
            _messages.Add(message);
            _logger.LogInformation("OutboxRepository : AddAsync - Added message {MessageId} for endpoint {Endpoint}", 
                message.Id, message.Endpoint);
            return Task.CompletedTask;
        }

        public Task<IEnumerable<OutboxMessage>> GetPendingMessagesAsync(int batchSize = 10)
        {
            var pendingMessages = _messages
                .Where(m => m.ShouldRetry())
                .OrderBy(m => m.NextRetryAt)
                .Take(batchSize)
                .ToList();

            _logger.LogInformation("OutboxRepository : GetPendingMessagesAsync - Found {Count} pending messages", 
                pendingMessages.Count);

            return Task.FromResult<IEnumerable<OutboxMessage>>(pendingMessages);
        }

        public Task UpdateAsync(OutboxMessage message)
        {
            var existingMessage = _messages.FirstOrDefault(m => m.Id == message.Id);
            if (existingMessage != null)
            {
                var index = _messages.IndexOf(existingMessage);
                _messages[index] = message;
                
                _logger.LogInformation("OutboxRepository : UpdateAsync - Updated message {MessageId} with status {Status}", 
                    message.Id, message.Status);
            }
            return Task.CompletedTask;
        }

        public Task<OutboxMessage?> GetByIdAsync(Guid id)
        {
            var message = _messages.FirstOrDefault(m => m.Id == id);
            return Task.FromResult(message);
        }

        public Task DeleteCompletedMessagesAsync(DateTime olderThan)
        {
            var messagesToDelete = _messages
                .Where(m => m.Status == OutboxStatus.Completed && m.ProcessedAt < olderThan)
                .ToList();

            foreach (var message in messagesToDelete)
            {
                _messages.Remove(message);
            }

            _logger.LogInformation("OutboxRepository : DeleteCompletedMessagesAsync - Deleted {Count} completed messages", 
                messagesToDelete.Count);

            return Task.CompletedTask;
        }
    }
}
