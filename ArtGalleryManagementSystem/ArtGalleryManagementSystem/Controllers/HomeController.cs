using ArtGalleryManagementSystem.Data;
using ArtGalleryManagementSystem.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace ArtGalleryManagementSystem.Controllers
{
    public class HomeController : Controller

    {


        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly ApplicationDbContext _context;

        public HomeController(IWebHostEnvironment webHostEnvironment, ApplicationDbContext context)
        {
            _webHostEnvironment = webHostEnvironment;
            _context = context;
        }



        public IActionResult Index(int? categoryId)
        {
            var artworks = _context.Artworks
                .Include(a => a.Category)
                .OrderByDescending(a => a.SubmittedAt)
                .AsQueryable();

            if (categoryId != null)
            {
                artworks = artworks.Where(a => a.CategoryId == categoryId);
            }

            var categories = _context.Categories.ToList();

            // 🔥 Optional Abstract category (e.g., Abstract Arts has ID = 16)
            int abstractCategoryId = 16;

            var abstractSection = _context.Artworks
                .Include(a => a.Category)
                .Where(a => a.CategoryId == abstractCategoryId)
                .OrderByDescending(a => a.SubmittedAt)
                .Take(4)
                .ToList();

            var viewModel = new HomeViewModel
            {
                Artworks = artworks.ToList(),
                Categories = categories,
                SelectedCategoryId = categoryId,
                AbstractSection = abstractSection // 🔥 Add this to your ViewModel
            };

            return View(viewModel);
        }




        public IActionResult AboutUs()
        {
            return View();
        }


        [HttpGet]
        public IActionResult Contact()
        {
            var model = new ContactMessage();
            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> Contact(ContactMessage model)
        {
            if (ModelState.IsValid)
            {
                model.SubmittedAt = DateTime.Now;  // <-- Yeh line yahan add karo

                _context.ContactMessages.Add(model);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Your message has been sent!";
                return RedirectToAction("Contact");  // ya jis action/view pe redirect karna ho
            }

            return View(model);
        }


         



        public IActionResult PrivacyPolicy()
        {
            return View();
        }




        public IActionResult TermsOfService()
        {
            return View();
        }
    }
}