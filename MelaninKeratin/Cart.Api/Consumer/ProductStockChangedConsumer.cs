using BuildingBlocks.Contracts.Catalog;
using Cart.Api.Data;
using MassTransit;
namespace Cart.Api.Consumer
{


    public sealed class ProductStockChangedConsumer(ICartRepository repository, ILogger<ProductStockChangedConsumer> logger)
    : IConsumer<ProductStockChangedIntegrationEvent>
    {
        public async Task Consume(ConsumeContext<ProductStockChangedIntegrationEvent> context)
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
                var cartItems = cart.Items.Where(
                    x => x.ProductId == message.ProductId);

                foreach (var item in cartItems)
                {
                    item.UpdateAvailability(message.AvailableQuantity);
                }
            }

            await repository.StoreCarts(carts, context.CancellationToken);

            logger.LogInformation("Updated stock information for product {ProductId} in {Count} carts. Available quantity: {Quantity}.",
                message.ProductId,
                carts.Count,
                message.AvailableQuantity);
        }
    }

}
