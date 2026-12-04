using InventoryManagement.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.Controllers
{
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var totalProducts = await _context.Products.CountAsync();

            var totalCategories = await _context.Categories.CountAsync();

            var totalSuppliers = await _context.Suppliers.CountAsync();

            var lowStockProducts = await _context.Products
                .CountAsync(p =>
                    p.StockQuantity > 0 &&
                    p.StockQuantity <= p.ReorderLevel);

            var outOfStockProducts = await _context.Products
                .CountAsync(p => p.StockQuantity == 0);

            var recentProducts = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .OrderByDescending(p => p.ProductId)
                .Take(5)
                .ToListAsync();

            ViewBag.TotalProducts = totalProducts;
            ViewBag.TotalCategories = totalCategories;
            ViewBag.TotalSuppliers = totalSuppliers;
            ViewBag.LowStockProducts = lowStockProducts;
            ViewBag.OutOfStockProducts = outOfStockProducts;

            return View(recentProducts);
        }
    }
}