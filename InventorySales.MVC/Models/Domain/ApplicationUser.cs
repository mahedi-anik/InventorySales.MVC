using Microsoft.AspNetCore.Identity;

namespace InventorySales.MVC.Models.Domain
{
    public class ApplicationUser:IdentityUser
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? ProfilePicture { get; set; }
    }
}
