using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace ArtGalleryManagementSystem.Models
{
    public class ProfileViewModel
    {
        public string Id { get; set; }  // User ID, read-only mostly

        [Required(ErrorMessage = "Full name is required")]
        [StringLength(100)]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Username is required")]
        public string UserName { get; set; }

        // For uploading new profile picture
        [Display(Name = "Profile Picture")]
        public IFormFile ProfileImageFile { get; set; }

        // Existing profile image URL to show current image
        public string ProfileImageUrl { get; set; }
    }
}
