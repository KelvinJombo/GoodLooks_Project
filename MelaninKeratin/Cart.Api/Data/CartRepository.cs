using Cart.Api.Exceptions;
using Cart.Api.Models;
using Marten;

namespace Cart.Api.Data
{
    public class CartRepository(IDocumentSession session) : ICartRepository
    {
        public async Task<ShopCart> GetCart(string userName, CancellationToken cancellationToken)
        {
            var cart = await session.LoadAsync<ShopCart>(userName, cancellationToken);

            return cart is null ? throw new CartNotFoundException(userName) : cart;
        }

        public async Task<ShopCart> StoreCart(ShopCart cart, CancellationToken cancellationToken)
        {
            session.Store(cart);

            await session.SaveChangesAsync(cancellationToken);
            return cart;
        }

        public async Task<bool> DeleteCart(string userName, CancellationToken cancellationToken = default)
        {
            session.Delete<ShopCart>(userName);

            await session.SaveChangesAsync(cancellationToken);

            return true;
        }

        public async Task<IReadOnlyList<ShopCart>> GetCartsContainingProduct(string productId, CancellationToken cancellationToken)
        {
            var carts = await session.Query<ShopCart>()
                .Where(cart => cart.Items.Any(
                    item => item.ProductId == productId))
                .ToListAsync(cancellationToken);

            return carts;
        }

        public async Task StoreCarts(IEnumerable<ShopCart> carts, CancellationToken cancellationToken)
        {
            foreach (var cart in carts)
            {
                session.Store(cart);
            }

            await session.SaveChangesAsync(cancellationToken);
        }


        public async Task<ShopCart?> GetCartOrDefault(string userName, CancellationToken cancellationToken)
        {
            return await session.LoadAsync<ShopCart>(userName, cancellationToken);
        }


        public async Task RemovePurchasedItems(string customerId, Guid orderId, IEnumerable<PaidOrderItem> items, CancellationToken cancellationToken)
        {
            var cart = await GetCartOrDefault(customerId, cancellationToken);

            if (cart is null)
                return;

            // Ignore an event that has already been processed.
            if (cart.ProcessedOrderIds.Contains(orderId))
                return;

            foreach (var item in items)
            {
                cart.RemovePurchasedItem(
                    item.ProductId,
                    item.Quantity);
            }

            cart.ProcessedOrderIds.Add(orderId);

            await StoreCart(cart, cancellationToken);
        }



    }
}

