namespace BuildingBlocks.Dtos
{
    public sealed record ProfessionalCalendarDetails(string ProfessionalId, Guid TenantId, string TimeZoneId);

    public sealed record ServiceBookingDetailsDto(Guid Id, Guid TenantId, string Name, decimal Price, int DurationMinutes, bool IsActive);
}
