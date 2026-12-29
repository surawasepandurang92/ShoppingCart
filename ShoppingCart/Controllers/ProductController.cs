using Microsoft.AspNetCore.Mvc;
using ShoppingCart.Models;

namespace ShoppingCart.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Show(int? id)
        {
            using var dbContext = new ShoppingCartContext();

            if (id.HasValue)
            {
                var productsCategory =
                    from product in dbContext.Products
                    where product.ProductCategory.CategoryId == id.Value
                    select product;

                return View(productsCategory.ToList());
            }

            return View(dbContext.Products.ToList());
        }
    }
}