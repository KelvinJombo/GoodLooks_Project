using BuildingBlocks.Interface;
using Carter;
using Microsoft.AspNetCore.Mvc;
using Order.Application.Dtos;
using Order.Application.Interfaces;
using System.Security.Claims;

namespace Order.Api.EndPoints
{
    public sealed class BookingEndpoints : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api")
                .WithTags("Bookings");

            // Get available and unavailable appointment slots.
            group.MapGet(
                "/professionals/{professionalId}/availability",
                async (
                    string professionalId,
                    [FromQuery] Guid serviceId,
                    [FromQuery] DateOnly date,
                    IBookingService bookingService,
                    IProfessionalCalendarClient professionalClient,
                    CancellationToken cancellationToken) =>
                {
                    var professional =
                        await professionalClient.GetProfessionalAsync(
                            professionalId,
                            cancellationToken);

                    if (professional is null)
                        return Results.NotFound(
                            new { message = "Professional not found." });

                    var result = await bookingService.GetAvailabilityAsync(
                        professionalId,
                        serviceId,
                        date,
                        professional.TimeZoneId,
                        cancellationToken);

                    return Results.Ok(result);
                })
                .AllowAnonymous();

            // Create a booking/reservation.
            group.MapPost(
                "/professionals/{professionalId}/bookings",
                async (
                    string professionalId,
                    CreateBookingRequest request,
                    ClaimsPrincipal user,
                    IBookingService bookingService,
                    IProfessionalCalendarClient professionalClient,
                    CancellationToken cancellationToken) =>
                {
                    var customerId =
                        user.FindFirstValue(ClaimTypes.NameIdentifier)
                        ?? user.FindFirstValue("sub");

                    if (string.IsNullOrWhiteSpace(customerId))
                        return Results.Unauthorized();

                    var professional =
                        await professionalClient.GetProfessionalAsync(
                            professionalId,
                            cancellationToken);

                    if (professional is null)
                        return Results.NotFound(
                            new { message = "Professional not found." });

                    try
                    {
                        var result = await bookingService.CreateBookingAsync(
                            customerId,
                            professionalId,
                            request,                            
                            cancellationToken);

                        return Results.Created(
                            $"/api/bookings/{result.Id}",
                            result);
                    }
                    catch (KeyNotFoundException ex)
                    {
                        return Results.NotFound(
                            new { message = ex.Message });
                    }
                    catch (InvalidOperationException ex)
                    {
                        return Results.Conflict(
                            new { message = ex.Message });
                    }
                })
                .RequireAuthorization();

            // Retrieve an individual booking.
            group.MapGet(
                "/bookings/{bookingId:guid}",
                async (
                    Guid bookingId,
                    ClaimsPrincipal user,
                    IBookingService bookingService,
                    CancellationToken cancellationToken) =>
                {
                    var customerId =
                        user.FindFirstValue(ClaimTypes.NameIdentifier)
                        ?? user.FindFirstValue("sub");

                    if (string.IsNullOrWhiteSpace(customerId))
                        return Results.Unauthorized();

                    var booking = await bookingService.GetBookingAsync(
                        bookingId,
                        customerId,
                        cancellationToken);

                    return booking is null
                        ? Results.NotFound()
                        : Results.Ok(booking);
                })
                .RequireAuthorization();
        }
    }
}
