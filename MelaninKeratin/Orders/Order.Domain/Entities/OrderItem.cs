namespace Order.Domain.Entities;

    public sealed class OrderItem
    {
        public string Id { get; private set; }

        public string ProductId { get; private set; } = string.Empty;

        public string ProductName { get; private set; } = string.Empty;

        public int Quantity { get; private set; }

        public decimal UnitPrice { get; private set; }

        public decimal SubTotal => Quantity * UnitPrice;

        private OrderItem() { }

        public OrderItem(
            string productId,
            string productName,
            int quantity,
            decimal unitPrice)
        {
            if (string.IsNullOrWhiteSpace(productId))
                throw new ArgumentException("Product ID is required.");

            if (string.IsNullOrWhiteSpace(productName))
                throw new ArgumentException("Product name is required.");

            if (quantity <= 0)
                throw new ArgumentException("Quantity must be positive.");

            if (unitPrice <= 0)
                throw new ArgumentException("Price must be positive.");

            Id = Guid.NewGuid().ToString();
            ProductId = productId;
            ProductName = productName;
            Quantity = quantity;
            UnitPrice = unitPrice;
        }
    }
