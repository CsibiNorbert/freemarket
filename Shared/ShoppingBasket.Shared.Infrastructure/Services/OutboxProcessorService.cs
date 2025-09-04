using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ShoppingBasket.Shared.Domain.Entities;
using ShoppingBasket.Shared.Domain.Repositories;
using System.Text.Json;

namespace ShoppingBasket.Shared.Infrastructure.Services
{
    /// <summary>
    /// Background service that processes outbox messages
    /// </summary>
    public class OutboxProcessorService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<OutboxProcessorService> _logger;
        private readonly TimeSpan _processingInterval = TimeSpan.FromSeconds(30);

        public OutboxProcessorService(IServiceProvider serviceProvider, ILogger<OutboxProcessorService> logger)
        {
            _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("OutboxProcessorService : ExecuteAsync - Starting outbox processor");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await ProcessOutboxMessagesAsync();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "OutboxProcessorService : ExecuteAsync - Error processing outbox messages");
                }

                await Task.Delay(_processingInterval, stoppingToken);
            }

            _logger.LogInformation("OutboxProcessorService : ExecuteAsync - Stopping outbox processor");
        }

        private async Task ProcessOutboxMessagesAsync()
        {
            using var scope = _serviceProvider.CreateScope();
            var outboxRepository = scope.ServiceProvider.GetRequiredService<IOutboxRepository>();
            var httpClientFactory = scope.ServiceProvider.GetRequiredService<IHttpClientFactory>();

            var pendingMessages = await outboxRepository.GetPendingMessagesAsync(10);

            foreach (var message in pendingMessages)
            {
                await ProcessMessageAsync(message, outboxRepository, httpClientFactory);
            }
        }

        private async Task ProcessMessageAsync(OutboxMessage message, IOutboxRepository outboxRepository, IHttpClientFactory httpClientFactory)
        {
            try
            {
                message.MarkAsProcessing();
                await outboxRepository.UpdateAsync(message);

                _logger.LogInformation("OutboxProcessorService : ProcessMessageAsync - Processing message {MessageId} for endpoint {Endpoint}", 
                    message.Id, message.Endpoint);

                var httpClient = httpClientFactory.CreateClient();
                
                // Add idempotency key if present
                if (!string.IsNullOrEmpty(message.IdempotencyKey))
                {
                    httpClient.DefaultRequestHeaders.Add("Idempotency-Key", message.IdempotencyKey);
                }

                HttpResponseMessage response;
                
                switch (message.HttpMethod.ToUpper())
                {
                    case "POST":
                        var postContent = new StringContent(message.Payload, System.Text.Encoding.UTF8, "application/json");
                        response = await httpClient.PostAsync(message.Endpoint, postContent);
                        break;
                        
                    case "PUT":
                        var putContent = new StringContent(message.Payload, System.Text.Encoding.UTF8, "application/json");
                        response = await httpClient.PutAsync(message.Endpoint, putContent);
                        break;
                        
                    case "DELETE":
                        response = await httpClient.DeleteAsync(message.Endpoint);
                        break;
                        
                    default:
                        throw new NotSupportedException($"HTTP method {message.HttpMethod} is not supported");
                }

                if (response.IsSuccessStatusCode)
                {
                    message.MarkAsCompleted();
                    _logger.LogInformation("OutboxProcessorService : ProcessMessageAsync - Successfully processed message {MessageId}", message.Id);
                }
                else
                {
                    var errorMessage = $"HTTP {response.StatusCode}: {await response.Content.ReadAsStringAsync()}";
                    message.MarkAsFailed(errorMessage);
                    _logger.LogWarning("OutboxProcessorService : ProcessMessageAsync - Failed to process message {MessageId}: {Error}", 
                        message.Id, errorMessage);
                }

                await outboxRepository.UpdateAsync(message);
            }
            catch (Exception ex)
            {
                message.MarkAsFailed(ex.Message);
                await outboxRepository.UpdateAsync(message);
                
                _logger.LogError(ex, "OutboxProcessorService : ProcessMessageAsync - Exception processing message {MessageId}", message.Id);
            }
        }
    }
}
