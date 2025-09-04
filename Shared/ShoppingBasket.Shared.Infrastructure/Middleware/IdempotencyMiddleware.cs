using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using System.Text;

namespace ShoppingBasket.Shared.Infrastructure.Middleware
{
    /// <summary>
    /// Middleware that handles idempotency for HTTP requests
    /// </summary>
    public class IdempotencyMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IMemoryCache _cache;
        private readonly ILogger<IdempotencyMiddleware> _logger;
        private readonly TimeSpan _cacheExpiration = TimeSpan.FromMinutes(30);

        public IdempotencyMiddleware(RequestDelegate next, IMemoryCache cache, ILogger<IdempotencyMiddleware> logger)
        {
            _next = next ?? throw new ArgumentNullException(nameof(next));
            _cache = cache ?? throw new ArgumentNullException(nameof(cache));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Only apply idempotency to POST, PUT, DELETE requests
            if (!IsIdempotentMethod(context.Request.Method))
            {
                await _next(context);
                return;
            }

            var idempotencyKey = GetIdempotencyKey(context);
            if (string.IsNullOrEmpty(idempotencyKey))
            {
                await _next(context);
                return;
            }

            var cacheKey = $"idempotency:{idempotencyKey}";
            
            // Check if we have a cached response
            if (_cache.TryGetValue(cacheKey, out CachedResponse? cachedResponse))
            {
                _logger.LogInformation("IdempotencyMiddleware : InvokeAsync - Returning cached response for key: {Key}", idempotencyKey);
                
                context.Response.StatusCode = cachedResponse.StatusCode;
                context.Response.ContentType = cachedResponse.ContentType;
                
                foreach (var header in cachedResponse.Headers)
                {
                    context.Response.Headers[header.Key] = header.Value;
                }
                
                await context.Response.WriteAsync(cachedResponse.Body ?? string.Empty);
                return;
            }

            // Capture the response
            var originalBodyStream = context.Response.Body;
            using var responseBody = new MemoryStream();
            context.Response.Body = responseBody;

            await _next(context);

            // Cache successful responses
            if (context.Response.StatusCode >= 200 && context.Response.StatusCode < 300)
            {
                var responseBodyText = await GetResponseBodyAsync(responseBody);
                var headers = context.Response.Headers.ToDictionary(h => h.Key, h => h.Value.ToString());
                
                var responseToCache = new CachedResponse
                {
                    StatusCode = context.Response.StatusCode,
                    ContentType = context.Response.ContentType ?? "application/json",
                    Headers = headers,
                    Body = responseBodyText
                };

                _cache.Set(cacheKey, responseToCache, _cacheExpiration);
                
                _logger.LogInformation("IdempotencyMiddleware : InvokeAsync - Cached response for key: {Key}", idempotencyKey);
            }

            // Copy the response back to the original stream
            responseBody.Seek(0, SeekOrigin.Begin);
            await responseBody.CopyToAsync(originalBodyStream);
        }

        private static bool IsIdempotentMethod(string method)
        {
            return method.Equals("POST", StringComparison.OrdinalIgnoreCase) ||
                   method.Equals("PUT", StringComparison.OrdinalIgnoreCase) ||
                   method.Equals("DELETE", StringComparison.OrdinalIgnoreCase);
        }

        private static string? GetIdempotencyKey(HttpContext context)
        {
            // Check header first
            if (context.Request.Headers.TryGetValue("Idempotency-Key", out var headerValue))
            {
                return headerValue.FirstOrDefault();
            }

            // Check query parameter as fallback
            if (context.Request.Query.TryGetValue("idempotencyKey", out var queryValue))
            {
                return queryValue.FirstOrDefault();
            }

            return null;
        }

        private static async Task<string> GetResponseBodyAsync(Stream responseBody)
        {
            responseBody.Seek(0, SeekOrigin.Begin);
            using var reader = new StreamReader(responseBody, Encoding.UTF8, leaveOpen: true);
            return await reader.ReadToEndAsync();
        }

        private class CachedResponse
        {
            public int StatusCode { get; set; }
            public string ContentType { get; set; } = string.Empty;
            public Dictionary<string, string> Headers { get; set; } = new();
            public string Body { get; set; } = string.Empty;
        }
    }
}
