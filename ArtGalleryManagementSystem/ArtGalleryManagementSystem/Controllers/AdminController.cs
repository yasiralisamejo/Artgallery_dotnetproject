using ArtGalleryManagementSystem.Data;
using ArtGalleryManagementSystem.Models;
using ArtGalleryManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity; // ✅

namespace ArtGalleryManagementSystem.Controllers
{

    [Authorize(Roles = "Admin")]   
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public AdminController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        public async Task <IActionResult> Index()
        {
            int messageCount = await _context.ContactMessages.CountAsync();
            ViewBag.MessageCount = messageCount;

            return View();
        }

        public void EnsureDefaultCategories()
        {
            if (!_context.Categories.Any())
            {
                var defaultCategories = new List<Category>
        {
            new Category { Name = "Painting", CreatedAt = DateTime.Parse("2025-07-05 11:38:21") },
            new Category { Name = "Sculpture", CreatedAt = DateTime.Parse("2025-07-05 11:38:21") },
            new Category { Name = "Calligraphy", CreatedAt = DateTime.Parse("2025-07-05 11:38:21") },
            new Category { Name = "DrawingAnimals", CreatedAt = DateTime.Parse("2025-07-05 11:38:21") },
            new Category { Name = "Photography", CreatedAt = DateTime.Parse("2025-07-05 11:38:21") },
            new Category { Name = "AbstractArts", CreatedAt = DateTime.Parse("2025-07-05 19:22:42") },
            new Category { Name = "OilPaintings", CreatedAt = DateTime.Parse("2025-07-05 19:22:42") },
            new Category { Name = "Landscapes", CreatedAt = DateTime.Parse("2025-07-05 19:22:42") },
            new Category { Name = "LargeWork", CreatedAt = DateTime.Parse("2025-07-05 19:22:42") },
            new Category { Name = "AcrylicPainting", CreatedAt = DateTime.Parse("2025-07-05 19:22:42") },
            new Category { Name = "CuratedCollection", CreatedAt = DateTime.Parse("2025-07-05 19:22:42") },
            new Category { Name = "ModernArt", CreatedAt = DateTime.Parse("2025-07-05 19:22:42") },
            new Category { Name = "CapturedArt", CreatedAt = DateTime.Parse("2025-07-05 19:22:42") },
            new Category { Name = "Summer", CreatedAt = DateTime.Parse("2025-07-06 21:52:08") }
        };

                _context.Categories.AddRange(defaultCategories);
                _context.SaveChanges();
            }
        }



        // ✅ Step 1: Show category selection
        public IActionResult SelectCategory()
        {
            EnsureDefaultCategories(); // seed categories if table is empty

            var categories = _context.Categories.ToList();
            return View(categories); // This opens the sliding panel
        }

        [HttpPost]
        public IActionResult ConfirmCategory(int categoryId)
        {
            TempData["SelectedCategoryId"] = categoryId;
            return RedirectToAction("AddArtwork");
        }

        [HttpGet]
        public IActionResult AddArtwork()
        {
            if (TempData["SelectedCategoryId"] == null)
                return RedirectToAction("SelectCategory");

            TempData.Keep("SelectedCategoryId");

            var model = new ArtworkViewModel
            {
                CategoryId = Convert.ToInt32(TempData["SelectedCategoryId"]),
                Images = new List<IFormFile>()
            };

            return View(model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddArtwork(ArtworkViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (model.Images == null || model.Images.Count < 3)
            {
                ModelState.AddModelError("Images", "Please upload exactly 3 images.");
                return View(model);
            }

            string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images");
            Directory.CreateDirectory(uploadsFolder);

            List<string> imageUrls = new();
            foreach (var image in model.Images)
            {
                string ext = Path.GetExtension(image.FileName).ToLower();
                if (!(ext == ".jpg" || ext == ".jpeg" || ext == ".png") || image.Length > 2 * 1024 * 1024)
                {
                    ModelState.AddModelError("Images", "Each image must be JPG/PNG and ≤ 2MB.");
                    return View(model);
                }

                string uniqueFileName = $"{Guid.NewGuid()}{ext}";
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await image.CopyToAsync(stream);
                }

                imageUrls.Add("/images/" + uniqueFileName);
            }

            var artwork = new Artwork
            {
                Title = model.Title,
                Description = model.Description,
                ArtistName = model.ArtistName,
                Price = model.Price,
                CategoryId = model.CategoryId,
                ImageUrl_1 = imageUrls[0],
                ImageUrl_2 = imageUrls[1],
                ImageUrl_3 = imageUrls[2],
                CreatedAt = DateTime.Now,
                SubmittedAt = DateTime.Now
            };

            _context.Artworks.Add(artwork);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }


        // Optional pages
        //[Authorize(Roles = "Admin")] // Optional: Restrict to Admin role

        [HttpGet]
        public async Task<IActionResult> ManagePayments()
        {
            var payments = await _context.PaymentTransactions
                .OrderByDescending(p => p.PaymentDate)
                .ToListAsync();

            return View(payments); // Pass to the view
        }

        //[Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> ApprovePayment(int id)
        {
            var transaction = await _context.PaymentTransactions.FindAsync(id);
            if (transaction == null)
                return NotFound();

            transaction.Status = "Verified";
            transaction.IsAdminNotified = true;

            _context.PaymentTransactions.Update(transaction);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Payment approved successfully.";
            return RedirectToAction("ManagePayments");
        }





        public async Task<IActionResult> Notifications()
        {
            var messages = await _context.ContactMessages
                                         .OrderByDescending(m => m.SubmittedAt)
                                         .ToListAsync();

            var paymentNotifications = await _context.PaymentTransactions
                                          .Where(p => p.Status == "Pending" && !p.IsAdminNotified)
                                          .OrderByDescending(p => p.PaymentDate)
                                          .ToListAsync();

            var model = new AdminNotificationsViewModel
            {
                ContactMessages = messages,
                PendingPayments = paymentNotifications
            };

            return View(model);
        }

        public async Task<IActionResult> ContactMessages()
        {
            var messages = await _context.ContactMessages.ToListAsync();
            return View(messages);
        }


        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var newPayments = _context.PaymentTransactions
                .Count(p => !p.IsAdminNotified && p.Status == "Pending");

            ViewBag.NewPaymentsCount = newPayments;

            base.OnActionExecuting(context);
        }


        public IActionResult AccessDenied ()
        {
            return View("AccessDenied"); // Create a view to show access denied message
        }



        public async Task<IActionResult> SendNotifications()
        {
            var unnotifiedPayments = await _context.PaymentTransactions
                .Where(p => p.Status == "Pending" && !p.IsAdminNotified)
                .ToListAsync();

            // ✅ Mark all as notified
            foreach (var payment in unnotifiedPayments)
            {
                payment.IsAdminNotified = true;
            }

            await _context.SaveChangesAsync();

            return View("Notifications", new AdminNotificationsViewModel
            {
                ContactMessages = new List<ContactMessage>(), // or fetch if needed
                PendingPayments = unnotifiedPayments
            });

        }

    }


}
