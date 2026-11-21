namespace BuildingBlocks.Contracts.Catalog
{
    public sealed record ProductDeactivatedIntegrationEvent(
    string ProductId,
    DateTime DeactivatedAtUtc);
}
