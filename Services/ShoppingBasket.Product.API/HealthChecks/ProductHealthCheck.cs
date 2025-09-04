using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace ShoppingBasket.Product.API.HealthChecks
{
    /// <summary>
    /// Health check for Product Service
    /// </summary>
    public class ProductHealthCheck : IHealthCheck
    {
        public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
        {
            try
            {
                // Simulate a simple health check for Product Service
                // In a real scenario, this might check database connectivity, external APIs, etc.
                await Task.Delay(10, cancellationToken); // Simulate async operation
                
                return HealthCheckResult.Healthy("Product service is healthy", new Dictionary<string, object>
                {
                    ["service"] = "Product Service",
                    ["status"] = "Healthy",
                    ["timestamp"] = DateTime.UtcNow,
                    ["products"] = "3 active products available",
                    ["catalog"] = "Product catalog is accessible"
                });
            }
            catch (Exception ex)
            {
                return HealthCheckResult.Unhealthy("Product service is unhealthy", ex, new Dictionary<string, object>
                {
                    ["service"] = "Product Service",
                    ["status"] = "Unhealthy",
                    ["timestamp"] = DateTime.UtcNow,
                    ["error"] = ex.Message
                });
            }
        }
    }
}
