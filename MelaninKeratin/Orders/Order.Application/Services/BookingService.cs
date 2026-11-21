using BuildingBlocks.Interface;
using Order.Application.Dtos;
using Order.Application.Interfaces;
using Order.Domain.Entities;

namespace Order.Application.Services
{
    public sealed class BookingService(IBookingRepository bookingRepository, IBookingCatalogClient catalogClient, IProfessionalCalendarClient professionalClient) : IBookingService
    {
        public async Task<BookingAvailabilityResponse> GetAvailabilityAsync(string professionalId, Guid serviceId,
            DateOnly date, string timeZoneId, CancellationToken cancellationToken)
        {
            var service = await catalogClient.GetServiceAsync(serviceId, cancellationToken);

            if (service is null || !service.IsActive)
                throw new KeyNotFoundException(
                    "The selected service is unavailable.");

            var timeZone = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);

            var localStart = date.ToDateTime(
                TimeOnly.MinValue,
                DateTimeKind.Unspecified);

            var localEnd = localStart.AddDays(1);

            var startUtc = TimeZoneInfo.ConvertTimeToUtc(
                localStart, timeZone);

            var endUtc = TimeZoneInfo.ConvertTimeToUtc(
                localEnd, timeZone);

            var workingHours = await bookingRepository.GetWorkingHoursAsync(
                professionalId,
                date.DayOfWeek,
                cancellationToken);

            var existingBookings =
                await bookingRepository.GetBookingsForDateAsync(
                    professionalId,
                    startUtc,
                    endUtc,
                    cancellationToken);

            var slots = new List<BookingSlotResponse>();

            // Generate possible appointment slots.
            foreach (var workingHour in workingHours)
            {
                var slotStart = workingHour.StartTime;

                while (slotStart.AddMinutes(service.DurationMinutes)
                       <= workingHour.EndTime)
                {
                    var slotEnd = slotStart.AddMinutes(
                        service.DurationMinutes);

                    var localSlotStart = date.ToDateTime(
                        slotStart,
                        DateTimeKind.Unspecified);

                    var localSlotEnd = date.ToDateTime(
                        slotEnd,
                        DateTimeKind.Unspecified);

                    var utcSlotStart = TimeZoneInfo.ConvertTimeToUtc(
                        localSlotStart,
                        timeZone);

                    var utcSlotEnd = TimeZoneInfo.ConvertTimeToUtc(
                        localSlotEnd,
                        timeZone);

                    var isAlreadyBooked = existingBookings.Any(booking =>
                        booking.StartTimeUtc < utcSlotEnd &&
                        booking.EndTimeUtc > utcSlotStart);

                    // Don't offer appointment times in the past.
                    var isInFuture = utcSlotStart > DateTime.UtcNow;

                    slots.Add(new BookingSlotResponse(
                        utcSlotStart,
                        utcSlotEnd,
                        !isAlreadyBooked && isInFuture));

                    // Move to the next appointment slot.
                    slotStart = slotEnd;
                }
            }

            return new BookingAvailabilityResponse(
                professionalId,
                serviceId,
                date,
                slots);
        }

        public async Task<BookingResponse> CreateBookingAsync(string customerId, string professionalId, CreateBookingRequest request, CancellationToken cancellationToken)
        {
            // 1. Retrieve the professional's trusted details.
            var professional = await professionalClient.GetProfessionalAsync(
                professionalId,
                cancellationToken);

            if (professional is null)
                throw new KeyNotFoundException(
                    "The selected professional was not found.");

            // 2. Retrieve the selected service from Catalog.Api.
            var service = await catalogClient.GetServiceAsync(
                request.ServiceId,
                cancellationToken);

            if (service is null || !service.IsActive)
                throw new KeyNotFoundException(
                    "The selected service is unavailable.");

            // 3. Ensure the service belongs to the professional's tenant.
            if (service.TenantId != professional.TenantId)
                throw new InvalidOperationException(
                    "The selected service does not belong to this professional.");

            // 4. Validate and convert the requested appointment time.
            // The request must contain a genuine UTC timestamp.
            if (request.StartTimeUtc.Kind != DateTimeKind.Utc)
                throw new ArgumentException(
                    "The appointment start time must be supplied in UTC.");

            var startUtc = request.StartTimeUtc;
            var nowUtc = DateTime.UtcNow;

            if (startUtc <= nowUtc)
                throw new InvalidOperationException(
                    "You cannot book an appointment in the past.");

            var endUtc = startUtc.AddMinutes(service.DurationMinutes);

            // 5. Retrieve the professional's timezone.
            var timeZone = TimeZoneInfo.FindSystemTimeZoneById(
                professional.TimeZoneId);

            var localStart = TimeZoneInfo.ConvertTimeFromUtc(
                startUtc, timeZone);

            var localEnd = TimeZoneInfo.ConvertTimeFromUtc(
                endUtc, timeZone);

            // 6. Validate the appointment against working hours.
            var workingHours = await bookingRepository.GetWorkingHoursAsync(
                professionalId,
                localStart.DayOfWeek,
                cancellationToken);

            var isWithinWorkingHours = workingHours.Any(x =>
                x.IsAvailable &&
                TimeOnly.FromDateTime(localStart) >= x.StartTime &&
                TimeOnly.FromDateTime(localEnd) <= x.EndTime);

            if (!isWithinWorkingHours)
                throw new InvalidOperationException(
                    "The professional is not available during this time.");

            // 7. Generate a payment reference.
            var paymentReference = Guid.NewGuid().ToString("N");

            // 8. Create the Booking aggregate.
            // TenantId comes from the professional's trusted profile.
            var booking = new Booking(
                customerId,
                professionalId,
                professional.TenantId,
                service.Id,
                service.Name,
                service.Price,
                service.DurationMinutes,
                startUtc,
                nowUtc,
                paymentReference);

            // 9. Atomically check for overlapping bookings and save.
            var created = await bookingRepository.TryCreateBookingAsync(
                booking,
                cancellationToken);

            if (!created)
                throw new InvalidOperationException(
                    "This appointment slot has just been booked. Please select another time.");

            // 10. Return the booking response.
            return new BookingResponse(
                booking.Id,
                booking.CustomerId,
                booking.ProfessionalId,
                booking.TenantId,
                booking.ServiceId,
                booking.ServiceName,
                booking.ServicePrice,
                booking.DurationMinutes,
                booking.StartTimeUtc,
                booking.EndTimeUtc,
                booking.Status,
                booking.PaymentReference,
                booking.ReservationExpiresAtUtc,
                booking.CreatedAtUtc);
        }


        public async Task<BookingResponse?> GetBookingAsync(Guid bookingId, string customerId, CancellationToken cancellationToken)
        {
            var booking = await bookingRepository.GetByIdAsync(bookingId, cancellationToken);

            if (booking is null || booking.CustomerId != customerId)
                return null;

            return new BookingResponse(
                booking.Id,
                booking.CustomerId,
                booking.ProfessionalId,
                booking.TenantId,
                booking.ServiceId,
                booking.ServiceName,
                booking.ServicePrice,
                booking.DurationMinutes,
                booking.StartTimeUtc,
                booking.EndTimeUtc,
                booking.Status,
                booking.PaymentReference,
                booking.ReservationExpiresAtUtc,
                booking.CreatedAtUtc);
        }


    }
}
