
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopNextCollection.Data;

namespace ShopNextCollection.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminReviewsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminReviewsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // View all reviews
        public async Task<IActionResult> Index()
        {
            var reviews = await _context.Reviews
                .Include(r => r.Product)
                .Include(r => r.User)
                .OrderBy(r => r.IsApproved)
                .ThenByDescending(r => r.CreatedAt)
                .ToListAsync();

            return View(reviews);
        }

        // Approve review
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id)
        {
            if (id <= 0)
                return BadRequest();

            var review = await _context.Reviews
                .FirstOrDefaultAsync(r => r.ReviewId == id);

            if (review == null)
                return NotFound();

            if (review.IsApproved)
            {
                TempData["ReviewMessage"] =
                    "This review is already approved.";

                return RedirectToAction(nameof(Index));
            }

            review.IsApproved = true;

            await _context.SaveChangesAsync();

            TempData["ReviewMessage"] =
                "Review approved successfully.";

            return RedirectToAction(nameof(Index));
        }

        // Reject and delete review
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(int id)
        {
            if (id <= 0)
                return BadRequest();

            var review = await _context.Reviews
                .FirstOrDefaultAsync(r => r.ReviewId == id);

            if (review == null)
                return NotFound();

            _context.Reviews.Remove(review);

            await _context.SaveChangesAsync();

            TempData["ReviewMessage"] =
                "Review rejected and deleted successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}
