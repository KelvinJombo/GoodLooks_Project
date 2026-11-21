using BuildingBlocks.Contracts.Catalog;
using Cart.Api.Data;
using MassTransit;

namespace Cart.Api.Consumer
{
    public sealed class ProductUpdatedConsumer(ICartRepository repository, ILogger<ProductUpdatedConsumer> logger)
    : IConsumer<ProductUpdatedIntegrationEvent>
    {
        public async Task Consume(ConsumeContext<ProductUpdatedIntegrationEvent> context)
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
                    item.UpdateProductSnapshot(
                        message.Name,
                        message.Price,
                        message.Currency,
                        message.ImageUrl);
                }
            }

            await repository.StoreCarts(carts, context.CancellationToken);

            logger.LogInformation("Updated product information for {ProductId} in {Count} carts.", message.ProductId, carts.Count);
        }
    }
}
