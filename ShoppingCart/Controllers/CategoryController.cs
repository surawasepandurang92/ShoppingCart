using Microsoft.AspNetCore.Mvc;
using ShoppingCart.Models;

namespace ShoppingCart.Controllers
{
    public class CategoryController : Controller
    {
        public IActionResult Show()
        {
            using var db = new ShoppingCartContext();

            var categories = db.Categories.ToList();

            return View(categories);
        }
    }
}