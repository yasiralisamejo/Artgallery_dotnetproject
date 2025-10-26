using System.ComponentModel.DataAnnotations;

namespace ArtGalleryManagementSystem.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        public string PasswordHash { get; set; } // Or Password if not hashed yet


        public string? Role { get; set; } = "Customer"; // or Artist, Admin

        public bool IsBlocked { get; set; } = false;
    }
}

