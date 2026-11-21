namespace Cart.Api.Models
{

    public class CartItem
    {
        public int Quantity { get; set; }

        public string ProductId { get; set; } = string.Empty;

        public string ProductName { get; private set; } = string.Empty;

        public decimal UnitPrice { get; private set; }

        public string Currency { get; private set; } = "NGN";

        public string? ImageUrl { get; private set; }

        public int? AvailableQuantity { get; private set; }

        public bool IsProductActive { get; private set; } = true;

        public bool IsAvailable =>
            IsProductActive &&
            (AvailableQuantity is null || AvailableQuantity > 0);

        public CartItem()
        {
        }

        public CartItem(
            string productId,
            int quantity,
            string productName,
            decimal unitPrice,
            string currency,
            string? imageUrl,
            int availableQuantity)
        {
            ProductId = productId;
            Quantity = quantity;

            UpdateProductSnapshot(
                productName,
                unitPrice,
                currency,
                imageUrl);

            UpdateAvailability(availableQuantity);
        }

        public void UpdateQuantity(int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException(
                    "Quantity must be greater than zero.");

            Quantity = quantity;
        }

        public void UpdateProductSnapshot(
            string name,
            decimal unitPrice,
            string currency,
            string? imageUrl)
        {
            ProductName = name;
            UnitPrice = unitPrice;
            Currency = currency;
            ImageUrl = imageUrl;
        }

        public void UpdateAvailability(int availableQuantity)
        {
            AvailableQuantity = Math.Max(0, availableQuantity);
        }

        public void MarkAvailable()
        {
            IsProductActive = true;
        }

        public void MarkUnavailable()
        {
            IsProductActive = false;
        }


        public void ReduceQuantity(int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException(
                    "Quantity must be greater than zero.");

            Quantity -= quantity;
        }

    }


}
