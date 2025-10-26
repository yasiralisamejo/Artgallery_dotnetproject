using Microsoft.AspNetCore.Mvc;

namespace ArtGalleryManagementSystem.Controllers
{
    public class CustomerController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult CustomerDashboard()
        {
            return View();
        }
        public IActionResult Gallery()
        {
            return View();
        }
        public IActionResult Profile()
        {
            return View();
        }
    }
}
