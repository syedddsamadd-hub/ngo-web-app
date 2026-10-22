using E_project.Data;
using E_project.Services;
using E_project.Services.Categories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace E_project.Areas.Admin.Controllers;

/// <summary>
/// The Admin Programmes module (DESIGN 8.5; TASKS P5-03 adds its category actions). The programmes list
/// and form arrive with P5-06 in this same controller; this task ships the programme categories page.
/// The Admin guard is repeated from the dashboard (RULES Section 9.1): a guest is sent to Login and a
/// signed-in non-admin sees the approved 403 page.
/// </summary>
[Area("Admin")]
[Authorize(Roles = DbInitializer.AdminRole)]
public sealed class ProgramsController : CategoryAdminController
{
    public ProgramsController(ICategoryAdminService categories)
        : base(categories)
    {
    }

    protected override AdminCategoryKind Kind => AdminCategoryKind.Program;

    protected override string ModuleName => "Programmes";

    protected override string PageTitle => "Programme categories";

    protected override string UsageHeader => "Programmes";

    protected override string TabsCurrent => "program-categories";
}
