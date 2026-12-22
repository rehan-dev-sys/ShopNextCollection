using System.ComponentModel.DataAnnotations;

namespace ShopNextCollection.ViewModels
{
    public class CreateReviewViewModel
    {
        public int ProductId { get; set; }

        [Required]
        [Range(1, 5, ErrorMessage = "Please select a rating between 1 and 5.")]
        public int Rating { get; set; }

        [StringLength(1000)]
        [Display(Name = "Your Review")]
        public string? Comment { get; set; }
    }
}