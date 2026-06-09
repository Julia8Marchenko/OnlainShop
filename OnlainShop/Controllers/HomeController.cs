using Microsoft.AspNetCore.Mvc;
using OnlainShop.Models;
using System.Diagnostics;

namespace OnlainShop.Controllers
{
    public class HomeController : Controller
    {
        public String Index()
        {
            string products;
            foreach (var line in ProductsRepos.Products)
                products += line + "\n";
            return products;
        }
    }
}
