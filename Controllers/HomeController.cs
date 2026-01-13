using Microsoft.AspNetCore.Mvc;

namespace mosaic_simulation3.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
