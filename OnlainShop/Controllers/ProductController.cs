using Microsoft.AspNetCore.Mvc;
using OnlainShop.Models.Entities;
using OnlainShop.Models.Repositories;

namespace OnlainShop.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Index()
        {
            return View(ProductPepos.ProductList);
        }

        public IActionResult Info(int id)
        {
            Product Product = ProductPepos.ProductList.FirstOrDefault(x => x.Id == id);
            return View(Product);
        }
        public IActionResult AddToBasket(int id, int idprod)
        {
            Product Product = ProductPepos.ProductList.FirstOrDefault(x => x.Id == idprod);
            var user = UsersRepos.Users.FirstOrDefault(user => user.Id == id);
            var basket = user.Favourites;
            basket.AddProduct(Product);
            return RedirectToAction("Index");

        }

    }
}
