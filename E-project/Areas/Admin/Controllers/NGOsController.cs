using Microsoft.AspNetCore.Mvc;

namespace E_project.Areas.Admin.Controllers
{
    // Temporary module stub used to verify the sidebar's current-item state for TASKS P1-09 (the real
    // NGOs module is P5-02). Removed with the probe as soon as the checks pass.
    [Area("Admin")]
    public class NGOsController : Controller
    {
        public IActionResult Index()
        {
            ViewData["Title"] = "NGOs";

            return View();
        }
    }
}
