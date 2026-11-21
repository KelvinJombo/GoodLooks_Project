namespace Order.Application.Dtos
{
    public sealed record ServiceBookingDetailsDto(Guid Id, Guid TenantId, string Name, decimal Price, int DurationMinutes, bool IsActive);
}
