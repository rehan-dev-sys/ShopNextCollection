
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopNextCollection.Data;
using ShopNextCollection.ViewModels;

namespace ShopNextCollection.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminInventoryController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminInventoryController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            const int lowStockLimit = 5;

            var products = _context.Products
                .Where(p => p.IsActive);

            var model = new InventoryReportViewModel
            {
                TotalProducts = await products.CountAsync(),

                InStockProducts = await products
                    .CountAsync(p => p.StockQuantity > lowStockLimit),

                LowStockProducts = await products
                    .CountAsync(p => p.StockQuantity > 0 &&
                                     p.StockQuantity <= lowStockLimit),

                OutOfStockProducts = await products
                    .CountAsync(p => p.StockQuantity == 0),

                LowStockItems = await products
                    .Where(p => p.StockQuantity > 0 &&
                                p.StockQuantity <= lowStockLimit)
                    .OrderBy(p => p.StockQuantity)
                    .ToListAsync(),

                OutOfStockItems = await products
                    .Where(p => p.StockQuantity == 0)
                    .OrderBy(p => p.ProductName)
                    .ToListAsync()
            };

            return View(model);
        }
    }
}
