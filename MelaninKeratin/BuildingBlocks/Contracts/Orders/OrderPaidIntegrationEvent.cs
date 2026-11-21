public sealed record OrderPaidIntegrationEvent(Guid OrderId, string CustomerId, IReadOnlyCollection<PaidOrderItem> Items);

public sealed record PaidOrderItem(string ProductId, int Quantity);