
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopNextCollection.Data;
using ShopNextCollection.Models;

namespace ShopNextCollection.Controllers
{
    [Authorize]
    public class ReviewsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ReviewsController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Create(int productId)
        {
            var userId = _userManager.GetUserId(User);

            var hasPurchased = await _context.OrderItems
                .AnyAsync(i =>
                    i.ProductId == productId &&
                    i.Order!.UserId == userId &&
                    i.Order.OrderStatus == "Delivered");

            if (!hasPurchased)
            {
                TempData["ReviewMessage"] =
                    "You can review a product only after it has been delivered.";

                return RedirectToAction("Details", "Products",
                    new { id = productId });
            }

            var alreadyReviewed = await _context.Reviews
                .AnyAsync(r =>
                    r.ProductId == productId &&
                    r.UserId == userId);

            if (alreadyReviewed)
            {
                TempData["ReviewMessage"] =
                    "You have already reviewed this product.";

                return RedirectToAction("Details", "Products",
                    new { id = productId });
            }

            var product = await _context.Products
                .FirstOrDefaultAsync(p =>
                    p.ProductId == productId && p.IsActive);

            if (product == null)
            {
                return NotFound();
            }

            ViewBag.ProductName = product.ProductName;

            return View(new Review
            {
                ProductId = productId
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Review review)
        {
            var userId = _userManager.GetUserId(User);

            var hasPurchased = await _context.OrderItems
                .AnyAsync(i =>
                    i.ProductId == review.ProductId &&
                    i.Order!.UserId == userId &&
                    i.Order.OrderStatus == "Delivered");

            if (!hasPurchased)
            {
                TempData["ReviewMessage"] =
                    "You can review a product only after it has been delivered.";

                return RedirectToAction("Details", "Products",
                    new { id = review.ProductId });
            }

            var product = await _context.Products
                .FirstOrDefaultAsync(p =>
                    p.ProductId == review.ProductId && p.IsActive);

            if (product == null)
            {
                return NotFound();
            }

            var alreadyReviewed = await _context.Reviews
                .AnyAsync(r =>
                    r.ProductId == review.ProductId &&
                    r.UserId == userId);

            if (alreadyReviewed)
            {
                TempData["ReviewMessage"] =
                    "You have already reviewed this product.";

                return RedirectToAction("Details", "Products",
                    new { id = review.ProductId });
            }

            ModelState.Remove("User");
            ModelState.Remove("Product");

            if (!ModelState.IsValid)
            {
                ViewBag.ProductName = product.ProductName;
                return View(review);
            }

            review.UserId = userId!;
            review.IsApproved = false;
            review.CreatedAt = DateTime.UtcNow;

            _context.Reviews.Add(review);

            await _context.SaveChangesAsync();

            TempData["ReviewMessage"] =
                "Your review has been submitted and is waiting for admin approval.";

            return RedirectToAction("Details", "Products",
                new { id = review.ProductId });
        }
    }
}
