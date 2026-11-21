using BuildingBlocks.Contracts.Orders;
using Carter;
using Microsoft.AspNetCore.Mvc;
using Order.Application.Interfaces;
using System.Security.Claims;

namespace Order.Api.EndPoints
{
    public sealed class OrderEndpoints : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/orders").WithTags("Orders").RequireAuthorization();

            // Get a specific order
            group.MapGet("/{orderId}", async (string orderId, IOrderService orderService, ClaimsPrincipal user, CancellationToken cancellationToken) =>
            {
                var customerId = user.FindFirstValue(ClaimTypes.NameIdentifier) ?? user.FindFirstValue("sub");

                if (string.IsNullOrWhiteSpace(customerId))
                    return Results.Unauthorized();

                var order = await orderService.GetOrderAsync(orderId, customerId, cancellationToken);

                return order is null ? Results.NotFound() : Results.Ok(order);
            })
            .WithName("GetOrder")
            .WithSummary("Gets an individual customer order");


            // Get all orders belonging to the authenticated customer
            group.MapGet("/my-orders", async (IOrderService orderService, ClaimsPrincipal user, CancellationToken cancellationToken) =>
            {
                var customerId =
                    user.FindFirstValue(ClaimTypes.NameIdentifier)
                    ?? user.FindFirstValue("sub");

                if (string.IsNullOrWhiteSpace(customerId))
                    return Results.Unauthorized();

                var orders = await orderService.GetCustomerOrdersAsync(
                    customerId,
                    cancellationToken);

                return Results.Ok(orders);
            })
            .WithName("GetMyOrders")
            .WithSummary("Gets all orders belonging to the authenticated customer");

                        

            group.MapPost("/", async ([FromBody] CreateOrderRequest request, ClaimsPrincipal user, IOrderService orderService, CancellationToken cancellationToken) =>
            {
                var customerId =
                    user.FindFirst("sub")?.Value ??
                    user.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                var customerEmail =
                    user.FindFirst("email")?.Value ??
                    user.FindFirst(ClaimTypes.Email)?.Value;

                if (string.IsNullOrWhiteSpace(customerId))
                    return Results.Unauthorized();

                if (string.IsNullOrWhiteSpace(customerEmail))
                    return Results.Problem(
                        title: "Email claim missing",
                        detail: "Your authenticated account does not contain an email claim.",
                        statusCode: StatusCodes.Status400BadRequest);

                var result = await orderService.CreateOrderAsync(request, customerId, customerEmail, cancellationToken);

                return Results.Created(
                    $"/api/orders/{result.OrderId}",
                    result);
            })
            .WithName("CreateOrder")
            .WithSummary("Creates an order and initializes payment.")
            .Produces<CreateOrderResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status401Unauthorized);
        }

    }
            
    
}
