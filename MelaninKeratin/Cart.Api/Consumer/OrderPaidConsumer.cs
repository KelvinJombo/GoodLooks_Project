using Cart.Api.Data;
using MassTransit;

namespace Cart.Api.Consumer;

public sealed class OrderPaidConsumer(ICartRepository repository, ILogger<OrderPaidConsumer> logger)
    : IConsumer<OrderPaidIntegrationEvent>
{
    public async Task Consume(ConsumeContext<OrderPaidIntegrationEvent> context)
    {
        var message = context.Message;

        await repository.RemovePurchasedItems(message.CustomerId, message.OrderId, message.Items, context.CancellationToken);

        logger.LogInformation("Updated cart for customer {CustomerId} after successful order {OrderId}.",
            message.CustomerId,
            message.OrderId);
    }
}