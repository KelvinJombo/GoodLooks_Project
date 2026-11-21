using BuildingBlocks.Contracts.Payments;

namespace Order.Application.Interfaces;

public interface IPaymentClient
{
    Task<InitializePaymentResponse> InitializeAsync(InitializePaymentRequest request, CancellationToken cancellationToken);
}