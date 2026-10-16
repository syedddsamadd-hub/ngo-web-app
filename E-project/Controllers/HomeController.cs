using E_project.ViewModels.Shared;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace E_project.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        // The friendly system page (DESIGN 6.15). UseStatusCodePagesWithReExecute calls this with
        // ?statusCode=<code> for 4xx and 503 responses; the production exception handler re-executes the
        // same path and sets the exception feature, which means 500. A request without either falls back
        // to the 404 page. No technical detail is ever exposed.
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error(int? statusCode)
        {
            var isUnhandledException = HttpContext.Features.Get<IExceptionHandlerFeature>() is not null;

            // DESIGN 6.15: "The Admin area uses the same pages inside its own layout." The re-executed
            // path is the only clue left after the rewrite, so it is read from the status-code or the
            // exception feature, and the Admin area prefix decides which layout the view asks for.
            var originalPath = HttpContext.Features.Get<IStatusCodeReExecuteFeature>()?.OriginalPath
                ?? HttpContext.Features.Get<IExceptionHandlerPathFeature>()?.Path;

            ViewData["UseAdminLayout"] = originalPath is not null
                && originalPath.StartsWith("/Admin", StringComparison.OrdinalIgnoreCase);

            return View("Error", SystemPageModel.ForStatus(isUnhandledException ? 500 : statusCode ?? 404));
        }
    }
}
