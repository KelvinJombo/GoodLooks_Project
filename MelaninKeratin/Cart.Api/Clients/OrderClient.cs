using BuildingBlocks.Contracts.Orders;

namespace Cart.Api.Clients
{
    public sealed class OrderClient(HttpClient httpClient) : IOrderClient
    {
        public async Task<CreateOrderResponse> CreateOrderAsync(CreateOrderRequest request, CancellationToken cancellationToken)
        {
            using var response = await httpClient.PostAsJsonAsync("/api/orders", request, cancellationToken);

            response.EnsureSuccessStatusCode();

            var result = await response.Content
                .ReadFromJsonAsync<CreateOrderResponse>(cancellationToken: cancellationToken);

            return result ?? throw new InvalidOperationException("Order.Api returned an empty response.");
        }
    }
}
