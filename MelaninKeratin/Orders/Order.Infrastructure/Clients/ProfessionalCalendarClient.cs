using BuildingBlocks.Interface;
using System.Net;
using System.Net.Http.Json;

namespace Order.Infrastructure.Clients
{
    public sealed class ProfessionalCalendarClient(HttpClient httpClient) : IProfessionalCalendarClient
    {
        public async Task<ProfessionalCalendarDetails?> GetProfessionalAsync(string professionalId, CancellationToken cancellationToken)
        {
            var response = await httpClient.GetAsync($"/api/professionals/{Uri.EscapeDataString(professionalId)}/calendar-details",
                cancellationToken);

            if (response.StatusCode == HttpStatusCode.NotFound)
                return null;

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<ProfessionalCalendarDetails>(cancellationToken: cancellationToken);
        }
    }
}
