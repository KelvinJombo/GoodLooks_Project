using BuildingBlocks.Contracts.Orders;

namespace Cart.Api.Clients
{
    public interface IOrderClient
    {
        Task<CreateOrderResponse> CreateOrderAsync(CreateOrderRequest request, CancellationToken cancellationToken);
    }
}
