using E_project.Data;
using E_project.Services;
using E_project.Services.Categories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace E_project.Areas.Admin.Controllers;

/// <summary>
/// The Admin Causes module (DESIGN 8.5; TASKS P5-03 adds its category actions). The causes list and form
/// arrive with P5-04 in this same controller; this task ships the cause categories page and its tabs.
/// The Admin guard is repeated from the dashboard (RULES Section 9.1): a guest is sent to Login and a
/// signed-in non-admin sees the approved 403 page.
/// </summary>
[Area("Admin")]
[Authorize(Roles = DbInitializer.AdminRole)]
public sealed class CausesController : CategoryAdminController
{
    public CausesController(ICategoryAdminService categories)
        : base(categories)
    {
    }

    protected override AdminCategoryKind Kind => AdminCategoryKind.Cause;

    protected override string ModuleName => "Causes";

    protected override string PageTitle => "Cause categories";

    protected override string UsageHeader => "Causes";

    protected override string TabsCurrent => "cause-categories";
}
