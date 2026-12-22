
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopNextCollection.Data;
using ShopNextCollection.Models;

namespace ShopNextCollection.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminOrdersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminOrdersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // All customer orders
        public async Task<IActionResult> Index()
        {
            var orders = await _context.Orders
                .Include(o => o.User)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return View(orders);
        }

        // Order details
        public async Task<IActionResult> Details(int id)
        {
            var order = await _context.Orders
                .Include(o => o.User)
                .Include(o => o.Address)
                .Include(o => o.OrderItems)
                    .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(o => o.OrderId == id);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        // Update order and payment status
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            var allowedStatuses = new[]
            {
                "Pending",
                "Processing",
                "Shipped",
                "Delivered",
                "Cancelled"
            };

            if (!allowedStatuses.Contains(status))
            {
                return BadRequest();
            }

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                var order = await _context.Orders
                    .Include(o => o.OrderItems)
                    .ThenInclude(i => i.Product)
                    .FirstOrDefaultAsync(o => o.OrderId == id);

                if (order == null)
                {
                    return NotFound();
                }

                // Do not allow cancelled orders to reopen.
                if (order.OrderStatus == "Cancelled" &&
                    status != "Cancelled")
                {
                    TempData["OrderMessage"] =
                        "A cancelled order cannot be reopened.";

                    return RedirectToAction(nameof(Details), new { id });
                }

                // Restore stock only on first cancellation.
                if (order.OrderStatus != "Cancelled" &&
                    status == "Cancelled")
                {
                    foreach (var item in order.OrderItems)
                    {
                        if (item.Product != null)
                        {
                            item.Product.StockQuantity += item.Quantity;
                        }
                    }

                    order.PaymentStatus = "Cancelled";
                }

                order.OrderStatus = status;

                // Update Payment record
                var payment = await _context.Payments
                    .FirstOrDefaultAsync(p => p.OrderId == order.OrderId);

                if (payment != null)
                {
                    if (status == "Delivered")
                    {
                        payment.PaymentStatus = "Paid";
                        payment.PaymentDate = DateTime.UtcNow;

                        order.PaymentStatus = "Paid";
                    }
                    else if (status == "Cancelled")
                    {
                        payment.PaymentStatus = "Cancelled";
                        order.PaymentStatus = "Cancelled";
                    }
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                TempData["OrderMessage"] =
                    "Order and payment status updated successfully.";

                return RedirectToAction(nameof(Details), new { id });
            }
            catch
            {
                await transaction.RollbackAsync();

                TempData["OrderMessage"] =
                    "Unable to update order status.";

                return RedirectToAction(nameof(Details), new { id });
            }
        }
    }
}
