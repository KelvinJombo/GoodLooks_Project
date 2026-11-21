using BuildingBlocks.Contracts.Catalog;
using Cart.Api.Clients;
using Cart.Api.CQRS;
using Cart.Api.Data;
using Cart.Api.Models;
using FluentValidation;

namespace Cart.Api.ShoppingCart.AddToCart;

public record AddToCartCommand(string UserName, string ProductId, int Quantity) : ICommand<AddToCartResult>;

public record AddToCartResult(ShopCart Cart);

public class AddToCartCommandValidator : AbstractValidator<AddToCartCommand>
{
    public AddToCartCommandValidator()
    {
        RuleFor(x => x.UserName)
            .NotEmpty()
            .WithMessage("UserName is required.");

        RuleFor(x => x.ProductId)
            .NotEmpty()
            .WithMessage("ProductId is required.");

        RuleFor(x => x.Quantity)
            .GreaterThan(0)
            .WithMessage("Quantity must be greater than zero.");
    }
}

public class AddToCartCommandHandler(ICartRepository repository, ICatalogClient catalogClient) : ICommandHandler<AddToCartCommand, AddToCartResult>
{
    public async Task<AddToCartResult> Handle(AddToCartCommand command, CancellationToken cancellationToken)
    {
        // Retrieve the customer's cart or create a new one.
        var cart = await repository.GetCartOrDefault(command.UserName, cancellationToken);

        cart ??= new ShopCart(command.UserName);

        // Calculate the total requested quantity, including
        // any quantity already in the cart.
        var existingItem = cart.Items.FirstOrDefault( x => x.ProductId == command.ProductId);

        var totalQuantity = (existingItem?.Quantity ?? 0) + command.Quantity;


        if (string.IsNullOrWhiteSpace(command.ProductId))
            throw new ArgumentException("Product ID is required.");

        if (command.Quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero.");

        // Validate the product against Catalog.Api.
        var validation = await catalogClient.ValidateProductsAsync(
            new ValidateCartProductsRequest(
            [
                new CartProductRequest(
                    command.ProductId,
                    totalQuantity)
            ]),
            cancellationToken);

        var product = validation.Items.Single();

        if (!product.IsActive)
        {
            throw new InvalidOperationException(
                $"Product '{product.Name}' is no longer available.");
        }

        if (totalQuantity > product.AvailableQuantity)
        {
            throw new InvalidOperationException(
                $"Insufficient stock for '{product.Name}'. " +
                $"Available quantity: {product.AvailableQuantity}.");
        }

        // Add a new item or update the existing item.
        cart.AddOrUpdateItem(
            product.ProductId,
            totalQuantity,
            product.Name,
            product.UnitPrice,
            product.Currency,
            product.ImageUrl,
            product.AvailableQuantity);

        await repository.StoreCart(
            cart,
            cancellationToken);

        return new AddToCartResult(cart);
    }
}
