using BuildingBlocks.Contracts.Catalog;
using Catalog.Domain.Models.Response;

namespace Catalog.Application.Interfaces.IValidation
{
    public interface ICartProductValidationService
    {
        Task<ApiResponse<ValidateCartProductsResponse>> ValidateAsync(ValidateCartProductsRequest request, CancellationToken ct = default);
    }
}
