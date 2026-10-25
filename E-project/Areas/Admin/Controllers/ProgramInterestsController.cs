using System.Globalization;
using E_project.Data;
using E_project.Helpers;
using E_project.Services;
using E_project.Services.Interests;
using E_project.ViewModels.Admin;
using E_project.ViewModels.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace E_project.Areas.Admin.Controllers;

/// <summary>
/// The read-only Admin programme-interests list (DESIGN 8.14; TASKS P5-16): the programme filter, the
/// programme summary header with its interested-user count, and the paged table. The Admin guard is the
/// same as the other modules: a guest is sent to Login and a signed-in non-admin sees the approved 403 page.
/// <para>
/// There is no create, edit, delete, or approval action; DESIGN 8.14 approves no approval workflow, and
/// the page shows only the four approved columns.
/// </para>
/// </summary>
[Area("Admin")]
[Authorize(Roles = DbInitializer.AdminRole)]
public sealed class ProgramInterestsController : Controller
{
    private readonly IAdminProgramInterestService _interestService;

    public ProgramInterestsController(IAdminProgramInterestService interestService)
    {
        _interestService = interestService;
    }

    /// <summary>
    /// The interest list (DESIGN 8.14): the programme filter, the programme summary header, the paged
    /// table, and its pagination. The filter is read from the query string, so the page works without
    /// JavaScript.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Index(
        int? program,
        int page = 1,
        CancellationToken cancellationToken = default)
    {
        var programId = program is > 0 ? program : null;

        var listing = await _interestService.GetListingAsync(
            new AdminInterestQuery(programId, page),
            cancellationToken);

        SetPageMeta("Programme interests");

        var rows = listing.Page.Items
            .Select(row => new InterestListRowModel(
                row.ProgramName,
                row.NgoName,
                row.UserName,
                string.IsNullOrWhiteSpace(row.UserEmail) ? "Not provided" : row.UserEmail,
                string.IsNullOrWhiteSpace(row.PhoneNumber) ? "Not provided" : row.PhoneNumber,
                !string.IsNullOrWhiteSpace(row.PhoneNumber),
                PakistanTime.FormatDateTime(row.CreatedAtUtc)))
            .ToList();

        var indexUrl = Url.Action(nameof(Index), new { area = "Admin" }) ?? "/Admin/ProgramInterests";

        var programOptions = new List<InterestFilterChoice>
        {
            new(string.Empty, "All programmes", programId is null)
        };

        programOptions.AddRange(listing.Programs.Select(option => new InterestFilterChoice(
            option.Value.ToString(CultureInfo.InvariantCulture),
            option.Text,
            option.Value == programId)));

        var summary = new InterestSummaryModel(
            listing.Summary.ProgramLabel,
            listing.Summary.NgoName,
            listing.Summary.StartDate is DateOnly startDate
                ? DateRange(startDate, listing.Summary.EndDate)
                : null,
            listing.Summary.InterestedCount);

        var pagination = new PaginationModel(
            listing.Page.Page,
            listing.Page.TotalPages,
            number => Url.Action(nameof(Index), new
            {
                area = "Admin",
                program = programId,
                page = number
            }) ?? indexUrl);

        return View(new InterestListViewModel
        {
            FilterActionUrl = indexUrl,
            Filters = new InterestFiltersViewModel
            {
                Programs = programOptions,
                ClearUrl = indexUrl,
                HasActiveFilter = programId is not null
            },
            Summary = summary,
            Page = new PagedResult<InterestListRowModel>(
                rows,
                listing.Page.Page,
                listing.Page.PageSize,
                listing.Page.TotalCount),
            Pagination = pagination,
            ResultCountLabel = $"Showing {rows.Count} of {listing.Page.TotalCount} interests",
            ClearFiltersUrl = indexUrl,
            HasAnyInterest = listing.TotalInterestCount > 0
        });
    }

    /// <summary>
    /// Formats a programme's dates the way the Admin programme list does: "25 Oct 2026", or
    /// "03 Nov 2026 - 28 Nov 2026" for a range (DESIGN 8.6).
    /// </summary>
    private static string DateRange(DateOnly start, DateOnly? end) =>
        end is not DateOnly endDate || endDate == start
            ? PakistanTime.FormatDate(start)
            : $"{PakistanTime.FormatDate(start)} - {PakistanTime.FormatDate(endDate)}";

    /// <summary>Sets the page title and the Admin breadcrumb (DESIGN 9.9).</summary>
    private void SetPageMeta(string title)
    {
        ViewData["Title"] = title;
        ViewData["Breadcrumb"] = new[] { new BreadcrumbItem("Admin"), new BreadcrumbItem(title) };
    }
}
