namespace BuildingBlocks.Contracts.Identity
{
    public sealed record TenantApprovedIntegrationEvent(
    Guid TenantId,
    string OwnerUserId,
    string TenantName,
    string Slug,
     long Version,
    DateTime ApprovedAtUtc);
}
