namespace InventoryManagement.Models
{
    public class Purchase
    {
        public int PurchaseId { get; set; }

        public int ProductId { get; set; }

        public int SupplierId { get; set; }

        public int Quantity { get; set; }

        public decimal PurchasePrice { get; set; }

        public DateTime PurchaseDate { get; set; } = DateTime.Now;

        // Relationships

        public Product? Product { get; set; }

        public Supplier? Supplier { get; set; }
    }
}