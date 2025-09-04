using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ShoppingBasket.Shared.Contracts.Discount;

namespace ShoppingBasket.Discount.API.Controllers
{
    /// <summary>
    /// Controller for managing discount codes
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class DiscountsController : ControllerBase
    {
        private readonly ILogger<DiscountsController> _logger;
        private readonly List<DiscountCodeDto> _discountCodes = new();

        public DiscountsController(ILogger<DiscountsController> logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));

            // Seed some sample discount codes
            _discountCodes.Add(new DiscountCodeDto(
                Guid.NewGuid(),
                "SAVE10",
                10m,
                null,
                true,
                DateTime.UtcNow.AddDays(30),
                DateTime.UtcNow
            ));

            _discountCodes.Add(new DiscountCodeDto(
                Guid.NewGuid(),
                "WELCOME20",
                20m,
                null,
                true,
                DateTime.UtcNow.AddDays(60),
                DateTime.UtcNow
            ));

            _logger.LogInformation("DiscountsController : Constructor - Discount catalog initialized with {DiscountCount} discount codes", _discountCodes.Count);
        }

        /// <summary>
        /// Gets all active discount codes
        /// </summary>
        [HttpGet]
        public ActionResult<IEnumerable<DiscountCodeDto>> GetDiscountCodes()
        {
            try
            {
                var activeDiscounts = _discountCodes.Where(d => d.IsActive && (d.ExpiryDate == null || d.ExpiryDate > DateTime.UtcNow)).ToList();
                _logger.LogInformation("DiscountsController : GetDiscountCodes - Retrieved {DiscountCount} active discount codes", activeDiscounts.Count);
                return Ok(activeDiscounts);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "DiscountsController : GetDiscountCodes - Failed to retrieve discount codes");
                throw;
            }
        }

        /// <summary>
        /// Gets a discount code by code
        /// </summary>
        [HttpGet("{code}")]
        public ActionResult<DiscountCodeDto> GetDiscountCode(string code)
        {
            try
            {
                var discount = _discountCodes.FirstOrDefault(d => 
                    d.Code.Equals(code, StringComparison.OrdinalIgnoreCase) && 
                    d.IsActive && 
                    (d.ExpiryDate == null || d.ExpiryDate > DateTime.UtcNow));

                if (discount == null)
                {
                    _logger.LogInformation("DiscountsController : GetDiscountCode - Discount code '{Code}' not found or expired", code);
                    return NotFound();
                }

                _logger.LogInformation("DiscountsController : GetDiscountCode - Retrieved discount code '{Code}' with ID: {DiscountId}", code, discount.Id);
                return Ok(discount);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "DiscountsController : GetDiscountCode - Failed to retrieve discount code '{Code}'", code);
                throw;
            }
        }

        /// <summary>
        /// Validates a discount code
        /// </summary>
        [HttpPost("validate")]
        public ActionResult<object> ValidateDiscountCode([FromBody] ValidateDiscountRequest request)
        {
            try
            {
                var discount = _discountCodes.FirstOrDefault(d => 
                    d.Code.Equals(request.Code, StringComparison.OrdinalIgnoreCase));

                var isValid = discount != null && 
                             discount.IsActive && 
                             (discount.ExpiryDate == null || discount.ExpiryDate > DateTime.UtcNow);

                var result = new
                {
                    IsValid = isValid,
                    Discount = isValid ? discount : null,
                    Message = isValid ? "Discount code is valid" : "Discount code is invalid or expired"
                };

                _logger.LogInformation("DiscountsController : ValidateDiscountCode - Discount code '{Code}' validation result: {IsValid}", request.Code, isValid);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "DiscountsController : ValidateDiscountCode - Failed to validate discount code '{Code}'", request.Code);
                throw;
            }
        }
    }

    /// <summary>
    /// Request model for validating discount codes
    /// </summary>
    public class ValidateDiscountRequest
    {
        public string Code { get; set; } = string.Empty;
    }
}
