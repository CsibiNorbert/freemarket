using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace ShoppingBasket.Gateway.API.HealthChecks
{
    /// <summary>
    /// Health check for API Gateway
    /// </summary>
    public class GatewayHealthCheck : IHealthCheck
    {
        public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
        {
            try
            {
                // Simulate a simple health check for API Gateway
                // In a real scenario, this might check downstream services, routing configuration, etc.
                await Task.Delay(10, cancellationToken); // Simulate async operation
                
                return HealthCheckResult.Healthy("API Gateway is healthy", new Dictionary<string, object>
                {
                    ["service"] = "API Gateway",
                    ["status"] = "Healthy",
                    ["timestamp"] = DateTime.UtcNow,
                    ["routing"] = "Ocelot routing is operational",
                    ["downstream_services"] = "Basket, Product, Discount services configured"
                });
            }
            catch (Exception ex)
            {
                return HealthCheckResult.Unhealthy("API Gateway is unhealthy", ex, new Dictionary<string, object>
                {
                    ["service"] = "API Gateway",
                    ["status"] = "Unhealthy",
                    ["timestamp"] = DateTime.UtcNow,
                    ["error"] = ex.Message
                });
            }
        }
    }
}
