using ArtGalleryManagementSystem.Data;
using ArtGalleryManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity; // ✅ Required
using ArtGalleryManagementSystem.Models;

[Authorize]
public class CartController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public CartController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> AddToCart(int id)
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var artwork = await _context.Artworks.FindAsync(id);
        if (artwork == null)
            return NotFound();

        var cartItem = new CartItem
        {
            ArtworkId = artwork.Id,
            Title = artwork.Title,
            Price = artwork.Price,
            ImageUrl_1 = artwork.ImageUrl_1 ?? "",
            ImageUrl_2 = artwork.ImageUrl_2 ?? "",   
            ImageUrl_3 = artwork.ImageUrl_3 ?? "",
            Quantity = 1,
            UserId = userId,
            CreatedAt = DateTime.Now
        };
        _context.CartItems.Add(cartItem);
        await _context.SaveChangesAsync();
        Console.WriteLine("ImageUrl_2: " + artwork.ImageUrl_2);


        TempData["Success"] = "Artwork added to cart!";
        return RedirectToAction("Index");
    }


    // ✅ View Cart
    [Authorize]
    public async Task<IActionResult> Index()
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        var cartItems = await _context.CartItems
            .Where(c => c.UserId == userId)
            .ToListAsync();

        return View(cartItems);
    }



    // 🔹 GET: Checkout (Display Cart Items + Form)

    [HttpGet]
    public IActionResult Checkout()
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
            return RedirectToAction("Login", "Account");

        var cartItems = _context.CartItems
            .Include(c => c.Artwork)
            .Where(c => c.UserId == userId && !c.IsOrdered)
            .ToList();

        if (!cartItems.Any())
            return RedirectToAction("Index", "Cart"); // Ya yahan koi "cart empty" page dikhayein

        var viewModel = new CheckoutViewModel
        {
            CartItems = cartItems,
            TotalAmount = cartItems.Sum(c => (c.Artwork?.Price ?? 0) * c.Quantity),
            BillingInfo = new BillingInfoViewModel(),
            PaymentInfo = new PaymentInfoViewModel(),
            ShowPaymentSection = true
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout(CheckoutViewModel model)
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
            return RedirectToAction("Login", "Account");

        var cartItems = await _context.CartItems
            .Include(c => c.Artwork)
            .Where(c => c.UserId == userId && !c.IsOrdered)
            .ToListAsync();

        if (!cartItems.Any())
        {
            ModelState.AddModelError("", "Your cart is empty.");
            return View(model);
        }

        if (!ModelState.IsValid)
        {
            // Refill cart and total amount on validation failure
            model.CartItems = cartItems;
            model.TotalAmount = cartItems.Sum(c => (c.Artwork?.Price ?? 0) * c.Quantity);
            model.ShowPaymentSection = true;

            return View(model);
        }

        // Extract last 4 digits of card number safely
        var cardNumberClean = model.PaymentInfo.CardNumber?.Replace(" ", "");
        string last4Digits = null;
        if (!string.IsNullOrEmpty(cardNumberClean) && cardNumberClean.Length >= 4)
            last4Digits = cardNumberClean.Substring(cardNumberClean.Length - 4);

        var order = new Order
        {
            UserId = userId,
            OrderDate = DateTime.Now,

            // Billing Info
            FirstName = model.BillingInfo.FirstName,
            LastName = model.BillingInfo.LastName,
            Address1 = model.BillingInfo.Address1,
            Address2 = model.BillingInfo.Address2,
            Country = model.BillingInfo.Country,
            City = model.BillingInfo.City,
            StateRegion = model.BillingInfo.StateRegion,
            ZipCode = model.BillingInfo.ZipCode,
            PhoneNumber = model.BillingInfo.PhoneNumber,
            Email = model.BillingInfo.Email,

            // Payment Info
            PaymentNameOnCard = model.PaymentInfo.NameOnCard,
            PaymentExpiry = model.PaymentInfo.Expiry,
            PaymentMethod = model.PaymentInfo.PaymentMethod,
            PaymentCardLast4 = last4Digits,

            ShippingAddress = $"{model.BillingInfo.Address1}, {model.BillingInfo.City}, {model.BillingInfo.Country}",
            TotalAmount = cartItems.Sum(item => (item.Artwork?.Price ?? 0) * item.Quantity),

            Items = cartItems.Select(item => new OrderItem
            {
                ArtworkId = item.ArtworkId,
                Title = item.Artwork.Title,
                Price = item.Artwork.Price,
                ImageUrl_1 = item.Artwork.ImageUrl_1,
                ImageUrl_2 = item.Artwork.ImageUrl_2,
                ImageUrl_3 = item.Artwork.ImageUrl_3,
                Quantity = item.Quantity,
                UserId = userId,
                CreatedAt = DateTime.Now
            }).ToList()
        };

        _context.Orders.Add(order);

        // Mark cart items as ordered
        foreach (var item in cartItems)
            item.IsOrdered = true;

        await _context.SaveChangesAsync();

        return RedirectToAction("OrderSuccess");
    }



    //[HttpPost]
    //[ValidateAntiForgeryToken]
    //public async Task<IActionResult> PlaceOrder(CheckoutViewModel model)
    //{
    //    var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
    //    if (string.IsNullOrEmpty(userId)) return RedirectToAction("Login", "Account");

    //    if (!ModelState.IsValid)
    //    {
    //        model.CartItems = await _context.CartItems.Where(c => c.UserId == userId).ToListAsync();
    //        model.ShowPaymentSection = true;
    //        return View("Checkout", model);
    //    }

    //    // Save order details and payment info to database
    //    var order = new Order
    //    {
    //        UserId = userId,
    //        FirstName = model.FirstName,
    //        LastName = model.LastName,
    //        Address1 = model.Address1,
    //        Address2 = model.Address2,
    //        Country = model.Country,
    //        City = model.City,
    //        StateRegion = model.StateRegion,
    //        ZipCode = model.ZipCode,
    //        PhoneNumber = model.PhoneNumber,
    //        Email = model.Email,
    //        PaymentCardNumber = model.CardNumber,
    //        PaymentNameOnCard = model.NameOnCard,
    //        PaymentExpiry = model.Expiry,
    //        PaymentCVV = model.CVV,
    //        OrderDate = DateTime.Now
    //    };


    //    _context.Orders.Add(order);
    //    await _context.SaveChangesAsync();

    //    // Clear user's cart or mark items as ordered etc.
    //    var cartItems = await _context.CartItems.Where(c => c.UserId == userId).ToListAsync();
    //    _context.CartItems.RemoveRange(cartItems);
    //    await _context.SaveChangesAsync();

    //    return RedirectToAction("OrderSuccess");
    //}

    // 4. OrderSuccess GET
    public IActionResult OrderSuccess()
    {
        return View();
    }


     





    public async Task<IActionResult> ConfirmPayment()
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(userId))
            return RedirectToAction("Login", "Account");

        var cartItems = await _context.CartItems
            .Where(c => c.UserId == userId)
            .ToListAsync();

        var model = new CheckoutViewModel
        {
            CartItems = cartItems
            // Optionally include shipping info if saved in session or DB
        };

        return View(model);
    }

    // ✅ Payment Confirmation



    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmPayment(PaymentTransaction model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var userId = _userManager.GetUserId(User);

        var cartItems = await _context.CartItems
            .Where(c => c.UserId == userId && !c.IsOrdered)
            .ToListAsync();

        if (!cartItems.Any())
        {
            ModelState.AddModelError("", "Your cart is empty.");
            return View(model);
        }

        var totalAmount = cartItems.Sum(c => c.Price * c.Quantity);

        var payment = new PaymentTransaction
        {
            UserId = userId,
            Amount = totalAmount,
            CardHolderName = model.CardHolderName,
            CardNumber = model.CardNumber,
            Expiry = model.Expiry,
            CVV = model.CVV,
            Status = "Pending",
            PaymentDate = DateTime.Now
        };

        _context.PaymentTransactions.Add(payment);

        // Mark cart items as ordered
        foreach (var item in cartItems)
            item.IsOrdered = true;

        await _context.SaveChangesAsync();

        return RedirectToAction("ThankYou");
    }

}
