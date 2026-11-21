using Order.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Order.Application.Interfaces
{
    public interface IBookingRepository
    {
        Task<IReadOnlyCollection<ProfessionalWorkingHour>> GetWorkingHoursAsync( string professionalId, DayOfWeek dayOfWeek, CancellationToken cancellationToken);

        Task<IReadOnlyCollection<Booking>> GetBookingsForDateAsync(string professionalId, DateTime startUtc, DateTime endUtc, CancellationToken cancellationToken);

        Task<bool> HasOverlappingBookingAsync(string professionalId, DateTime startUtc, DateTime endUtc, DateTime nowUtc, CancellationToken cancellationToken);

        Task<Booking?> GetByIdAsync(Guid bookingId, CancellationToken cancellationToken);
        Task<bool> TryCreateBookingAsync(Booking booking, CancellationToken cancellationToken);

        Task AddAsync(Booking booking, CancellationToken cancellationToken);

        Task SaveChangesAsync(CancellationToken cancellationToken);

    }
}
