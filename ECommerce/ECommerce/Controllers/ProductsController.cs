using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Controllers
{
    public class ProductsController : Controller
    {
        //https://localhost/Products/Index
        public IActionResult Index()
        {
            return View();
        }
    }
}
