using ShoppingBasket.Shared.Domain.Common;

namespace ShoppingBasket.Shared.Domain.Entities
{
    /// <summary>
    /// Outbox message for reliable message delivery
    /// </summary>
    public class OutboxMessage : Entity
    {
        public string Endpoint { get; private set; }
        public string HttpMethod { get; private set; }
        public string Payload { get; private set; }
        public string? IdempotencyKey { get; private set; }
        public int RetryCount { get; private set; }
        public DateTime NextRetryAt { get; private set; }
        public OutboxStatus Status { get; private set; }
        public string? ErrorMessage { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime? ProcessedAt { get; private set; }

        private OutboxMessage() 
        {
            Endpoint = string.Empty;
            HttpMethod = string.Empty;
            Payload = string.Empty;
        }

        public OutboxMessage(string endpoint, string httpMethod, string payload, string? idempotencyKey = null)
        {
            Endpoint = endpoint ?? throw new ArgumentNullException(nameof(endpoint));
            HttpMethod = httpMethod ?? throw new ArgumentNullException(nameof(httpMethod));
            Payload = payload ?? throw new ArgumentNullException(nameof(payload));
            IdempotencyKey = idempotencyKey;
            RetryCount = 0;
            NextRetryAt = DateTime.UtcNow;
            Status = OutboxStatus.Pending;
            CreatedAt = DateTime.UtcNow;
        }

        public void MarkAsProcessing()
        {
            Status = OutboxStatus.Processing;
        }

        public void MarkAsCompleted()
        {
            Status = OutboxStatus.Completed;
            ProcessedAt = DateTime.UtcNow;
        }

        public void MarkAsFailed(string errorMessage, int maxRetries = 3)
        {
            RetryCount++;
            ErrorMessage = errorMessage;

            if (RetryCount >= maxRetries)
            {
                Status = OutboxStatus.Failed;
            }
            else
            {
                Status = OutboxStatus.Pending;
                // Exponential backoff: 2^retryCount minutes
                NextRetryAt = DateTime.UtcNow.AddMinutes(Math.Pow(2, RetryCount));
            }
        }

        public bool ShouldRetry()
        {
            return Status == OutboxStatus.Pending && 
                   RetryCount < 3 && 
                   DateTime.UtcNow >= NextRetryAt;
        }
    }

    /// <summary>
    /// Outbox message status
    /// </summary>
    public enum OutboxStatus
    {
        Pending = 0,
        Processing = 1,
        Completed = 2,
        Failed = 3
    }
}
