using Microsoft.AspNetCore.Mvc;
using OnlainShop.Models.Entities;

namespace OnlainShop.Controllers
{
    public class ProfileController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Authorization()
        {
            return View();
        }

        public IActionResult Profile()
        {
            return View();
        }
    }
}
