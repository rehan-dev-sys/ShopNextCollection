
using Microsoft.AspNetCore.Mvc;

namespace ShopNextCollection.Controllers
{
    public class InformationController : Controller
    {
        public IActionResult Index(string page)
        {
            var pages = new Dictionary<string, (string Title, string Description)>
            {
                ["about"] = ("About Us",
                    "ShopNext Collection is an online fashion shopping platform where customers can explore fashion products and discover their unique style."),

                ["faq"] = ("Frequently Asked Questions",
                    "Find answers to common questions about shopping, orders, payments, delivery and returns."),

                ["shipping"] = ("Shipping Information",
                    "We aim to deliver your orders safely and efficiently. Delivery availability and charges may vary depending on your location."),

                ["returns"] = ("Returns & Refunds",
                    "If you have an issue with your order, please contact our customer support team for assistance with return and refund requests."),

                ["payment"] = ("Payment Information",
                    "ShopNext Collection currently supports Cash on Delivery. Please confirm your order details before placing an order."),

                ["orders"] = ("Order Assistance",
                    "For help with your orders, sign in to your account and visit the My Orders section to check your order information."),

                ["privacy"] = ("Privacy Policy",
                    "We respect your privacy and use account information only to support your shopping experience and manage your orders."),

                ["terms"] = ("Terms & Conditions",
                    "By using ShopNext Collection, you agree to provide accurate information and follow the applicable shopping and account rules."),

                ["security"] = ("Secure Shopping",
                    "We take reasonable steps to protect your account and shopping information. Always keep your login credentials private.")
            };

            if (string.IsNullOrWhiteSpace(page) ||
                !pages.TryGetValue(page.ToLowerInvariant(), out var content))
            {
                return NotFound();
            }

            ViewBag.PageTitle = content.Title;
            ViewBag.Description = content.Description;

            return View();
        }
    }
}
