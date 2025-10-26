
using System.ComponentModel.DataAnnotations;

namespace ArtGalleryManagementSystem.Models

{
    public class ConfirmPaymentViewModel
    {
        internal readonly string CardHolderName;

        [Required]
        public string CardHolder { get; set; }

        [Required]
        public string CardNumber { get; set; }

        [Required]
        public string Expiry { get; set; }

        [Required]
        public string CVV { get; set; }
    }


}
