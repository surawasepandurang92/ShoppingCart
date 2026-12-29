using Microsoft.AspNetCore.Mvc;
using ShoppingCart.Models;

namespace ShoppingCart.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Index()
        {
            using var dbContext = new ShoppingCartContext();

            var products = dbContext.Products.ToList();

            return View(products);
        }
    }
}