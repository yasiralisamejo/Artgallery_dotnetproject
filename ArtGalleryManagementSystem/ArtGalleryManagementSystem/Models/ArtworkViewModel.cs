using ArtGalleryManagementSystem.Models;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

public class ArtworkViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Title is required.")]
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    [Required(ErrorMessage = "Artist name is required.")]
    public string ArtistName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Category is required.")]
    public int CategoryId { get; set; }

    public Category? Category { get; set; }

    
    

    [Required(ErrorMessage = "Price is required.")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0.")]
    public decimal Price { get; set; }


    [Required(ErrorMessage = "Please upload at least 1 image.")]
    [MinLength(1, ErrorMessage = "Upload at least 1 image.")]
    [MaxLength(3, ErrorMessage = "You can upload up to 3 images.")]
    public List<IFormFile> Images { get; set; }
}
