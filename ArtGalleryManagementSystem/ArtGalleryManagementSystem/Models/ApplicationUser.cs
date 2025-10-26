using Microsoft.AspNetCore.Identity;

namespace ArtGalleryManagementSystem.Models
{
    public class ApplicationUser : IdentityUser
    {
        public  string FullName { get; set; } // User's full name
        public string? Role { get; set; }
        public string ProfileImageUrl { get; set; }  


    }
}
