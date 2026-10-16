using E_project.ViewModels.Shared;
using Microsoft.AspNetCore.Mvc;

namespace E_project.Areas.Admin.Controllers
{
    // Temporary probe used to verify TASKS P1-09 on the running app (Admin layout, admin.css page
    // patterns, and the mobile drawer). It is removed as soon as those checks pass.
    [Area("Admin")]
    public class DevAdminProbeController : Controller
    {
        public IActionResult Index()
        {
            ViewData["Title"] = "Probe";
            ViewData["NewQueryCount"] = 3;
            ViewData["Breadcrumb"] = new List<BreadcrumbItem>
            {
                new("Dashboard", "/Admin/Dashboard"),
                new("Probe")
            };

            return View();
        }
    }
}
