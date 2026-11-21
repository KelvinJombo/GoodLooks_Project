using BuildingBlocks.Contracts.Catalog;
using Cart.Api.Data;
using MassTransit;

namespace Cart.Api.Consumer
{
    public sealed class ProductDeactivatedConsumer(ICartRepository repository, ILogger<ProductDeactivatedConsumer> logger)
    : IConsumer<ProductDeactivatedIntegrationEvent>
    {
        public async Task Consume(ConsumeContext<ProductDeactivatedIntegrationEvent> context)
        {
            var message = context.Message;

            var carts = await repository.GetCartsContainingProduct(message.ProductId, context.CancellationToken);

            if (carts.Count == 0)
            {
                logger.LogInformation(
                    "No carts contain product {ProductId}.",
                    message.ProductId);

                return;
            }

            foreach (var cart in carts)
            {
                var cartItems = cart.Items.Where(x => x.ProductId == message.ProductId);

                foreach (var item in cartItems)
                {
                    item.MarkUnavailable();
                }
            }

            await repository.StoreCarts(carts, context.CancellationToken);

            logger.LogInformation(
                "Marked product {ProductId} unavailable in {Count} carts.",
                message.ProductId,
                carts.Count);
        }
    }
}
