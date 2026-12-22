
using System.ComponentModel.DataAnnotations;

namespace ShopNextCollection.Models
{
    public class CustomerProfile
    {
        public int CustomerProfileId { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        public ApplicationUser? User { get; set; }

        [StringLength(500)]
        public string? ProfileImage { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
