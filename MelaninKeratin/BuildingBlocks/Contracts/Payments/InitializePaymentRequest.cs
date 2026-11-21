namespace BuildingBlocks.Contracts.Payments;

//public sealed record InitializePaymentRequest(Guid OrderId, string CustomerId, string CustomerEmail, decimal Amount,
//    string Currency, string CallbackUrl);

public sealed record InitializePaymentRequest(string OrderId);
public sealed record InitializePaymentResponse(string Reference, string AuthorizationUrl);