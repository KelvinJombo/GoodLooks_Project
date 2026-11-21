using Order.Application.Dtos;
using Order.Domain.Entities;

namespace Order.Application.Interfaces
{
    public interface IOrderRepository
    {
        Task<OrderResponse?> GetByIdAsync(string orderId, CancellationToken cancellationToken);

        Task<IReadOnlyList<OrderResponse>> GetByCustomerIdAsync(string customerId, CancellationToken cancellationToken);

        Task<Ordering?> GetEntityByIdAsync(string orderId, CancellationToken cancellationToken);

        Task AddAsync(Ordering order, CancellationToken cancellationToken);

        Task SaveChangesAsync(CancellationToken cancellationToken);
    }


}
