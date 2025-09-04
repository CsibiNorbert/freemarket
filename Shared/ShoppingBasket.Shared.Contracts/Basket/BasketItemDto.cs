namespace ShoppingBasket.Shared.Contracts.Basket
{
    /// <summary>
    /// DTO for basket item
    /// </summary>
    public record BasketItemDto(
        Guid ProductId,
        string ProductName,
        decimal UnitPrice,
        int Quantity,
        bool IsDiscounted)
    {
        public decimal TotalPrice => UnitPrice * Quantity;
    }
}
