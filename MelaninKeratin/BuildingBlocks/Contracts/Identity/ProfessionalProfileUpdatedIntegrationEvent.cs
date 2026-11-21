namespace BuildingBlocks.Contracts.Identity
{
    public sealed record ProfessionalProfileUpdatedIntegrationEvent(
     string ProfessionalUserId,
     string FirstName,
     string LastName,
     string ProfessionalTitle,
     string? Biography,
     string? ProfilePhotoUrl,
     DateTime UpdatedAtUtc);
}
