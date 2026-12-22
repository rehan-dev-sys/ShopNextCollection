
using ShopNextCollection.Models;

namespace ShopNextCollection.ViewModels
{
    public class AdminCustomerViewModel
    {
        public ApplicationUser Customer { get; set; } = null!;

        public int TotalOrders { get; set; }
    }
}
