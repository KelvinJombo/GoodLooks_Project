using System.Net.Http.Json;
using BuildingBlocks.Contracts.Payments;
using Order.Application.Interfaces;

namespace Order.Infrastructure.Clients;

public sealed class PaymentClient(HttpClient httpClient) : IPaymentClient
{
    public async Task<InitializePaymentResponse> InitializeAsync(InitializePaymentRequest request, CancellationToken cancellationToken)
    {
        using var response = await httpClient.PostAsJsonAsync("/api/payments/initialize", request, cancellationToken);

        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<InitializePaymentResponse>(cancellationToken: cancellationToken);

        return result ?? throw new InvalidOperationException("Payment.Api returned an empty payment initialization response.");
    }
}
