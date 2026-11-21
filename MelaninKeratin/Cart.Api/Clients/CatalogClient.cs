using BuildingBlocks.Contracts.Catalog;

namespace Cart.Api.Clients
{
    public sealed class CatalogClient(HttpClient httpClient) : ICatalogClient
    {
        public async Task<ValidateCartProductsResponse> ValidateProductsAsync(ValidateCartProductsRequest request,
            CancellationToken ct)
        {
            using var response = await httpClient.PostAsJsonAsync("/api/cart-products/validate", request, ct);

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<ValidateCartProductsResponse>(cancellationToken: ct);

            return result ?? throw new InvalidOperationException("Catalog.Api returned an empty product validation response.");
        }
    }
}
