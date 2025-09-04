using Microsoft.Extensions.Logging;
using ShoppingBasket.Shared.Domain.Entities;
using ShoppingBasket.Shared.Domain.Repositories;
using System.Text.Json;

namespace ShoppingBasket.Shared.Infrastructure.HttpClients
{
    /// <summary>
    /// HTTP client that uses outbox pattern for reliable message delivery
    /// </summary>
    public class OutboxHttpClient
    {
        private readonly HttpClient _httpClient;
        private readonly IOutboxRepository _outboxRepository;
        private readonly ILogger<OutboxHttpClient> _logger;

        public OutboxHttpClient(HttpClient httpClient, IOutboxRepository outboxRepository, ILogger<OutboxHttpClient> logger)
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            _outboxRepository = outboxRepository ?? throw new ArgumentNullException(nameof(outboxRepository));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Send POST request using outbox pattern
        /// </summary>
        public async Task<Guid> PostAsync<T>(string endpoint, T data, string? idempotencyKey = null)
        {
            var payload = JsonSerializer.Serialize(data);
            var message = new OutboxMessage(endpoint, "POST", payload, idempotencyKey);
            
            await _outboxRepository.AddAsync(message);
            
            _logger.LogInformation("OutboxHttpClient : PostAsync - Queued message {MessageId} for endpoint {Endpoint}", 
                message.Id, endpoint);
            
            return message.Id;
        }

        /// <summary>
        /// Send PUT request using outbox pattern
        /// </summary>
        public async Task<Guid> PutAsync<T>(string endpoint, T data, string? idempotencyKey = null)
        {
            var payload = JsonSerializer.Serialize(data);
            var message = new OutboxMessage(endpoint, "PUT", payload, idempotencyKey);
            
            await _outboxRepository.AddAsync(message);
            
            _logger.LogInformation("OutboxHttpClient : PutAsync - Queued message {MessageId} for endpoint {Endpoint}", 
                message.Id, endpoint);
            
            return message.Id;
        }

        /// <summary>
        /// Send DELETE request using outbox pattern
        /// </summary>
        public async Task<Guid> DeleteAsync(string endpoint, string? idempotencyKey = null)
        {
            var message = new OutboxMessage(endpoint, "DELETE", string.Empty, idempotencyKey);
            
            await _outboxRepository.AddAsync(message);
            
            _logger.LogInformation("OutboxHttpClient : DeleteAsync - Queued message {MessageId} for endpoint {Endpoint}", 
                message.Id, endpoint);
            
            return message.Id;
        }

        /// <summary>
        /// Send GET request (direct, no outbox needed)
        /// </summary>
        public async Task<HttpResponseMessage> GetAsync(string endpoint)
        {
            _logger.LogInformation("OutboxHttpClient : GetAsync - Sending GET request to {Endpoint}", endpoint);
            return await _httpClient.GetAsync(endpoint);
        }
    }
}
