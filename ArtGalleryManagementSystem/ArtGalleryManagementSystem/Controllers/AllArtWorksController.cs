using ArtGalleryManagementSystem.Data;
using ArtGalleryManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ArtGalleryManagementSystem.Controllers
{
    public class AllArtWorksController : Controller
    {
        private readonly ApplicationDbContext _context;
       

        // ✅ Constructor Injection
        public AllArtWorksController(ApplicationDbContext context)
        {
            _context = context;
        }


        public IActionResult Index(int? categoryId)
        {
            var artworks = _context.Artworks
                .Include(a => a.Category)
                .Where(a => !categoryId.HasValue || a.CategoryId == categoryId)
                .ToList();

            var categories = _context.Categories.ToList();

            var viewModel = new GalleryViewModel
            {
                Artworks = artworks,
                Categories = categories,
                SelectedCategoryId = categoryId
            };
            return View ( viewModel);
        } 
        public IActionResult Painting()
        {
            var paintings = _context.Artworks
                .Include(a => a.Category)
                .Where(a => a.Category.Name == "Painting")
                .ToList();

            return View(paintings);
        }


        public IActionResult Summer()
        {
            var summer = _context.Artworks
                .Include (a => a.Category)
                 .Where(a => a.Category.Name == "Summer")
                 .ToList();

            return View(summer);
        }

        public IActionResult Photography()
        {
            var photography = _context.Artworks
                .Include(a => a.Category)
                .Where(a => a.Category.Name == "Photography")
                .ToList();

            //return View("Index", (photography, _context.Categories.ToList()));
            return View (photography );
        }

        public IActionResult Prints()
        {
            var prints = _context.Artworks
                .Include(a => a.Category)
                .Where(a => a.Category.Name == "Prints")
                .ToList();

            return View( prints );
        }


        public IActionResult AbstractArts()
        {
            var abstractArt = _context.Artworks
              .Include(a => a.Category)
              .Where(a => a.Category.Name == "AbstractArts")
              .ToList();

            return View(abstractArt);
        }
        public IActionResult OilPaintings()
        {
            var OilPaintingst = _context.Artworks
                 .Include(a => a.Category)
                 .Where(a => a.Category.Name == "OilPaintings")
                 .ToList();

            return View(OilPaintingst);  // <-- corrected variable name here
        }


        public IActionResult Landscapes()
        {
            var Landscapes = _context.Artworks
             .Include(a => a.Category)
             .Where(a => a.Category.Name == "Landscapes")
             .ToList();
            return View(Landscapes);
        }
            public IActionResult LargeWork()
        {
            var largeWork = _context.Artworks
             .Include(a => a.Category)
             .Where(a => a.Category.Name == "LargeWork")
             .ToList();
            return View(largeWork);
        }

            public IActionResult AcrylicPainting()
        {
            var acrylicPainting = _context.Artworks
              .Include(a => a.Category)
              .Where(a => a.Category.Name == "ScrylicPaintin")
              .ToList();
            return View(acrylicPainting);
        }

        

            public IActionResult CuratedCollection()
        {
            var curatedCollection = _context.Artworks
              .Include(a => a.Category)
              .Where(a => a.Category.Name == "CuratedCollection")
              .ToList();
            return View(curatedCollection);
        }

        public IActionResult ModernArt()
        {
            var modernArt = _context.Artworks
             .Include(a => a.Category)
             .Where(a => a.Category.Name == "ModernArt")
             .ToList();
            return View(modernArt);
        }

        public IActionResult CapturedArt()
        {
            var capturedArt = _context.Artworks
              .Include(a => a.Category)
              .Where(a => a.Category.Name == "CapturedArt")
              .ToList();
            return View(capturedArt);
        }
        public IActionResult Sculpture()
        {
            var Sculpture = _context.Artworks
              .Include(a => a.Category)
              .Where(a => a.Category.Name == "Sculpture")
              .ToList();
            return View(Sculpture);



        }
        public IActionResult Calligraphy()
        {
            var callighraphy = _context.Artworks
                .Include (a => a.Category)
                .Where(a => a.Category.Name == "Calligraphy")
                .ToList();
            return View(callighraphy);
        }




        [Route("AllArtWorks/Drawing (Animals)")]
        public IActionResult drawinganimals()
        {
            var artworks = _context.Artworks
                .Include(a => a.Category)
                .Where(a => a.Category.Name == "Drawing (Animals)")
                .ToList();

            var viewModel = new GalleryViewModel
            {
                Artworks = artworks,
                Categories = _context.Categories.ToList(),
                SelectedCategoryId = artworks.FirstOrDefault()?.CategoryId
            };

            return View( viewModel); // ✅ CORRECT
        }





        [HttpPost]
        [ValidateAntiForgeryToken]
        [HttpPost]
        public IActionResult BackAndRemove(int cartItemId, int categoryId)
        {
            var item = _context.CartItems.FirstOrDefault(c => c.Id == cartItemId);
            if (item != null)
            {
                _context.CartItems.Remove(item);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }



















































    }




}




