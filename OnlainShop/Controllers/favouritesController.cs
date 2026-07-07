using Microsoft.AspNetCore.Mvc;
using OnlainShop.Models.Repositories;

namespace OnlainShop.Controllers
{
    public class favouritesController : Controller
    {
        public IActionResult Index(int Id)
        {
            var user = UsersRepos.Users.FirstOrDefault(user => user.Id == Id);

            var favourites = user.Favourites;

            return View(favourites);
        }
       
    }
}
