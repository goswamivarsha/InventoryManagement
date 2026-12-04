

using InventoryManagement.Data;
using InventoryManagement.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.Controllers
{
    [Authorize(Roles = "Admin,User")]
    public class PurchasesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PurchasesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Purchases
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var purchases = await _context.Purchases
                .Include(p => p.Product)
                .Include(p => p.Supplier)
                .OrderByDescending(p => p.PurchaseDate)
                .ToListAsync();

            return View(purchases);
        }

        // GET: Purchases/Create
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadDropdowns();

            return View();
        }

        // POST: Purchases/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Purchase purchase)
        {
            if (purchase.Quantity <= 0)
            {
                ModelState.AddModelError(
                    "Quantity",
                    "Quantity must be greater than 0.");
            }

            if (purchase.PurchasePrice < 0)
            {
                ModelState.AddModelError(
                    "PurchasePrice",
                    "Purchase price cannot be negative.");
            }

            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.ProductId == purchase.ProductId);

            if (product == null)
            {
                ModelState.AddModelError(
                    "ProductId",
                    "Selected product was not found.");
            }

            var supplier = await _context.Suppliers
                .FirstOrDefaultAsync(s => s.SupplierId == purchase.SupplierId);

            if (supplier == null)
            {
                ModelState.AddModelError(
                    "SupplierId",
                    "Selected supplier was not found.");
            }

            if (!ModelState.IsValid)
            {
                await LoadDropdowns(
                    purchase.ProductId,
                    purchase.SupplierId);

                return View(purchase);
            }

            // Save purchase
            purchase.PurchaseDate = DateTime.Now;

            _context.Purchases.Add(purchase);

            // Automatically increase product stock
            product!.StockQuantity += purchase.Quantity;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: Purchases/Delete
        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var purchase = await _context.Purchases
                .Include(p => p.Product)
                .Include(p => p.Supplier)
                .FirstOrDefaultAsync(p => p.PurchaseId == id);

            if (purchase == null)
            {
                return NotFound();
            }

            return View(purchase);
        }

        // POST: Purchases/Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var purchase = await _context.Purchases
                .FirstOrDefaultAsync(p => p.PurchaseId == id);

            if (purchase == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.ProductId == purchase.ProductId);

            // Reverse stock when purchase is deleted
            if (product != null)
            {
                product.StockQuantity -= purchase.Quantity;

                // Prevent negative stock
                if (product.StockQuantity < 0)
                {
                    product.StockQuantity = 0;
                }
            }

            _context.Purchases.Remove(purchase);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // Dropdown data
        private async Task LoadDropdowns(
            int? selectedProductId = null,
            int? selectedSupplierId = null)
        {
            var products = await _context.Products
                .OrderBy(p => p.ProductName)
                .ToListAsync();

            var suppliers = await _context.Suppliers
                .OrderBy(s => s.SupplierName)
                .ToListAsync();

            ViewBag.Products = new SelectList(
                products,
                "ProductId",
                "ProductName",
                selectedProductId);

            ViewBag.Suppliers = new SelectList(
                suppliers,
                "SupplierId",
                "SupplierName",
                selectedSupplierId);
        }
    }
}
