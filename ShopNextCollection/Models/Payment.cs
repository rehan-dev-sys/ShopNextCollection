
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopNextCollection.Models
{
    public class Payment
    {
        public int PaymentId { get; set; }

        public int OrderId { get; set; }

        public Order? Order { get; set; }

        [Required]
        [StringLength(30)]
        public string PaymentMethod { get; set; }
            = "Cash on Delivery";

        [Required]
        [StringLength(30)]
        public string PaymentStatus { get; set; }
            = "Pending";

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        public DateTime PaymentDate { get; set; }
            = DateTime.UtcNow;
    }
}
