namespace BuildingBlocks.Contracts.Orders;

public sealed record CreateOrderResponse(string OrderId, string PaymentReference, string? AuthorizationUrl);