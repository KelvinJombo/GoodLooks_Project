
using BuildingBlocks.Contracts.Catalog;
using Cart.Api.Clients;
using Cart.Api.Models;
using Cart.Api.ShoppingCart.SaveCart;
using Carter;
using Mapster;
using MediatR;

namespace Cart.Api.ShoppingCart.SaveCart;

public record SaveCartRequest(ShopCart Cart);

public record SaveCartResponse(string UserName);

public class SaveCartEndpoints(ICatalogClient catalogClient) : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/shopCart", async (SaveCartRequest request, ISender sender, CancellationToken ct) =>
        {
            if (request.Cart is null || request.Cart.Items.Count == 0)
            {
                return Results.BadRequest(
                    "Your shopping cart cannot be empty.");
            }

            // Build validation requests for all products in the cart.
            // Group duplicate product IDs so their quantities are combined.
            var cartProducts = request.Cart.Items.GroupBy(x => x.ProductId)
                .Select(group => new CartProductRequest(group.Key, group.Sum(x => x.Quantity))).ToList();

            var validation = await catalogClient.ValidateProductsAsync(new ValidateCartProductsRequest(cartProducts), ct);

            // Match Catalog's validated products with the cart items.
            var validatedProducts = validation.Items.ToDictionary(x => x.ProductId);

            foreach (var item in request.Cart.Items)
            {
                if (!validatedProducts.TryGetValue(
                    item.ProductId, out var product))
                {
                    return Results.BadRequest(
                        $"Product '{item.ProductId}' could not be validated.");
                }

                if (!product.IsActive)
                {
                    return Results.BadRequest(
                        $"Product '{product.Name}' is no longer available.");
                }

                var requestedQuantity = request.Cart.Items
                    .Where(x => x.ProductId == item.ProductId)
                    .Sum(x => x.Quantity);

                if (requestedQuantity > product.AvailableQuantity)
                {
                    return Results.BadRequest(
                        $"Insufficient stock for '{product.Name}'. " +
                        $"Available quantity: {product.AvailableQuantity}.");
                }

                // Refresh the cart's product snapshot using Catalog's
                // authoritative product information.
                item.UpdateProductSnapshot(
                    product.Name,
                    product.UnitPrice,
                    product.Currency,
                    product.ImageUrl);

                item.UpdateAvailability(product.AvailableQuantity);

                if (product.IsActive)
                {
                    item.MarkAvailable();
                }
                else
                {
                    item.MarkUnavailable();
                }
            }

            var command = request.Adapt<SaveCartCommand>();

            var result = await sender.Send(command, ct);

            var response = result.Adapt<SaveCartResponse>();

            return Results.Created(
                $"/shopCart/{response.UserName}",
                response);
        })
        .WithName("SaveShoppingCart")
        .Produces<SaveCartResponse>(StatusCodes.Status201Created)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .WithSummary("Saving Cart Content")
        .WithDescription("Validates products against Catalog before saving the shopping cart.");
    }
}
