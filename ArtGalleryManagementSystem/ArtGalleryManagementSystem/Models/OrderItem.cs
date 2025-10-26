using System.ComponentModel.DataAnnotations.Schema;

namespace ArtGalleryManagementSystem.Models
{
    public class OrderItem
    {
        public int Id { get; set; }

        public int ArtworkId { get; set; }
        public string Title { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        public string ImageUrl_1 { get; set; }
        public string ImageUrl_2 { get; set; }
        public string ImageUrl_3 { get; set; }

        public int Quantity { get; set; }

        public int OrderId { get; set; }
        public Order Order { get; set; }

        public string UserId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
