namespace BuildingBlocks.Contracts.Catalog
{
    public sealed record ProductUpdatedIntegrationEvent(
     string ProductId,
     string Name,
     decimal Price,
     string Currency,
     string? ImageUrl,
     DateTime UpdatedAtUtc);
}
