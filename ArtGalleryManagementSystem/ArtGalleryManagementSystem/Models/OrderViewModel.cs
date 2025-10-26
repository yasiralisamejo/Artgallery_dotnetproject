using Microsoft.AspNetCore.Mvc;

namespace ArtGalleryManagementSystem.Models
{
    public class OrderViewModel
    {
        // Shipping info
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Address { get; set; }
        // ... other shipping fields

        // Payment info
        public string CardNumber { get; set; }
        public string CardHolder { get; set; }
        public string Expiry { get; set; }
        public string CVV { get; set; }


    }
}

    
