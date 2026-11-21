using Order.Application.Dtos;

namespace Order.Application.Interfaces
{
    public interface IBookingService
    {
        Task<BookingAvailabilityResponse> GetAvailabilityAsync(string professionalId, Guid serviceId, DateOnly date,
            string timeZoneId, CancellationToken cancellationToken);        

        Task<BookingResponse> CreateBookingAsync(string customerId, string professionalId, CreateBookingRequest request, CancellationToken cancellationToken);

        Task<BookingResponse?> GetBookingAsync(Guid bookingId, string customerId, CancellationToken cancellationToken);

    }
}
