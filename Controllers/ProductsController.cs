using InventoryManagement.Data;
using InventoryManagement.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QRCoder;

namespace InventoryManagement.Controllers
{
    [Authorize(Roles = "Admin,User")]
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var products = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .OrderByDescending(p => p.ProductId)
                .ToListAsync();

            return View(products);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product == null)
                return NotFound();

            return View(product);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadDropdowns();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product)
        {
            if (ModelState.IsValid)
            {
                _context.Products.Add(product);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            await LoadDropdowns(
                product.CategoryId,
                product.SupplierId
            );

            return View(product);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var product = await _context.Products.FindAsync(id);

            if (product == null)
                return NotFound();

            await LoadDropdowns(
                product.CategoryId,
                product.SupplierId
            );

            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Product product)
        {
            if (id != product.ProductId)
                return NotFound();

            if (ModelState.IsValid)
            {
                _context.Products.Update(product);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            await LoadDropdowns(
                product.CategoryId,
                product.SupplierId
            );

            return View(product);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product == null)
                return NotFound();

            return View(product);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product != null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> GenerateQr(int? id)
        {
            if (id == null)
                return NotFound();

            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product == null)
                return NotFound();

            string qrData =
                $"Product Name: {product.ProductName}\n" +
                $"SKU: {product.SKU}\n" +
                $"Category: {product.Category?.CategoryName ?? "N/A"}\n" +
                $"Price: ₹{product.Price:N2}\n" +
                $"Stock: {product.StockQuantity}\n" +
                $"Reorder Level: {product.ReorderLevel}\n" +
                $"Supplier: {product.Supplier?.SupplierName ?? "N/A"}";

            using var qrGenerator = new QRCodeGenerator();

            using QRCodeData qrCodeData =
                qrGenerator.CreateQrCode(
                    qrData,
                    QRCodeGenerator.ECCLevel.Q
                );

            var qrCode = new PngByteQRCode(qrCodeData);
            byte[] qrCodeImage = qrCode.GetGraphic(20);

            return File(qrCodeImage, "image/png");
        }

        [HttpGet]
        public async Task<IActionResult> ScanProduct(string sku)
        {
            if (string.IsNullOrWhiteSpace(sku))
            {
                return BadRequest(new
                {
                    success = false,
                    message = "SKU is required."
                });
            }

            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .FirstOrDefaultAsync(p => p.SKU == sku);

            if (product == null)
            {
                return NotFound(new
                {
                    success = false,
                    message = "Product not found."
                });
            }

            return Json(new
            {
                success = true,
                productId = product.ProductId,
                productName = product.ProductName,
                sku = product.SKU,
                category = product.Category?.CategoryName ?? "N/A",
                supplier = product.Supplier?.SupplierName ?? "N/A",
                price = product.Price,
                stock = product.StockQuantity,
                reorderLevel = product.ReorderLevel
            });
        }

        private async Task LoadDropdowns(
            int? selectedCategoryId = null,
            int? selectedSupplierId = null)
        {
            var categories = await _context.Categories
                .OrderBy(c => c.CategoryName)
                .ToListAsync();

            var suppliers = await _context.Suppliers
                .OrderBy(s => s.SupplierName)
                .ToListAsync();

            ViewBag.Categories = new SelectList(
                categories,
                "CategoryId",
                "CategoryName",
                selectedCategoryId
            );

            ViewBag.Suppliers = new SelectList(
                suppliers,
                "SupplierId",
                "SupplierName",
                selectedSupplierId
            );
        }
    }
}