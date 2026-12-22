
using Microsoft.AspNetCore.Identity;

namespace ShopNextCollection.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
    }
}
