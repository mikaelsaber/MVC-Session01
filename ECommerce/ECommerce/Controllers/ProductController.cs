using ECommerce.Models;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Controllers
{
    public class ProductController : Controller
    {
        ///Product/Index
        public ViewResult Index()
        {
            return View();
        }
        public IActionResult GetProducts(int id)
        {
            if (id == 0)
                return NotFound();
            if (id == 1)
                return Ok();

            List<Product> products = new List<Product>
            {
                new Product(){Id=1,Name="P1"},
                new Product(){Id=1,Name="P1"},
                new Product(){Id=1,Name="P1"},
                new Product(){Id=1,Name="P1"},
            };
            return Json(products);
        }
        public RedirectToActionResult Redirect()
        {
            return RedirectToAction(nameof(GetProducts));
        }
        public ContentResult Content()
        {
            return Content("<h1> Hello from Content Result </h1>","text/html");
        }
        public RedirectResult RedirectFacebook()
        {
            return Redirect("https://www.facebook.com/");
        }
    }
}
