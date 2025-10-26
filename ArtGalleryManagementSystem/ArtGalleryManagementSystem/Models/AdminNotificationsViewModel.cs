namespace ArtGalleryManagementSystem.Models
{
    public class AdminNotificationsViewModel
    {
        public List<ContactMessage> ContactMessages { get; set; }
        public List<PaymentTransaction> PendingPayments { get; set; }
    }

}
