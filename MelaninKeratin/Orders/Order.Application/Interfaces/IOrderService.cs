using BuildingBlocks.Contracts.Orders;
using Order.Application.Dtos;

namespace Order.Application.Interfaces
{
    public interface IOrderService
    {
        Task<OrderResponse?> GetOrderAsync( string orderId,  string customerId, CancellationToken cancellationToken);

        Task<IReadOnlyList<OrderResponse>> GetCustomerOrdersAsync( string customerId, CancellationToken cancellationToken);

        //Task<CreateOrderResponse> CreateOrderAsync(CreateOrderRequest request, string customerId, CancellationToken cancellationToken);

        Task<CreateOrderResponse> CreateOrderAsync(CreateOrderRequest request, string customerId, string customerEmail, CancellationToken cancellationToken);
    }
}
