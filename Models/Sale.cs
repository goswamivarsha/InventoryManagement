using System;
using System.ComponentModel.DataAnnotations;

namespace InventoryManagement.Models
{
    public class Sale
    {
        public int SaleId { get; set; }

        // Product
        [Required]
        public int ProductId { get; set; }

        public Product? Product { get; set; }

        // Customer
        [Required]
        public int CustomerId { get; set; }

        public Customer? Customer { get; set; }

        // Quantity sold
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        // Selling price per unit
        [Range(0, double.MaxValue)]
        public decimal SalePrice { get; set; }

        // Sale date
        public DateTime SaleDate { get; set; } = DateTime.Now;

        // Total amount
        public decimal TotalAmount
        {
            get
            {
                return Quantity * SalePrice;
            }
        }
    }
}