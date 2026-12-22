
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopNextCollection.Data;
using ShopNextCollection.Models;

namespace ShopNextCollection.Controllers
{
    [Authorize]
    public class AddressController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public AddressController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Address model)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Challenge();

            // Automatically assign logged-in user's ID
            model.UserId = user.Id;
            ModelState.Remove(nameof(model.UserId));

            if (!ModelState.IsValid)
                return View(model);

            if (model.IsDefault)
            {
                var oldAddresses = await _context.Addresses
                    .Where(a => a.UserId == user.Id)
                    .ToListAsync();

                foreach (var address in oldAddresses)
                    address.IsDefault = false;
            }

            _context.Addresses.Add(model);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Address added successfully.";

            return RedirectToAction("Index", "Profile");
        }

        public async Task<IActionResult> Edit(int id)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Challenge();

            var address = await _context.Addresses
                .FirstOrDefaultAsync(a => a.AddressId == id &&
                                          a.UserId == user.Id);

            if (address == null)
                return NotFound();

            return View(address);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Address model)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Challenge();

            // Automatically assign logged-in user's ID
            model.UserId = user.Id;
            ModelState.Remove(nameof(model.UserId));

            if (!ModelState.IsValid)
                return View(model);

            var address = await _context.Addresses
                .FirstOrDefaultAsync(a => a.AddressId == id &&
                                          a.UserId == user.Id);

            if (address == null)
                return NotFound();

            address.FullName = model.FullName;
            address.PhoneNumber = model.PhoneNumber;
            address.StreetAddress = model.StreetAddress;
            address.City = model.City;
            address.PostalCode = model.PostalCode;

            if (model.IsDefault)
            {
                var oldAddresses = await _context.Addresses
                    .Where(a => a.UserId == user.Id &&
                                a.AddressId != id)
                    .ToListAsync();

                foreach (var item in oldAddresses)
                    item.IsDefault = false;
            }

            address.IsDefault = model.IsDefault;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Address updated successfully.";

            return RedirectToAction("Index", "Profile");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Challenge();

            var address = await _context.Addresses
                .FirstOrDefaultAsync(a => a.AddressId == id &&
                                          a.UserId == user.Id);

            if (address == null)
                return NotFound();

            _context.Addresses.Remove(address);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Address deleted successfully.";

            return RedirectToAction("Index", "Profile");
        }
    }
}
