
using ShopNextCollection.Models;

namespace ShopNextCollection.ViewModels
{
    public class AdminDashboardViewModel
    {
        public int TotalProducts { get; set; }
        public int TotalCategories { get; set; }
        public int TotalCustomers { get; set; }
        public int TotalOrders { get; set; }
        public int PendingOrders { get; set; }

        public decimal TotalSales { get; set; }

        public List<Order> RecentOrders { get; set; } = new();
    }
}
