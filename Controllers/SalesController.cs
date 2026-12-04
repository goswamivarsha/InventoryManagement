
using InventoryManagement.Data;
using InventoryManagement.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.Controllers
{
    // Only Admin can access Sales module
    [Authorize(Roles = "Admin")]
    public class SalesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SalesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Sales
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var sales = await _context.Sales
                .Include(s => s.Product)
                .Include(s => s.Customer)
                .OrderByDescending(s => s.SaleDate)
                .ToListAsync();

            // Total sales amount
            ViewBag.TotalSales = sales.Sum(s => s.TotalAmount);

            // Total sale transactions
            ViewBag.TotalTransactions = sales.Count;

            // Total quantity sold
            ViewBag.TotalQuantity = sales.Sum(s => s.Quantity);

            // Most sold product
            var topProduct = sales
                .Where(s => s.Product != null)
                .GroupBy(s => new
                {
                    s.ProductId,
                    ProductName = s.Product!.ProductName
                })
                .Select(g => new
                {
                    g.Key.ProductName,
                    Quantity = g.Sum(s => s.Quantity)
                })
                .OrderByDescending(g => g.Quantity)
                .FirstOrDefault();

            ViewBag.TopSellingProduct =
                topProduct?.ProductName ?? "No sales yet";

            ViewBag.TopProductQuantity =
                topProduct?.Quantity ?? 0;

            // Top customer by total spending
            var topCustomer = sales
                .Where(s => s.Customer != null)
                .GroupBy(s => new
                {
                    s.CustomerId,
                    CustomerName = s.Customer!.CustomerName
                })
                .Select(g => new
                {
                    g.Key.CustomerName,
                    TotalSpent = g.Sum(s => s.TotalAmount)
                })
                .OrderByDescending(g => g.TotalSpent)
                .FirstOrDefault();

            ViewBag.TopCustomer =
                topCustomer?.CustomerName ?? "No customer yet";

            ViewBag.TopCustomerSpending =
                topCustomer?.TotalSpent ?? 0m;

            return View(sales);
        }

        // GET: Sales/Create
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadDropdowns();
            return View();
        }

        // POST: Sales/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Sale sale)
        {
            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.ProductId == sale.ProductId);

            if (product == null)
            {
                ModelState.AddModelError(
                    "ProductId",
                    "Selected product was not found.");

                await LoadDropdowns();
                return View(sale);
            }

            if (sale.Quantity <= 0)
            {
                ModelState.AddModelError(
                    "Quantity",
                    "Quantity must be greater than 0.");
            }

            if (sale.Quantity > product.StockQuantity)
            {
                ModelState.AddModelError(
                    "Quantity",
                    $"Only {product.StockQuantity} units are available in stock.");
            }

            if (!ModelState.IsValid)
            {
                await LoadDropdowns();
                return View(sale);
            }

            // Decrease product stock
            product.StockQuantity -= sale.Quantity;

            sale.SaleDate = DateTime.Now;

            _context.Sales.Add(sale);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: Sales/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var sale = await _context.Sales
                .Include(s => s.Product)
                .Include(s => s.Customer)
                .FirstOrDefaultAsync(s => s.SaleId == id);

            if (sale == null)
                return NotFound();

            await LoadDropdowns();

            return View(sale);
        }

        // POST: Sales/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Sale sale)
        {
            if (id != sale.SaleId)
                return NotFound();

            var existingSale = await _context.Sales
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.SaleId == id);

            if (existingSale == null)
                return NotFound();

            if (sale.Quantity <= 0)
            {
                ModelState.AddModelError(
                    "Quantity",
                    "Quantity must be greater than 0.");
            }

            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.ProductId == sale.ProductId);

            if (product == null)
            {
                ModelState.AddModelError(
                    "ProductId",
                    "Selected product was not found.");

                await LoadDropdowns();
                return View(sale);
            }

            // Same product selected
            if (existingSale.ProductId == sale.ProductId)
            {
                product.StockQuantity += existingSale.Quantity;

                if (sale.Quantity > product.StockQuantity)
                {
                    ModelState.AddModelError(
                        "Quantity",
                        $"Only {product.StockQuantity} units are available in stock.");

                    product.StockQuantity -= existingSale.Quantity;

                    await LoadDropdowns();
                    return View(sale);
                }

                if (!ModelState.IsValid)
                {
                    product.StockQuantity -= existingSale.Quantity;

                    await LoadDropdowns();
                    return View(sale);
                }

                product.StockQuantity -= sale.Quantity;
            }
            else
            {
                var oldProduct = await _context.Products
                    .FirstOrDefaultAsync(
                        p => p.ProductId == existingSale.ProductId);

                if (sale.Quantity > product.StockQuantity)
                {
                    ModelState.AddModelError(
                        "Quantity",
                        $"Only {product.StockQuantity} units are available in stock.");

                    await LoadDropdowns();
                    return View(sale);
                }

                if (!ModelState.IsValid)
                {
                    await LoadDropdowns();
                    return View(sale);
                }

                // Restore old product stock
                if (oldProduct != null)
                {
                    oldProduct.StockQuantity += existingSale.Quantity;
                }

                // Deduct new product stock
                product.StockQuantity -= sale.Quantity;
            }

            // Preserve original sale date
            sale.SaleDate = existingSale.SaleDate;

            _context.Sales.Update(sale);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: Sales/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var sale = await _context.Sales
                .Include(s => s.Product)
                .Include(s => s.Customer)
                .FirstOrDefaultAsync(s => s.SaleId == id);

            if (sale == null)
                return NotFound();

            return View(sale);
        }

        // POST: Sales/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var sale = await _context.Sales
                .FirstOrDefaultAsync(s => s.SaleId == id);

            if (sale == null)
                return NotFound();

            // Restore product stock
            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.ProductId == sale.ProductId);

            if (product != null)
            {
                product.StockQuantity += sale.Quantity;
            }

            _context.Sales.Remove(sale);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // Load Product + Customer dropdowns
        private async Task LoadDropdowns()
        {
            ViewBag.Products = new SelectList(
                await _context.Products
                    .OrderBy(p => p.ProductName)
                    .ToListAsync(),
                "ProductId",
                "ProductName"
            );

            ViewBag.Customers = new SelectList(
                await _context.Customers
                    .OrderBy(c => c.CustomerName)
                    .ToListAsync(),
                "CustomerId",
                "CustomerName"
            );
        }
    }
}
