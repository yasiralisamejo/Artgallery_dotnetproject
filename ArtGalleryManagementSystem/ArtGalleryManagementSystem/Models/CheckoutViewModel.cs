using ArtGalleryManagementSystem.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography.X509Certificates;

namespace ArtGalleryManagementSystem.Models
{


 
    
        public class CheckoutViewModel
        {
            // 🛒 Cart
            [Required(ErrorMessage = "Cart cannot be empty.")]
            public List<CartItem> CartItems { get; set; } = new List<CartItem>();

            public decimal TotalAmount { get; set; }
            public bool ShowPaymentSection { get; set; }

            // 👤 Billing Info
            [Required(ErrorMessage = "Billing information is required.")]
            public BillingInfoViewModel BillingInfo { get; set; }

            // 💳 Payment Info
            [Required(ErrorMessage = "Payment information is required.")]
            public PaymentInfoViewModel PaymentInfo { get; set; }
        }
    
}
