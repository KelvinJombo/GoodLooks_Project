using Cart.Api.Models;

namespace Cart.Api.Data
{
    public interface ICartRepository
    {
        Task<ShopCart> GetCart(string userName, CancellationToken cancellationToken);

        Task<ShopCart?> GetCartOrDefault(string userName, CancellationToken cancellationToken);

        Task<ShopCart> StoreCart(ShopCart cart, CancellationToken cancellationToken);

        Task<bool> DeleteCart(string userName, CancellationToken cancellationToken = default);

        Task<IReadOnlyList<ShopCart>> GetCartsContainingProduct(string productId, CancellationToken cancellationToken);

        Task StoreCarts(IEnumerable<ShopCart> carts, CancellationToken cancellationToken);

        Task RemovePurchasedItems(string customerId, Guid orderId, IEnumerable<PaidOrderItem> items, CancellationToken cancellationToken);
    }


}
