namespace ArtGalleryManagementSystem.Models
{
    public class CartSummaryViewModel
    {
        public List<CartItem> CartItems { get; set; }
        public decimal TotalAmount { get; set; }
    }

}
