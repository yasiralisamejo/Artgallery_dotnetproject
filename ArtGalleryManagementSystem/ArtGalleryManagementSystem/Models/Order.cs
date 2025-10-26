using ArtGalleryManagementSystem.Models;

public class Order
{
    public int Id { get; set; }
    public string UserId { get; set; }
    public DateTime OrderDate { get; set; } = DateTime.Now;

    // Billing Info
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Address1 { get; set; }
    public string Address2 { get; set; }
    public string Country { get; set; }
    public string City { get; set; }
    public string StateRegion { get; set; }
    public string ZipCode { get; set; }
    public string PhoneNumber { get; set; }
    public string Email { get; set; }

    // Payment Info (safe version)
    public string PaymentMethod { get; set; }
    public string PaymentCardLast4 { get; set; }
    public string PaymentNameOnCard { get; set; }
    public string PaymentExpiry { get; set; }

    public string ShippingAddress { get; set; }

    public decimal TotalAmount { get; set; }

    public List<OrderItem> Items { get; set; } = new List<OrderItem>();
}
