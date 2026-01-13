using Microsoft.AspNetCore.Mvc;

namespace MrFix.Admin.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            ViewData["Title"] = "Dashboard";
            return View();
        }
    }
}
