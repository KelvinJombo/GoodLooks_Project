namespace Catalog.Application.Dtos.Product
{
    public sealed class AddBatchToCartRequest
    {
        public string ProductId { get; set; } = string.Empty;
        public int Quantity { get; set; }
    }


    public sealed class ProductQuoteItemResponse
    {
        public string ProductId { get; init; } = string.Empty;
        public string ProductName { get; init; } = string.Empty;
        public decimal UnitPrice { get; init; }
        public int RequestedQuantity { get; init; }
        public int AvailableQuantity { get; init; }
        public bool IsAvailable { get; init; }
        public decimal TotalPrice { get; init; }
    }


    public sealed class AddBatchToCartResponse
    {
        public IReadOnlyList<ProductQuoteItemResponse> Items { get; init; } =
            Array.Empty<ProductQuoteItemResponse>();

        public decimal GrandTotal { get; init; }
        public bool AllProductsAvailable { get; init; }
    }


}
