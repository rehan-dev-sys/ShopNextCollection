
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopNextCollection.Data;
using ShopNextCollection.ViewModels;

namespace ShopNextCollection.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminReportsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminReportsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            int currentYear = DateTime.UtcNow.Year;

            // TOTAL ORDERS
            int totalOrders = await _context.Orders.CountAsync();

            // DELIVERED ORDERS
            int deliveredOrders = await _context.Orders
                .CountAsync(o => o.OrderStatus == "Delivered");

            // CANCELLED ORDERS
            int cancelledOrders = await _context.Orders
                .CountAsync(o => o.OrderStatus == "Cancelled");

            // TOTAL REVENUE (DELIVERED ONLY)
            decimal totalRevenue = await _context.Orders
                .Where(o => o.OrderStatus == "Delivered")
                .SumAsync(o => (decimal?)o.TotalAmount) ?? 0;

            // MONTHLY SALES
            var monthlyData = await _context.Orders
                .Where(o =>
                    o.OrderStatus == "Delivered" &&
                    o.OrderDate.Year == currentYear)
                .GroupBy(o => o.OrderDate.Month)
                .Select(g => new
                {
                    Month = g.Key,
                    Revenue = g.Sum(o => o.TotalAmount),
                    OrderCount = g.Count()
                })
                .OrderBy(x => x.Month)
                .ToListAsync();

            var monthlySales = monthlyData.Select(x => new MonthlySales
            {
                Month = new DateTime(currentYear, x.Month, 1)
                    .ToString("MMMM"),

                Revenue = x.Revenue,
                OrderCount = x.OrderCount
            }).ToList();

            // RECENT ORDERS
            var recentOrders = await _context.Orders
                .Include(o => o.User)
                .OrderByDescending(o => o.OrderDate)
                .Take(10)
                .ToListAsync();

            // PRODUCT-WISE SALES
            // Only delivered orders are counted.
            var productSales = await _context.OrderItems
                .Where(oi => oi.Order.OrderStatus == "Delivered")
                .GroupBy(oi => new
                {
                    oi.ProductId,
                    oi.Product.ProductName
                })
                .Select(g => new ProductSalesReportItem
                {
                    ProductName = g.Key.ProductName,
                    QuantitySold = g.Sum(oi => oi.Quantity),
                    TotalSales = g.Sum(oi =>
                        oi.Quantity * oi.UnitPrice)
                })
                .OrderByDescending(x => x.QuantitySold)
                .ToListAsync();

            // ORDER STATUS REPORT
            var orderStatusSummary = await _context.Orders
                .GroupBy(o => o.OrderStatus)
                .Select(g => new OrderStatusReportItem
                {
                    Status = g.Key,
                    OrderCount = g.Count()
                })
                .OrderByDescending(x => x.OrderCount)
                .ToListAsync();

            // VIEW MODEL
            var model = new SalesReportViewModel
            {
                TotalRevenue = totalRevenue,
                TotalOrders = totalOrders,
                DeliveredOrders = deliveredOrders,
                CancelledOrders = cancelledOrders,
                MonthlySales = monthlySales,
                RecentOrders = recentOrders,
                ProductSales = productSales,
                OrderStatusSummary = orderStatusSummary
            };

            return View(model);
        }
    }
}
