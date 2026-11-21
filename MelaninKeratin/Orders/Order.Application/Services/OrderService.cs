using BuildingBlocks.Contracts.Catalog;
using BuildingBlocks.Contracts.IntegrationEvent;
using BuildingBlocks.Contracts.Orders;
using BuildingBlocks.Contracts.Payments;
using Microsoft.Extensions.Configuration;
using Order.Application.Dtos;
using Order.Application.Interfaces;
using Order.Domain.Entities;

namespace Order.Application.Services
{
    public sealed class OrderService( IOrderRepository orderRepository, ICatalogClient catalogClient, IPaymentClient paymentClient, IConfiguration configuration) : IOrderService
    {
        public async Task<OrderResponse?> GetOrderAsync(string orderId, string customerId, CancellationToken cancellationToken)
        {
            var order = await orderRepository.GetByIdAsync(orderId, cancellationToken);

            if (order is null || order.CustomerId != customerId)
                return null;

            return order;
        }

        public Task<IReadOnlyList<OrderResponse>> GetCustomerOrdersAsync(string customerId, CancellationToken cancellationToken)
        {
            return orderRepository.GetByCustomerIdAsync(customerId, cancellationToken);
        }

        public async Task Handle(PaymentSucceededIntegrationEvent message, CancellationToken cancellationToken)
        {
            var order = await orderRepository.GetEntityByIdAsync(message.TargetId, cancellationToken);

            if (order is null)
                return;

            if (order.CustomerId != message.CustomerId)
                throw new InvalidOperationException("Customer mismatch.");

            if (order.PaymentReference != message.Reference)
                throw new InvalidOperationException("Payment reference mismatch.");

            if (order.TotalAmount != message.Amount ||
                order.Currency != message.Currency)
                throw new InvalidOperationException("Payment amount mismatch.");

            order.ConfirmPayment(message.Reference);

            await orderRepository.SaveChangesAsync(cancellationToken);

            // Publish OrderPaidIntegrationEvent after successful persistence.
        }


        public async Task<CreateOrderResponse> CreateOrderAsync(CreateOrderRequest request, string customerId, string customerEmail, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(customerId))
                throw new ArgumentException("Customer ID is required.");

            if (string.IsNullOrWhiteSpace(customerEmail))
                throw new ArgumentException("Customer email is required.");

            if (request.Items is null || request.Items.Count == 0)
                throw new InvalidOperationException(
                    "Your cart contains no products.");

            if (request.Items.Any(x =>
                    string.IsNullOrWhiteSpace(x.ProductId) ||
                    x.Quantity <= 0))
            {
                throw new InvalidOperationException(
                    "Invalid product or quantity in checkout request.");
            }

            // Combine duplicate product IDs before validation.
            var requestedItems = request.Items
                .GroupBy(x => x.ProductId, StringComparer.Ordinal)
                .Select(group => new CartProductRequest(
                    group.Key,
                    group.Sum(x => x.Quantity)))
                .ToList();

            // Validate products and stock with Catalog.Api.
            var validation = await catalogClient.ValidateProductsAsync(
                new ValidateCartProductsRequest(requestedItems),
                cancellationToken);

            var validatedProducts = validation.Items
                .ToDictionary(x => x.ProductId, StringComparer.Ordinal);

            if (validatedProducts.Count != requestedItems.Count ||
                requestedItems.Any(x =>
                    !validatedProducts.ContainsKey(x.ProductId)))
            {
                throw new InvalidOperationException(
                    "One or more requested products could not be validated.");
            }

            var orderItems = new List<OrderItem>();

            foreach (var requestedItem in requestedItems)
            {
                var product = validatedProducts[requestedItem.ProductId];

                if (!product.IsActive)
                    throw new InvalidOperationException(
                        $"{product.Name} is no longer available.");

                if (product.AvailableQuantity < requestedItem.Quantity)
                    throw new InvalidOperationException(
                        $"Insufficient stock for {product.Name}.");

                orderItems.Add(new OrderItem(
                    product.ProductId,
                    product.Name,
                    requestedItem.Quantity,
                    product.UnitPrice));
            }

            // For this implementation, all items must use the same currency.
            var currencies = validatedProducts.Values
                .Select(x => x.Currency)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (currencies.Count != 1)
                throw new InvalidOperationException(
                    "Products with different currencies cannot be checked out together.");

            var currency = currencies[0];

            // Create the order using authoritative Catalog prices.
            var order = new Ordering(customerId, orderItems, currency);

            // Persist the pending order before initializing payment.
            await orderRepository.AddAsync(order, cancellationToken);

            await orderRepository.SaveChangesAsync(cancellationToken);

            var callbackUrl = configuration["Payment:CallbackUrl"]
                ?? throw new InvalidOperationException(
                    "Payment callback URL is not configured.");

            // Initialize payment through Payment.Api.
            var payment = await paymentClient.InitializeAsync(new InitializePaymentRequest( order.Id), cancellationToken);
                //    customerId,
                //    customerEmail,
                //    order.TotalAmount,
                //    order.Currency,
                //    callbackUrl),
                //cancellationToken);

            // Store the reference returned by Payment.Api.
            order.SetPaymentReference(payment.Reference);

            await orderRepository.SaveChangesAsync(cancellationToken);

            return new CreateOrderResponse(
                order.Id,
                payment.Reference,
                payment.AuthorizationUrl);
        }

        
    }
}
