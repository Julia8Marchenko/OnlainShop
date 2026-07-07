using Microsoft.AspNetCore.Mvc;

namespace OnlainShop.Controllers
{
    public class UserController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
