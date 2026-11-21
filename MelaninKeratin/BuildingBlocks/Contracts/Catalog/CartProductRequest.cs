namespace BuildingBlocks.Contracts.Catalog
{
    public sealed record CartProductRequest(string ProductId, int Quantity);

    public sealed record ValidateCartProductsRequest(IReadOnlyList<CartProductRequest> Items);

    public sealed record ValidatedCartProduct(string ProductId, string Name, decimal UnitPrice,string Currency,
        int AvailableQuantity, bool IsActive, string? ImageUrl);

    public sealed record ValidateCartProductsResponse(IReadOnlyList<ValidatedCartProduct> Items);
}
