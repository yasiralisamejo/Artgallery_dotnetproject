namespace ArtGalleryManagementSystem.Models
{
    public class GalleryViewModel
    {

        public List<Artwork> Artworks { get; set; }
        public List<Category> Categories { get; set; }
        public int? SelectedCategoryId { get; set; }
    }
}
