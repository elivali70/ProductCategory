using Microsoft.AspNetCore.Mvc;

namespace ProductCategory.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
