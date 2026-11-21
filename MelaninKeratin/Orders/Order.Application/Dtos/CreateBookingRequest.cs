using Order.Domain.Enums;

namespace Order.Application.Dtos
{
    public sealed record CreateBookingRequest( Guid ServiceId, DateTime StartTimeUtc);


    public sealed record BookingResponse(Guid Id, string CustomerId, string ProfessionalId, Guid TenantId, Guid ServiceId,
    string ServiceName, decimal ServicePrice, int DurationMinutes, DateTime StartTimeUtc, DateTime EndTimeUtc,
    BookingStatus Status, string? PaymentReference, DateTime? ReservationExpiresAtUtc, DateTime CreatedAtUtc);


    public sealed record BookingSlotResponse(DateTime StartTimeUtc, DateTime EndTimeUtc, bool IsAvailable);

    public sealed record BookingAvailabilityResponse( string ProfessionalId, Guid ServiceId, DateOnly Date,
        IReadOnlyCollection<BookingSlotResponse> Slots);


    

}
