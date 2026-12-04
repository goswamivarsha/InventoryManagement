
using InventoryManagement.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.Controllers
{
    [Authorize(Roles = "Admin,User")]
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            // Total Products
            var totalProducts = await _context.Products
                .CountAsync();

            // Total Categories
            var totalCategories = await _context.Categories
                .CountAsync();

            // Total Suppliers
            var totalSuppliers = await _context.Suppliers
                .CountAsync();

            // Total Purchases
            var totalPurchases = await _context.Purchases
                .CountAsync();

            // Total Stock Quantity
            var totalStock = await _context.Products
                .SumAsync(p => p.StockQuantity);

            // Low Stock Products Count
            var lowStockProducts = await _context.Products
                .CountAsync(p =>
                    p.StockQuantity > 0 &&
                    p.StockQuantity <= p.ReorderLevel);

            // Out Of Stock Products Count
            var outOfStockProducts = await _context.Products
                .CountAsync(p =>
                    p.StockQuantity == 0);

            // Low Stock Product List
            var lowStockList = await _context.Products
                .Where(p =>
                    p.StockQuantity > 0 &&
                    p.StockQuantity <= p.ReorderLevel)
                .OrderBy(p => p.StockQuantity)
                .ToListAsync();

            // Out Of Stock Product List
            var outOfStockList = await _context.Products
                .Where(p =>
                    p.StockQuantity == 0)
                .OrderBy(p => p.ProductName)
                .ToListAsync();

            // Dashboard values
            ViewBag.TotalProducts = totalProducts;
            ViewBag.TotalCategories = totalCategories;
            ViewBag.TotalSuppliers = totalSuppliers;
            ViewBag.TotalPurchases = totalPurchases;
            ViewBag.TotalStock = totalStock;
            ViewBag.LowStockProducts = lowStockProducts;
            ViewBag.OutOfStockProducts = outOfStockProducts;
            ViewBag.LowStockList = lowStockList;
            ViewBag.OutOfStockList = outOfStockList;

            // Sales information: Admin only
            if (User.IsInRole("Admin"))
            {
                var totalSales = await _context.Sales
                    .SumAsync(s => s.Quantity * s.SalePrice);

                var totalSaleTransactions = await _context.Sales
                    .CountAsync();

                ViewBag.TotalSales = totalSales;
                ViewBag.TotalSaleTransactions = totalSaleTransactions;
            }
            else
            {
                ViewBag.TotalSales = null;
                ViewBag.TotalSaleTransactions = null;
            }

            return View();
        }
    }
}
