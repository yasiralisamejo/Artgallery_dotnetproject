using ArtGalleryManagementSystem.Models;  // جہاں Category class defined ہے
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

using Microsoft.AspNetCore.Mvc.ModelBinding;



namespace ArtGalleryManagementSystem.Models
{
    public class Artwork
    {

        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string ArtistName { get; set; }

        public int? CategoryId { get; set; }
        [BindNever]
        public Category Category { get; set; }

         

        public decimal Price { get; set; }

 
        public string ImageUrl_1 { get; set; }
        public string ImageUrl_2 { get; set; }
        public string ImageUrl_3 { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime SubmittedAt { get; set; }

       
    }
}
     

