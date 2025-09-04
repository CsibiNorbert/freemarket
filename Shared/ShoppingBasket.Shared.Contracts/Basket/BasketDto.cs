namespace ShoppingBasket.Shared.Contracts.Basket
{
    /// <summary>
    /// DTO for basket
    /// </summary>
    public record BasketDto(
        Guid Id,
        List<BasketItemDto> Items,
        decimal SubTotal,
        decimal TotalWithVat,
        decimal ShippingCost,
        decimal AppliedDiscountAmount,
        decimal FinalTotal,
        DateTime CreatedAt,
        DateTime UpdatedAt);
}
