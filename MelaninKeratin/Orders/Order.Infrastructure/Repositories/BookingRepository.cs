using Microsoft.EntityFrameworkCore;
using Order.Application.Interfaces;
using Order.Domain.Entities;
using Order.Domain.Enums;
using Order.Infrastructure.Data;
using System.Data;

namespace Order.Infrastructure.Repositories
{
    public sealed class BookingRepository(OrderDbContext context) : IBookingRepository
    {
        public async Task<IReadOnlyCollection<ProfessionalWorkingHour>> GetWorkingHoursAsync(string professionalId,
                DayOfWeek dayOfWeek, CancellationToken cancellationToken)
        {
            return await context.ProfessionalWorkingHours
                .AsNoTracking()
                .Where(x =>
                    x.ProfessionalId == professionalId &&
                    x.DayOfWeek == dayOfWeek &&
                    x.IsAvailable)
                .ToListAsync(cancellationToken);
        }

        public async Task<IReadOnlyCollection<Booking>> GetBookingsForDateAsync(string professionalId, DateTime startUtc,
                DateTime endUtc, CancellationToken cancellationToken)
        {
            var nowUtc = DateTime.UtcNow;

            return await context.Bookings
                .AsNoTracking()
                .Where(x =>
                    x.ProfessionalId == professionalId &&
                    x.StartTimeUtc < endUtc &&
                    x.EndTimeUtc > startUtc &&
                    (
                        x.Status == BookingStatus.Confirmed ||
                        (
                            x.Status == BookingStatus.PendingPayment &&
                            x.ReservationExpiresAtUtc > nowUtc
                        )
                    ))
                .ToListAsync(cancellationToken);
        }

        public async Task<bool> HasOverlappingBookingAsync(string professionalId, DateTime startUtc, DateTime endUtc,
            DateTime nowUtc, CancellationToken cancellationToken)
        {
            return await context.Bookings.AnyAsync(
                x =>
                    x.ProfessionalId == professionalId &&
                    x.StartTimeUtc < endUtc &&
                    x.EndTimeUtc > startUtc &&
                    (
                        x.Status == BookingStatus.Confirmed ||
                        (
                            x.Status == BookingStatus.PendingPayment &&
                            x.ReservationExpiresAtUtc > nowUtc
                        )
                    ),
                cancellationToken);
        }

        public async Task<Booking?> GetByIdAsync(Guid bookingId, CancellationToken cancellationToken)
        {
            return await context.Bookings
                .FirstOrDefaultAsync(
                    x => x.Id == bookingId,
                    cancellationToken);
        }

        public async Task AddAsync(Booking booking, CancellationToken cancellationToken)
        {
            await context.Bookings.AddAsync(
                booking,
                cancellationToken);
        }

        public async Task SaveChangesAsync(CancellationToken cancellationToken)
        {
            await context.SaveChangesAsync(cancellationToken);
        }


        public async Task<bool> TryCreateBookingAsync(Booking booking, CancellationToken cancellationToken)
        {
            await using var transaction = await context.Database.BeginTransactionAsync(IsolationLevel.Serializable,
                    cancellationToken);

            var nowUtc = DateTime.UtcNow;

            var hasOverlap = await context.Bookings.AnyAsync(
                x =>
                    x.ProfessionalId == booking.ProfessionalId &&
                    x.StartTimeUtc < booking.EndTimeUtc &&
                    x.EndTimeUtc > booking.StartTimeUtc &&
                    (
                        x.Status == BookingStatus.Confirmed ||
                        (
                            x.Status == BookingStatus.PendingPayment &&
                            x.ReservationExpiresAtUtc > nowUtc
                        )
                    ),
                cancellationToken);

            if (hasOverlap)
            {
                await transaction.RollbackAsync(cancellationToken);
                return false;
            }

            await context.Bookings.AddAsync(
                booking,
                cancellationToken);

            await context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            return true;
        }



    }
}
