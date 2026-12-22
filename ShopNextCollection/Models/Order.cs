
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopNextCollection.Models
{
    public class Order
    {
        public int OrderId { get; set; }

        [Required]
        public string OrderNumber { get; set; } = string.Empty;

        [Required]
        public string UserId { get; set; } = string.Empty;

        public ApplicationUser? User { get; set; }

        public int AddressId { get; set; }

        public Address? Address { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        [StringLength(30)]
        public string OrderStatus { get; set; } = "Pending";

        [StringLength(30)]
        public string PaymentMethod { get; set; } = "Cash on Delivery";

        [StringLength(30)]
        public string PaymentStatus { get; set; } = "Pending";

        public DateTime OrderDate { get; set; }
            = DateTime.UtcNow;

        public ICollection<OrderItem> OrderItems { get; set; }
            = new List<OrderItem>();
    }
}
