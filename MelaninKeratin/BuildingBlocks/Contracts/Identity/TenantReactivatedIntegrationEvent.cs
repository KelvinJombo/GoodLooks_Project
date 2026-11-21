namespace BuildingBlocks.Contracts.Identity
{
    public sealed record TenantReactivatedIntegrationEvent(
     Guid TenantId,
      long Version,
     DateTime ReactivatedAtUtc);
}
