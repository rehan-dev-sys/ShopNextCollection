
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopNextCollection.Data;
using ShopNextCollection.Models;
using ShopNextCollection.ViewModels;

namespace ShopNextCollection.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminCustomersController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public AdminCustomersController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var customers = await _userManager
                .GetUsersInRoleAsync("Customer");

            var model = new List<AdminCustomerViewModel>();

            foreach (var customer in customers)
            {
                var totalOrders = await _context.Orders
                    .CountAsync(o => o.UserId == customer.Id);

                model.Add(new AdminCustomerViewModel
                {
                    Customer = customer,
                    TotalOrders = totalOrders
                });
            }

            return View(model);
        }
    }
}
