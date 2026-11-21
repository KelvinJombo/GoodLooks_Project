using Cart.Api.CQRS;
using Cart.Api.Data;
using Cart.Api.Models;
using FluentValidation;

namespace Cart.Api.ShoppingCart.RemoveFromCart;

public record RemoveFromCartCommand(string UserName, string ProductId) : ICommand<RemoveFromCartResult>;

public record RemoveFromCartResult(ShopCart Cart);

public class RemoveFromCartCommandValidator : AbstractValidator<RemoveFromCartCommand>
{
    public RemoveFromCartCommandValidator()
    {
        RuleFor(x => x.UserName)
            .NotEmpty();

        RuleFor(x => x.ProductId)
            .NotEmpty();
    }
}

public class RemoveFromCartCommandHandler(ICartRepository repository) : ICommandHandler<RemoveFromCartCommand, RemoveFromCartResult>
{
    public async Task<RemoveFromCartResult> Handle(RemoveFromCartCommand command, CancellationToken cancellationToken)
    {
        var cart = await repository.GetCart(command.UserName, cancellationToken);

        var removed = cart.RemoveItem(command.ProductId);

        if (!removed)
        {
            throw new KeyNotFoundException($"Product '{command.ProductId}' was not found in your cart.");
        }

        await repository.StoreCart(cart, cancellationToken);

        return new RemoveFromCartResult(cart);
    }
}
