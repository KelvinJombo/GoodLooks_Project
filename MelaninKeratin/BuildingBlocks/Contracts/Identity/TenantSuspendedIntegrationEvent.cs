namespace BuildingBlocks.Contracts.Identity
{
    public sealed record TenantSuspendedIntegrationEvent(
    Guid TenantId,
    string Reason,
    long Version,
    DateTime SuspendedAtUtc);
}
