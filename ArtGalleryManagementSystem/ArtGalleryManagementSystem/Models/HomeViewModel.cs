namespace ArtGalleryManagementSystem.Models
{
    public class HomeViewModel
    {
        public List<Category> Categories { get; set; }
        public List<Artwork> Artworks { get; set; }
        public int? SelectedCategoryId { get; set; }

        public List<Artwork> AbstractSection { get; set; }  // 
        public List<string> HeroImageUrls { get; set; }
    }

}
