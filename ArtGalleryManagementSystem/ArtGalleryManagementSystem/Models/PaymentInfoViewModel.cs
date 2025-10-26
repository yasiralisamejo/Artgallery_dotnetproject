using System.ComponentModel.DataAnnotations;

namespace ArtGalleryManagementSystem.Models
{
    public class PaymentInfoViewModel
    {
        [Required(ErrorMessage = "Card number is required.")]
        [CreditCard(ErrorMessage = "The Card Number field is not a valid credit card number.")]
        [Display(Name = "Card Number")]
        public string CardNumber { get; set; }

        [Required(ErrorMessage = "Payment method is required.")]
        [Display(Name = "Payment Method")]
        public string PaymentMethod { get; set; }

        [Required(ErrorMessage = "Name on card is required.")]
        [StringLength(100)]
        [Display(Name = "Name on Card")]
        public string NameOnCard { get; set; }

        [Required(ErrorMessage = "Expiry date is required.")]
        [RegularExpression(@"^(0[1-9]|1[0-2])\/\d{2}$", ErrorMessage = "Expiry must be in MM/YY format.")]
        [Display(Name = "Expiry (MM/YY)")]
        public string Expiry { get; set; }

        [Required(ErrorMessage = "CVV is required.")]
        [RegularExpression(@"^\d{3,4}$", ErrorMessage = "CVV must be 3 or 4 digits.")]
        public string CVV { get; set; }
    }
}
