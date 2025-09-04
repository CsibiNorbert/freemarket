using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;

namespace ShoppingBasket.Shared.Infrastructure.Extensions
{
    /// <summary>
    /// Idempotency extensions for HTTP clients
    /// </summary>
    public static class IdempotencyExtensions
    {
        /// <summary>
        /// Add idempotency support to HTTP client
        /// </summary>
        public static IHttpClientBuilder AddIdempotency(this IHttpClientBuilder builder)
        {
            builder.Services.AddMemoryCache();
            return builder;
        }
    }

    /// <summary>
    /// Idempotent HTTP client wrapper
    /// </summary>
    public class IdempotentHttpClient
    {
        private readonly HttpClient _httpClient;
        private readonly IMemoryCache _cache;
        private readonly ILogger<IdempotentHttpClient> _logger;

        public IdempotentHttpClient(HttpClient httpClient, IMemoryCache cache, ILogger<IdempotentHttpClient> logger)
        {
            _httpClient = httpClient;
            _cache = cache;
            _logger = logger;
        }

        /// <summary>
        /// Send POST request with idempotency support
        /// </summary>
        public async Task<HttpResponseMessage> PostAsync<T>(string url, T data, string? idempotencyKey = null)
        {
            var key = idempotencyKey ?? Guid.NewGuid().ToString();
            
            // Check cache first
            var cacheKey = $"idempotency:{key}";
            if (_cache.TryGetValue(cacheKey, out HttpResponseMessage? cachedResponse))
            {
                _logger.LogInformation("IdempotentHttpClient : PostAsync - Returning cached response for key: {Key}", key);
                return cachedResponse!;
            }

            // Make request
            var request = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = JsonContent.Create(data)
            };
            request.Headers.Add("Idempotency-Key", key);

            var response = await _httpClient.SendAsync(request);

            // Cache successful responses
            if (response.IsSuccessStatusCode)
            {
                _cache.Set(cacheKey, response, TimeSpan.FromMinutes(30));
                _logger.LogInformation("IdempotentHttpClient : PostAsync - Cached response for key: {Key}", key);
            }

            return response;
        }

        /// <summary>
        /// Send GET request (naturally idempotent)
        /// </summary>
        public async Task<HttpResponseMessage> GetAsync(string url)
        {
            return await _httpClient.GetAsync(url);
        }
    }
}
