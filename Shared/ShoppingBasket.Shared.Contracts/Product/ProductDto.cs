namespace ShoppingBasket.Shared.Contracts.Product
{
    /// <summary>
    /// DTO for product
    /// </summary>
    public record ProductDto(
        Guid Id,
        string Name,
        string Description,
        decimal Price,
        string Currency,
        bool IsActive,
        DateTime CreatedAt,
        DateTime UpdatedAt);
}
