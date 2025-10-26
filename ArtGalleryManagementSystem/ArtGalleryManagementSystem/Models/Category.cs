using System;
using System.ComponentModel.DataAnnotations;

namespace ArtGalleryManagementSystem.Models
{
    public class Category
    {


        public int Id { get; set; }

        [Required]
        public string? Name { get; set; }

        public List<Artwork> Artworks { get; set; } = new();
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime? UpdatedAt { get; set; }
    }



}
