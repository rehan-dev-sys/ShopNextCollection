
using ShopNextCollection.Models;

namespace ShopNextCollection.ViewModels
{
    public class InventoryReportViewModel
    {
        public int TotalProducts { get; set; }

        public int InStockProducts { get; set; }

        public int LowStockProducts { get; set; }

        public int OutOfStockProducts { get; set; }

        public List<Product> LowStockItems { get; set; } = new();

        public List<Product> OutOfStockItems { get; set; } = new();
    }
}
