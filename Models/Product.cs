namespace InventoryManagement.Models
{
    public class Product
    {
        public int ProductId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public string SKU { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public int StockQuantity { get; set; }

        public int ReorderLevel { get; set; }


        // Category Relationship
        public int? CategoryId { get; set; }

        public Category? Category { get; set; }


        // Supplier Relationship
        public int? SupplierId { get; set; }

        public Supplier? Supplier { get; set; }
    }
}