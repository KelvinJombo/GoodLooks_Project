namespace BuildingBlocks.Contracts.Identity
{
    public sealed record ProfessionalMembershipChangedIntegrationEvent(
    Guid TenantId,
    string ProfessionalUserId,
    string MembershipStatus,
    DateTime ChangedAtUtc);
}
