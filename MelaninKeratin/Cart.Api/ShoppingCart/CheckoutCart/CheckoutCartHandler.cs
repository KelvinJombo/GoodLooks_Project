using BuildingBlocks.Contracts.Orders;
using Cart.Api.Clients;
using Cart.Api.CQRS;
using Cart.Api.Data;
using FluentValidation;

namespace Cart.Api.ShoppingCart.CheckoutCart;

public sealed record CheckoutCartCommand(string UserName) : ICommand<CheckoutCartResult>;

public sealed record CheckoutCartResult(string OrderId, string PaymentReference, string AuthorizationUrl);

public class CheckoutCartCommandValidator : AbstractValidator<CheckoutCartCommand>
{
    public CheckoutCartCommandValidator()
    {
        RuleFor(x => x.UserName).NotEmpty().WithMessage("Customer identity is required.");
    }
}

public sealed class CheckoutCartCommandHandler(ICartRepository cartRepository, IOrderClient orderClient)
    : ICommandHandler<CheckoutCartCommand, CheckoutCartResult>
{
    public async Task<CheckoutCartResult> Handle(CheckoutCartCommand command, CancellationToken cancellationToken)
    {
        var cart = await cartRepository.GetCartOrDefault(command.UserName, cancellationToken);

        if (cart is null || cart.Items.Count == 0)
        {
            throw new InvalidOperationException("Your cart is empty.");
        }

        var orderRequest = new CreateOrderRequest(cart.Items
                .Select(item => new CreateOrderItemRequest(item.ProductId, item.Quantity))
                .ToList());

        var order = await orderClient.CreateOrderAsync(orderRequest, cancellationToken);

        return new CheckoutCartResult(order.OrderId, order.PaymentReference, order.AuthorizationUrl!);
    }
}

