using BuildingBlocks.Contracts.Catalog;

namespace Order.Application.Interfaces;

public interface ICatalogClient
{
    Task<ValidateCartProductsResponse> ValidateProductsAsync(ValidateCartProductsRequest request, CancellationToken cancellationToken);
}