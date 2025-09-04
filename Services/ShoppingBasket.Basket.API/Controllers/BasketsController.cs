using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ShoppingBasket.Basket.API.Application.Commands;
using ShoppingBasket.Basket.API.Domain.Entities;
using ShoppingBasket.Basket.API.Domain.Repositories;
using ShoppingBasket.Shared.Contracts.Basket;
using ShoppingBasket.Shared.Domain.ValueObjects;

using Entities = ShoppingBasket.Basket.API.Domain.Entities;

namespace ShoppingBasket.Basket.API.Controllers
{
    /// <summary>
    /// Controller for managing shopping baskets
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class BasketsController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IBasketRepository _basketRepository;
        private readonly ILogger<BasketsController> _logger;
        
        public BasketsController(IMediator mediator, IBasketRepository basketRepository, ILogger<BasketsController> logger)
        {
            _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
            _basketRepository = basketRepository ?? throw new ArgumentNullException(nameof(basketRepository));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }
        
        /// <summary>
        /// Creates a new shopping basket
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<Guid>> CreateBasket()
        {
            try
            {
                var command = new CreateBasketCommand();
                var basketId = await _mediator.Send(command);
                
                _logger.LogInformation("BasketsController : CreateBasket - New basket created with ID: {BasketId}", basketId);
                return Ok(basketId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "BasketsController : CreateBasket - Failed to create basket");
                throw;
            }
        }
        
        /// <summary>
        /// Gets a basket by ID
        /// </summary>
        [HttpGet("{basketId}")]
        public async Task<ActionResult<BasketDto>> GetBasket(Guid basketId)
        {
            var basket = await _basketRepository.GetByIdAsync(basketId);
            if (basket == null)
                return NotFound();
            
            var basketDto = MapToDto(basket);
            return Ok(basketDto);
        }
        
        /// <summary>
        /// Adds an item to the basket
        /// </summary>
        [HttpPost("{basketId}/items")]
        public async Task<ActionResult> AddItem(Guid basketId, [FromBody] AddItemRequest request)
        {
            var unitPrice = new Money(request.UnitPrice);
            var command = new AddItemToBasketCommand(
                basketId,
                request.ProductId,
                request.ProductName,
                unitPrice,
                request.Quantity);
            
            await _mediator.Send(command);
            return Ok();
        }
        
        private BasketDto MapToDto(Entities.Basket basket)
        {
            return new BasketDto(
                basket.Id,
                basket.Items.Select(item => new BasketItemDto(
                    item.ProductId,
                    item.ProductName,
                    item.UnitPrice.Amount,
                    item.Quantity,
                    item.IsDiscounted
                )).ToList(),
                basket.SubTotal.Amount,
                0, // TotalWithVat - to be calculated
                0, // ShippingCost - to be calculated
                0, // AppliedDiscountAmount - to be calculated
                0, // FinalTotal - to be calculated
                basket.CreatedAt,
                basket.UpdatedAt
            );
        }
    }
    
    /// <summary>
    /// Request model for adding items to basket
    /// </summary>
    public class AddItemRequest
    {
        public Guid ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
    }
}
