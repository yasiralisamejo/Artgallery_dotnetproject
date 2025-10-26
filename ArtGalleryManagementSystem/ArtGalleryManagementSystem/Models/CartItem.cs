using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ArtGalleryManagementSystem.Models
{
    public class CartItem
    {
        public int Id { get; set; }
        public int ArtworkId { get; set; } // Not shown in SQL output, but okay
        public string Title { get; set; }
        public bool IsOrdered { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        public string ImageUrl_1 { get; set; }
        public string ImageUrl_2 { get; set; }
        public string ImageUrl_3 { get; set; }

        public int Quantity { get; set; }
        public string UserId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation (not part of DB directly)
        public Artwork Artwork { get; set; }
    }




}
