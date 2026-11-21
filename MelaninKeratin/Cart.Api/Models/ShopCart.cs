namespace Cart.Api.Models
{
    public class ShopCart
    {
        public string UserName { get; set; } = default!;

        public List<CartItem> Items { get; set; } = new();
        public List<Guid> ProcessedOrderIds { get; set; } = new();
        public decimal TotalPrice => Items.Sum(x => x.UnitPrice * x.Quantity);

        public ShopCart(string userName)
        {
            UserName = userName;
        }

        public ShopCart()
        {
        }

        public void AddOrUpdateItem(
            string productId,
            int quantity,
            string productName,
            decimal unitPrice,
            string currency,
            string? imageUrl,
            int availableQuantity)
        {
            var existingItem = Items.FirstOrDefault(
                x => x.ProductId == productId);

            if (existingItem is not null)
            {
               // existingItem.UpdateQuantity(quantity);
                existingItem.Quantity = quantity;
                existingItem.UpdateProductSnapshot(
                    productName,
                    unitPrice,
                    currency,
                    imageUrl);

                existingItem.UpdateAvailability(availableQuantity);
                existingItem.MarkAvailable();

                return;
            }

            var newItem = new CartItem(
                productId,
                quantity,
                productName,
                unitPrice,
                currency,
                imageUrl,
                availableQuantity);

            Items.Add(newItem);
        }

        public bool RemoveItem(string productId)
        {
            var item = Items.FirstOrDefault(
                x => x.ProductId == productId);

            if (item is null)
                return false;

            Items.Remove(item);

            return true;
        }

        public void ClearItems()
        {
            Items.Clear();
        }


        public void RemovePurchasedItem(string productId, int purchasedQuantity)
        {
            var item = Items.FirstOrDefault(x => x.ProductId == productId);

            if (item is null)
                return;

            if (purchasedQuantity >= item.Quantity)
            {
                Items.Remove(item);
                return;
            }

            item.ReduceQuantity(purchasedQuantity);
        }

    }

}
