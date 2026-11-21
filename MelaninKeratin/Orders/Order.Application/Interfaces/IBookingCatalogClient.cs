using Order.Application.Dtos;

namespace Order.Application.Interfaces
{
    public interface IBookingCatalogClient
    {
        Task<ServiceBookingDetailsDto?> GetServiceAsync(Guid serviceId, CancellationToken cancellationToken);
    }
}
