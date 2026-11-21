using Carter;
using MediatR;
using System.Security.Claims;

namespace Cart.Api.ShoppingCart.CheckoutCart;

public class CheckoutCartEndpoints : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/shop-cart/checkout", async (ClaimsPrincipal user, ISender sender, CancellationToken cancellationToken) =>
        {
            var userName =
                user.FindFirst("sub")?.Value ??
                user.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrWhiteSpace(userName))
                return Results.Unauthorized();

            var result = await sender.Send(
                new CheckoutCartCommand(userName),
                cancellationToken);

            return Results.Ok(result);
        })
        .RequireAuthorization()
        .WithName("CheckoutCart")
        .WithSummary("Creates an order from the customer's cart.");
    }
}
