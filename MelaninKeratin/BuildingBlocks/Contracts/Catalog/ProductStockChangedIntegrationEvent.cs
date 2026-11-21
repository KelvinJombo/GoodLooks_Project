namespace BuildingBlocks.Contracts.Catalog
{
    public sealed record ProductStockChangedIntegrationEvent(
    string ProductId,
    int AvailableQuantity,
    DateTime ChangedAtUtc);
}
