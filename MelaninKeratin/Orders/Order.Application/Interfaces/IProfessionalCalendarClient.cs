namespace BuildingBlocks.Interface
{
    public sealed record ProfessionalCalendarDetails(string ProfessionalId, Guid TenantId, string TimeZoneId);

    public interface IProfessionalCalendarClient
    {
        Task<ProfessionalCalendarDetails?> GetProfessionalAsync(string professionalId, CancellationToken cancellationToken);
    }
}
