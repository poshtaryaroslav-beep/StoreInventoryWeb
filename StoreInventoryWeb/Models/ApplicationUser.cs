
using Microsoft.AspNetCore.Identity;

namespace StoreInventoryWeb.Models
{
    public class ApplicationUser : IdentityUser
    {
        public bool IsMainAdmin { get; set; } = false;
    }
}
