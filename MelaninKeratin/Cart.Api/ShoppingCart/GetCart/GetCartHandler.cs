using Cart.Api.CQRS;
using Cart.Api.Data;
using Cart.Api.Exceptions;
using Cart.Api.Models;
using JasperFx.Events.Daemon;

namespace Cart.Api.ShoppingCart.GetCart
{
    public record GetCartQuery(string UserName) : IQuery<GetCartResult>;

    public record GetCartResult(ShopCart Cart);

    public class GetCartQuerHandler(ICartRepository repository) : IQueryHandler<GetCartQuery, GetCartResult>
    {
        public async Task<GetCartResult> Handle(GetCartQuery query, CancellationToken cancellationToken)
        {
            ShopCart cart;

            try
            {
                cart = await repository.GetCart(
                    query.UserName,
                    cancellationToken);
            }
            catch (CartNotFoundException)
            {
                throw new InvalidOperationException(
                    "Your cart is empty.");
            }

            if (cart.Items.Count == 0)
            {
                throw new InvalidOperationException(
                    "Your cart is empty.");
            }

            return new GetCartResult(cart);
        }
    }
}
