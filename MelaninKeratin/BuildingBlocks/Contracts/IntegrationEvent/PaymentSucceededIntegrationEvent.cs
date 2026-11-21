namespace BuildingBlocks.Contracts.IntegrationEvent
{
    public sealed record PaymentSucceededIntegrationEvent(
        string PaymentId,
    string TargetId,
    string TargetType,
    string CustomerId,
    string Reference,
    decimal Amount,
    string Currency,
    string OrderId,
    string PaymentReference);
}
