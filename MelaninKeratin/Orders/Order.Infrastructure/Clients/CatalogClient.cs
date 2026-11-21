using System.Net.Http.Json;
using BuildingBlocks.Contracts.Catalog;
using Order.Application.Interfaces;

namespace Order.Infrastructure.Clients;

public sealed class CatalogClient(HttpClient httpClient) : ICatalogClient
{
    public async Task<ValidateCartProductsResponse> ValidateProductsAsync(ValidateCartProductsRequest request, CancellationToken cancellationToken)
    {
        using var response = await httpClient.PostAsJsonAsync("/api/cart-products/validate", request, cancellationToken);

        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<ValidateCartProductsResponse>(cancellationToken: cancellationToken);

        return result ?? throw new InvalidOperationException("Catalog.Api returned an empty validation response.");
    }
}
