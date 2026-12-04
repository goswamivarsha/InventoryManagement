
using InventoryManagement.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ReportsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            // Stock Report
            var stockReport = await _context.Products
                .OrderBy(p => p.ProductName)
                .ToListAsync();

            // Purchase Report
            var purchaseReport = await _context.Purchases
                .Include(p => p.Product)
                .OrderByDescending(p => p.PurchaseDate)
                .ToListAsync();

            // Sales Report
            var salesReport = await _context.Sales
                .Include(s => s.Product)
                .Include(s => s.Customer)
                .OrderByDescending(s => s.SaleDate)
                .ToListAsync();

            // Low Stock Report
            var lowStockReport = await _context.Products
                .Where(p =>
                    p.StockQuantity > 0 &&
                    p.StockQuantity <= p.ReorderLevel)
                .OrderBy(p => p.StockQuantity)
                .ToListAsync();

            // Out Of Stock Report
            var outOfStockReport = await _context.Products
                .Where(p => p.StockQuantity == 0)
                .OrderBy(p => p.ProductName)
                .ToListAsync();

            // Total Sales Amount
            var totalSales = await _context.Sales
                .SumAsync(s => s.Quantity * s.SalePrice);

            // Total Purchase Transactions
            var totalPurchases = await _context.Purchases
                .CountAsync();

            // Total Sale Transactions
            var totalSalesTransactions = await _context.Sales
                .CountAsync();

            ViewBag.StockReport = stockReport;
            ViewBag.PurchaseReport = purchaseReport;
            ViewBag.SalesReport = salesReport;
            ViewBag.LowStockReport = lowStockReport;
            ViewBag.OutOfStockReport = outOfStockReport;

            ViewBag.TotalSales = totalSales;
            ViewBag.TotalPurchases = totalPurchases;
            ViewBag.TotalSalesTransactions = totalSalesTransactions;

            return View();
        }
    }
}
