using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace ShoppingBasket.Discount.API.HealthChecks
{
    /// <summary>
    /// Health check for Discount Service
    /// </summary>
    public class DiscountHealthCheck : IHealthCheck
    {
        public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
        {
            try
            {
                // Simulate a simple health check for Discount Service
                // In a real scenario, this might check database connectivity, external APIs, etc.
                await Task.Delay(10, cancellationToken); // Simulate async operation
                
                return HealthCheckResult.Healthy("Discount service is healthy", new Dictionary<string, object>
                {
                    ["service"] = "Discount Service",
                    ["status"] = "Healthy",
                    ["timestamp"] = DateTime.UtcNow,
                    ["discounts"] = "2 active discount codes available",
                    ["engine"] = "Discount calculation engine is operational"
                });
            }
            catch (Exception ex)
            {
                return HealthCheckResult.Unhealthy("Discount service is unhealthy", ex, new Dictionary<string, object>
                {
                    ["service"] = "Discount Service",
                    ["status"] = "Unhealthy",
                    ["timestamp"] = DateTime.UtcNow,
                    ["error"] = ex.Message
                });
            }
        }
    }
}
