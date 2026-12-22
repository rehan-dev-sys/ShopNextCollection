
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopNextCollection.Data;
using ShopNextCollection.Models;

namespace ShopNextCollection.Controllers
{
    [Authorize]
    public class CheckoutController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CheckoutController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        private async Task LoadAddresses(string userId)
        {
            ViewBag.Addresses = await _context.Addresses
                .Where(a => a.UserId == userId)
                .OrderByDescending(a => a.IsDefault)
                .ToListAsync();
        }

        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);

            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null || !cart.CartItems.Any())
            {
                return RedirectToAction("Index", "Cart");
            }

            await LoadAddresses(userId!);

            return View(cart);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PlaceOrder(int addressId)
        {
            var userId = _userManager.GetUserId(User);

            var address = await _context.Addresses
                .FirstOrDefaultAsync(a =>
                    a.AddressId == addressId &&
                    a.UserId == userId);

            if (address == null)
            {
                TempData["CheckoutMessage"] =
                    "Please select a valid delivery address.";

                return RedirectToAction(nameof(Index));
            }

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                var cart = await _context.Carts
                    .Include(c => c.CartItems)
                    .ThenInclude(i => i.Product)
                    .FirstOrDefaultAsync(c => c.UserId == userId);

                if (cart == null || !cart.CartItems.Any())
                {
                    return RedirectToAction("Index", "Cart");
                }

                // Validate all products and stock before placing order.
                foreach (var item in cart.CartItems)
                {
                    if (item.Product == null ||
                        !item.Product.IsActive ||
                        item.Quantity < 1 ||
                        item.Quantity > item.Product.StockQuantity)
                    {
                        await transaction.RollbackAsync();

                        TempData["CheckoutMessage"] =
                            "Some products are unavailable or have insufficient stock. Please review your cart.";

                        return RedirectToAction("Index", "Cart");
                    }
                }

                var total = cart.CartItems.Sum(i =>
                    i.Quantity * i.Product!.Price);

                var order = new Order
                {
                    OrderNumber = "SNC-" + Guid.NewGuid()
                        .ToString("N").Substring(0, 12).ToUpper(),

                    UserId = userId!,
                    AddressId = addressId,
                    TotalAmount = total,
                    OrderStatus = "Pending",
                    PaymentMethod = "Cash on Delivery",
                    PaymentStatus = "Pending",
                    OrderDate = DateTime.UtcNow
                };

                foreach (var item in cart.CartItems)
                {
                    order.OrderItems.Add(new OrderItem
                    {
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        UnitPrice = item.Product!.Price
                    });

                    // Reduce stock after successful validation.
                    item.Product.StockQuantity -= item.Quantity;
                }

                _context.Orders.Add(order);

                await _context.SaveChangesAsync();

                var payment = new Payment
                {
                    OrderId = order.OrderId,
                    PaymentMethod = "Cash on Delivery",
                    PaymentStatus = "Pending",
                    Amount = total,
                    PaymentDate = DateTime.UtcNow
                };

                _context.Payments.Add(payment);

                _context.CartItems.RemoveRange(cart.CartItems);

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return RedirectToAction(
                    nameof(Success),
                    new { id = order.OrderId });
            }
            catch
            {
                await transaction.RollbackAsync();

                TempData["CheckoutMessage"] =
                    "Something went wrong while placing your order. Please try again.";

                return RedirectToAction(nameof(Index));
            }
        }

        public async Task<IActionResult> Success(int id)
        {
            var userId = _userManager.GetUserId(User);

            var order = await _context.Orders
                .FirstOrDefaultAsync(o =>
                    o.OrderId == id && o.UserId == userId);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }
    }
}
