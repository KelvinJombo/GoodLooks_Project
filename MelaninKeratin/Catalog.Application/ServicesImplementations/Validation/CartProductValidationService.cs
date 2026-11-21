using BuildingBlocks.Contracts.Catalog;
using Catalog.Application.Interfaces.IGenericRepository;
using Catalog.Application.Interfaces.IValidation;
using Catalog.Domain.Models.Entities;
using Catalog.Domain.Models.Response;
using Microsoft.AspNetCore.Http;

namespace Catalog.Application.ServicesImplementations.Validation
{
    public sealed class CartProductValidationService
    : ICartProductValidationService
    {
        private readonly IGenericRepository<Product> _repository;

        private const string DefaultCurrency = "NGN";

        public CartProductValidationService(
            IGenericRepository<Product> repository)
        {
            _repository = repository;
        }

        public async Task<ApiResponse<ValidateCartProductsResponse>> ValidateAsync(ValidateCartProductsRequest request, CancellationToken ct = default)
        {
            if (request?.Items == null || request.Items.Count == 0)
            {
                return ApiResponse<ValidateCartProductsResponse>.Failed(
                    "The cart is empty.",
                    StatusCodes.Status400BadRequest,
                    new List<string>());
            }

            if (request.Items.Any(x =>
                    string.IsNullOrWhiteSpace(x.ProductId) ||
                    x.Quantity <= 0))
            {
                return ApiResponse<ValidateCartProductsResponse>.Failed(
                    "Every cart item must have a valid ProductId and a quantity greater than zero.",
                    StatusCodes.Status400BadRequest,
                    new List<string>());
            }

            // Aggregate duplicate product IDs.
            var requestedItems = request.Items
                .GroupBy(x => x.ProductId, StringComparer.Ordinal)
                .Select(group => new CartProductRequest(
                    group.Key,
                    group.Sum(x => x.Quantity)))
                .ToList();

            var productIds = requestedItems
                .Select(x => x.ProductId)
                .ToList();

            var products = await _repository.FindAsync(
                x => productIds.Contains(x.Id));

            if (products.Count != productIds.Count)
            {
                var productMap = products.ToDictionary(x => x.Id, StringComparer.Ordinal);

                var missing = productIds.Where(id => !productMap.ContainsKey(id)).ToList();
                if (missing.Count > 0)
                {
                    return ApiResponse<ValidateCartProductsResponse>.Failed(
                        $"The following products could not be found: {string.Join(", ", missing)}.",
                        StatusCodes.Status404NotFound,
                        missing);
                }
            }

            var validatedProducts = new List<ValidatedCartProduct>();

            foreach (var item in requestedItems)
            {
                var product = products.First(
                    x => x.Id == item.ProductId);

                if (!product.IsActive)
                {
                    return ApiResponse<ValidateCartProductsResponse>.Failed(
                        $"Product '{product.Name}' is unavailable.",
                        StatusCodes.Status400BadRequest,
                        new List<string>());
                }

                if (item.Quantity > product.StockQuantity)
                {
                    return ApiResponse<ValidateCartProductsResponse>.Failed(
                        $"Insufficient stock for '{product.Name}'. " +
                        $"Available quantity: {product.StockQuantity}.",
                        StatusCodes.Status400BadRequest,
                        new List<string>());
                }

                var mainPhoto = product.Photos?
                    .FirstOrDefault(x => x.IsMainPhoto)
                    ?? product.Photos?.FirstOrDefault();

                validatedProducts.Add(
                    new ValidatedCartProduct(
                        product.Id,
                        product.Name,
                        product.Price,
                        DefaultCurrency,
                        product.StockQuantity,
                        product.IsActive,
                        mainPhoto?.Url));
            }

            var response = new ValidateCartProductsResponse(
                validatedProducts);

            return ApiResponse<ValidateCartProductsResponse>.Success(
                response,
                "Cart products validated successfully.",
                StatusCodes.Status200OK);
        }
    }
}
