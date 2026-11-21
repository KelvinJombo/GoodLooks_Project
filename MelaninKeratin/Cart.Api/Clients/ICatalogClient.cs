using BuildingBlocks.Contracts.Catalog;

namespace Cart.Api.Clients
{
    public interface ICatalogClient
    {
        Task<ValidateCartProductsResponse> ValidateProductsAsync(ValidateCartProductsRequest request, CancellationToken ct);
    }
}
