namespace ShoppingBasket.Shared.Contracts.Discount
{
    /// <summary>
    /// DTO for discount code
    /// </summary>
    public record DiscountCodeDto(
        Guid Id,
        string Code,
        decimal PercentageDiscount,
        decimal? FixedDiscount,
        bool IsActive,
        DateTime? ExpiryDate,
        DateTime CreatedAt);
}
