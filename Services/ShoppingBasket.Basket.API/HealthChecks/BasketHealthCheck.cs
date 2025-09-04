using Microsoft.Extensions.Diagnostics.HealthChecks;
using ShoppingBasket.Basket.API.Domain.Repositories;

namespace ShoppingBasket.Basket.API.HealthChecks
{
    /// <summary>
    /// Health check for Basket Service
    /// </summary>
    public class BasketHealthCheck : IHealthCheck
    {
        private readonly IBasketRepository _basketRepository;

        public BasketHealthCheck(IBasketRepository basketRepository)
        {
            _basketRepository = basketRepository;
        }

        public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
        {
            try
            {
                // Test repository connectivity by attempting to get a non-existent basket
                // This will test if the repository is working without creating actual data
                await _basketRepository.GetByIdAsync(Guid.Empty);
                
                return HealthCheckResult.Healthy("Basket service is healthy", new Dictionary<string, object>
                {
                    ["service"] = "Basket Service",
                    ["status"] = "Healthy",
                    ["timestamp"] = DateTime.UtcNow,
                    ["repository"] = "In-Memory Repository"
                });
            }
            catch (Exception ex)
            {
                return HealthCheckResult.Unhealthy("Basket service is unhealthy", ex, new Dictionary<string, object>
                {
                    ["service"] = "Basket Service",
                    ["status"] = "Unhealthy",
                    ["timestamp"] = DateTime.UtcNow,
                    ["error"] = ex.Message
                });
            }
        }
    }
}
