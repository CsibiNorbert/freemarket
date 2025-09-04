using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Polly;
using Polly.Extensions.Http;
using Polly.Timeout;

namespace ShoppingBasket.Shared.Infrastructure.Extensions
{
    /// <summary>
    /// Polly resilience policies for HTTP clients
    /// </summary>
    public static class PollyExtensions
    {
        /// <summary>
        /// Add retry policy with exponential backoff
        /// </summary>
        public static IHttpClientBuilder AddRetryPolicy(this IHttpClientBuilder builder, ILogger logger)
        {
            return builder.AddPolicyHandler(GetRetryPolicy(logger));
        }

        /// <summary>
        /// Add circuit breaker policy
        /// </summary>
        public static IHttpClientBuilder AddCircuitBreakerPolicy(this IHttpClientBuilder builder, ILogger logger)
        {
            return builder.AddPolicyHandler(GetCircuitBreakerPolicy(logger));
        }

        /// <summary>
        /// Add timeout policy
        /// </summary>
        public static IHttpClientBuilder AddTimeoutPolicy(this IHttpClientBuilder builder, ILogger logger)
        {
            return builder.AddPolicyHandler(GetTimeoutPolicy(logger));
        }

        /// <summary>
        /// Add comprehensive resilience policies (retry + circuit breaker + timeout)
        /// </summary>
        public static IHttpClientBuilder AddResiliencePolicies(this IHttpClientBuilder builder, ILogger logger)
        {
            return builder
                .AddRetryPolicy(logger)
                .AddCircuitBreakerPolicy(logger)
                .AddTimeoutPolicy(logger);
        }

        private static IAsyncPolicy<HttpResponseMessage> GetRetryPolicy(ILogger logger)
        {
            return HttpPolicyExtensions
                .HandleTransientHttpError()
                .OrResult(msg => !msg.IsSuccessStatusCode)
                .Or<TimeoutRejectedException>()
                .WaitAndRetryAsync(
                    retryCount: 3,
                    sleepDurationProvider: retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
                    onRetry: (outcome, timespan, retryCount, context) =>
                    {
                        var serviceName = context.GetValueOrDefault("ServiceName", "Unknown");
                        logger.LogWarning("PollyExtensions : GetRetryPolicy - Retry {RetryCount} for {ServiceName} after {Delay}ms. Reason: {Reason}",
                            retryCount, serviceName, timespan.TotalMilliseconds, outcome.Exception?.Message ?? outcome.Result?.StatusCode.ToString());
                    });
        }

        private static IAsyncPolicy<HttpResponseMessage> GetCircuitBreakerPolicy(ILogger logger)
        {
            return HttpPolicyExtensions
                .HandleTransientHttpError()
                .CircuitBreakerAsync(
                    handledEventsAllowedBeforeBreaking: 3,
                    durationOfBreak: TimeSpan.FromSeconds(30),
                    onBreak: (exception, duration) =>
                    {
                        logger.LogError("PollyExtensions : GetCircuitBreakerPolicy - Circuit breaker opened for {Duration}s. Exception: {Exception}",
                            duration.TotalSeconds, exception.Exception?.Message ?? exception.Result?.StatusCode.ToString());
                    },
                    onReset: () =>
                    {
                        logger.LogInformation("PollyExtensions : GetCircuitBreakerPolicy - Circuit breaker reset");
                    },
                    onHalfOpen: () =>
                    {
                        logger.LogInformation("PollyExtensions : GetCircuitBreakerPolicy - Circuit breaker half-open");
                    });
        }

        private static IAsyncPolicy<HttpResponseMessage> GetTimeoutPolicy(ILogger logger)
        {
            return Policy.TimeoutAsync<HttpResponseMessage>(
                timeout: TimeSpan.FromSeconds(10));
        }
    }
}
