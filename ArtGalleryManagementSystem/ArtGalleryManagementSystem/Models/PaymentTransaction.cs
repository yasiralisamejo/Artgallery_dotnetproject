using System;
using Microsoft.EntityFrameworkCore;

using System.ComponentModel.DataAnnotations.Schema;

namespace ArtGalleryManagementSystem.Models
{
    public class PaymentTransaction
    {
        public int Id { get; set; }
        public string UserId { get; set; }

         
        public string? CardHolderName { get; set; }
        

        public string? CardNumber { get; set; }
        public string Expiry { get; set; }
        public string CVV { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        public string Status { get; set; }
        public DateTime PaymentDate { get; set; }

        public bool IsAdminNotified { get; set; } = false;
    }
}
