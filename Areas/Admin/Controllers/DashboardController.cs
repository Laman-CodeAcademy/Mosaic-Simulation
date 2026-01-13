using Microsoft.AspNetCore.Mvc;

namespace mosaic_simulation3.Areas.Admin.Controllers;
[Area("Admin")]
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
