namespace Catalog.Application.Dtos.Service
{
    public sealed record ServiceBookingDetailsDto(string Id, Guid TenantId, string Name, decimal Price, int DurationMinutes, bool IsActive);
}
