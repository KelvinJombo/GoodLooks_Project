using System.Security.Claims;
using Carter;
using MediatR;

namespace Cart.Api.ShoppingCart.RemoveFromCart;

public record RemoveFromCartRequest(string ProductId);

public record RemoveFromCartResponse(string UserName, int TotalItems, decimal TotalPrice);

public class RemoveFromCartEndpoints : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapDelete("/shopCart/items/{productId}", async (string productId, HttpContext httpContext, ISender sender, CancellationToken ct) =>
        {
            var userName =
                httpContext.User.FindFirstValue("sub") ??
                httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(userName))
                return Results.Unauthorized();

            var command = new RemoveFromCartCommand(
                userName,
                productId);

            var result = await sender.Send(command, ct);

            var cart = result.Cart;

            var response = new RemoveFromCartResponse(
                cart.UserName,
                cart.Items.Sum(x => x.Quantity),
                cart.TotalPrice);

            return Results.Ok(response);
        })
        .RequireAuthorization()
        .WithName("RemoveFromCart")
        .Produces<RemoveFromCartResponse>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .WithSummary("Remove product from shopping cart")
        .WithDescription("Removes a selected product from the authenticated customer's cart.");
    }
}
