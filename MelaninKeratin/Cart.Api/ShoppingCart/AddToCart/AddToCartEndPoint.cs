
using Cart.Api.Models;
using Carter;
using MediatR;
using System.Security.Claims;

namespace Cart.Api.ShoppingCart.AddToCart;

public record AddToCartRequest(string ProductId, int Quantity);

public record AddToCartResponse(string UserName, int TotalItems, decimal TotalPrice, string Currency, IReadOnlyList<CartItem> Items);

public class AddToCartEndpoints : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/shopCart/items", async (AddToCartRequest request, HttpContext httpContext, ISender sender, CancellationToken ct) =>
        {
            // Use the authenticated user's subject identifier.
            var userName =
                httpContext.User.FindFirstValue("sub") ??
                httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(userName))
                return Results.Unauthorized();

            var command = new AddToCartCommand(userName, request.ProductId, request.Quantity);

            var result = await sender.Send(command, ct);

            var cart = result.Cart;

            var response = new AddToCartResponse(
                cart.UserName,
                cart.Items.Sum(x => x.Quantity),
                cart.TotalPrice,
                cart.Items.FirstOrDefault()?.Currency ?? "NGN",
                cart.Items);

            return Results.Ok(response);
        })
        .RequireAuthorization()
        .WithName("AddToCart")
        .Produces<AddToCartResponse>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .WithSummary("Add product to shopping cart")
        .WithDescription(
            "Validates a product against Catalog and adds it to the customer's cart.");
    }
}
