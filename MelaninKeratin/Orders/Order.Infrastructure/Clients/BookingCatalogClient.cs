using Order.Application.Dtos;
using Order.Application.Interfaces;
using System.Net;
using System.Net.Http.Json;

namespace Order.Infrastructure.Clients
{
    public sealed class BookingCatalogClient(HttpClient httpClient) : IBookingCatalogClient
    {
        public async Task<ServiceBookingDetailsDto?> GetServiceAsync(Guid serviceId, CancellationToken cancellationToken)
        {
            var response = await httpClient.GetAsync($"/api/services/{serviceId}/booking-details", cancellationToken);

            if (response.StatusCode == HttpStatusCode.NotFound)
                return null;

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<ServiceBookingDetailsDto>(cancellationToken: cancellationToken);
        }
    }
}
