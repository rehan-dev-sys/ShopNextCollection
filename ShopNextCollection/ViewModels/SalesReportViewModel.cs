
using ShopNextCollection.Models;

namespace ShopNextCollection.ViewModels
{
    public class SalesReportViewModel
    {
        public decimal TotalRevenue { get; set; }

        public int TotalOrders { get; set; }

        public int DeliveredOrders { get; set; }

        public int CancelledOrders { get; set; }

        public List<MonthlySales> MonthlySales { get; set; } = new();

        public List<Order> RecentOrders { get; set; } = new();

        public List<ProductSalesReportItem> ProductSales { get; set; } = new();

        public List<OrderStatusReportItem> OrderStatusSummary { get; set; } = new();
    }

    public class MonthlySales
    {
        public string Month { get; set; } = string.Empty;

        public decimal Revenue { get; set; }

        public int OrderCount { get; set; }
    }

    public class ProductSalesReportItem
    {
        public string ProductName { get; set; } = string.Empty;

        public int QuantitySold { get; set; }

        public decimal TotalSales { get; set; }
    }

    public class OrderStatusReportItem
    {
        public string Status { get; set; } = string.Empty;

        public int OrderCount { get; set; }
    }
}
