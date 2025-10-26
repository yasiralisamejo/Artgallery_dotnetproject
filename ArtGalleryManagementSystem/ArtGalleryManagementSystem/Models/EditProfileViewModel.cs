namespace ArtGalleryManagementSystem.Models
{
    public class EditProfileViewModel
    {
        public string FullName { get; set; }

        public string Email { get; set; }

        public string ProfileImageUrl { get; set; }

        // If you want to allow image upload:
        public IFormFile ProfileImageFile { get; set; }
    }
}
