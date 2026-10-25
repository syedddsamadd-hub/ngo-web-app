using System.Globalization;
using E_project.Data;
using E_project.Helpers;
using E_project.Services;
using E_project.Services.Users;
using E_project.ViewModels.Admin;
using E_project.ViewModels.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace E_project.Areas.Admin.Controllers;

/// <summary>
/// The read-only Admin Users list (DESIGN 8.12; TASKS P5-14): the six approved columns, the search, the
/// registered date range, and paging. It carries the Admin guard the dashboard established (RULES 9.1): a
/// guest is sent to Login and a signed-in non-admin sees the approved 403 page.
/// <para>
/// There is no create, edit, deactivate, or delete action, and the page never shows a password hash, a
/// security stamp, or a sign-in token (DESIGN 8.12).
/// </para>
/// </summary>
[Area("Admin")]
[Authorize(Roles = DbInitializer.AdminRole)]
public sealed class UsersController : Controller
{
    /// <summary>The HTML date value the filter form submits.</summary>
    private const string DateQueryFormat = "yyyy-MM-dd";

    private readonly IAdminUserService _userService;

    public UsersController(IAdminUserService userService)
    {
        _userService = userService;
    }

    /// <summary>
    /// The user list (DESIGN 8.12): the name/email/phone search, the registered date range, the paged table,
    /// and its pagination. Every filter is read from the query string, so the page works without JavaScript.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Index(
        string? q,
        string? from,
        string? to,
        int page = 1,
        CancellationToken cancellationToken = default)
    {
        var registeredFrom = ParseDate(from);
        var registeredTo = ParseDate(to);

        var listing = await _userService.GetListingAsync(
            new AdminUserQuery(q, registeredFrom, registeredTo, page),
            cancellationToken);

        SetPageMeta("Users");

        var rows = listing.Page.Items
            .Select(row => new UserListRowModel(
                row.FullName,
                string.IsNullOrWhiteSpace(row.Email) ? "Not provided" : row.Email,
                string.IsNullOrWhiteSpace(row.PhoneNumber) ? "Not provided" : row.PhoneNumber,
                !string.IsNullOrWhiteSpace(row.PhoneNumber),
                PakistanTime.FormatDate(row.CreatedAtUtc),
                row.DonationCount,
                row.ProfileComplete ? "Yes" : "No"))
            .ToList();

        var indexUrl = Url.Action(nameof(Index), new { area = "Admin" }) ?? "/Admin/Users";
        var clearFiltersUrl = Url.Action(nameof(Index), new { area = "Admin" });

        var fromValue = DateValue(listing.RegisteredFrom);
        var toValue = DateValue(listing.RegisteredTo);

        // Every removal URL keeps the other filter values, so dropping one chip never resets the rest.
        var activeFilters = new List<FilterChip>();

        if (listing.Search is not null)
        {
            activeFilters.Add(new FilterChip(
                $"Search: {listing.Search}",
                Url.Action(nameof(Index), new
                {
                    area = "Admin",
                    from = fromValue,
                    to = toValue
                }) ?? indexUrl));
        }

        if (listing.RegisteredFrom is DateOnly fromDate)
        {
            activeFilters.Add(new FilterChip(
                $"Registered from {PakistanTime.FormatDate(fromDate)}",
                Url.Action(nameof(Index), new
                {
                    area = "Admin",
                    q = listing.Search,
                    to = toValue
                }) ?? indexUrl));
        }

        if (listing.RegisteredTo is DateOnly toDate)
        {
            activeFilters.Add(new FilterChip(
                $"Registered until {PakistanTime.FormatDate(toDate)}",
                Url.Action(nameof(Index), new
                {
                    area = "Admin",
                    q = listing.Search,
                    from = fromValue
                }) ?? indexUrl));
        }

        var filterBar = new FilterBarModel(
            actionUrl: indexUrl,
            searchName: "q",
            searchValue: listing.Search,
            searchLabel: "Search users by name, email, or phone",
            searchPlaceholder: "Search by name, email, or phone",
            clearUrl: clearFiltersUrl,
            activeFilters: activeFilters,
            dateFields: new[]
            {
                new FilterDateField("from", "Registered from", fromValue),
                new FilterDateField("to", "Registered to", toValue)
            });

        var pagination = new PaginationModel(
            listing.Page.Page,
            listing.Page.TotalPages,
            number => Url.Action(nameof(Index), new
            {
                area = "Admin",
                q = listing.Search,
                from = fromValue,
                to = toValue,
                page = number
            }) ?? indexUrl);

        return View(new UserListViewModel
        {
            FilterBar = filterBar,
            Page = new PagedResult<UserListRowModel>(
                rows,
                listing.Page.Page,
                listing.Page.PageSize,
                listing.Page.TotalCount),
            Pagination = pagination,
            ResultCountLabel = $"Showing {rows.Count} of {listing.Page.TotalCount} users",
            ClearFiltersUrl = clearFiltersUrl,
            HasAnyUser = listing.TotalUserCount > 0
        });
    }

    /// <summary>
    /// Reads an HTML date value. A missing or malformed value is ignored (no date filter), the same way the
    /// other listing filters fall back rather than fail.
    /// </summary>
    private static DateOnly? ParseDate(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        return DateOnly.TryParseExact(
            value.Trim(),
            DateQueryFormat,
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out var date)
            ? date
            : null;
    }

    /// <summary>The value the date input echoes back, or <c>null</c> while the filter is unset.</summary>
    private static string? DateValue(DateOnly? date) =>
        date?.ToString(DateQueryFormat, CultureInfo.InvariantCulture);

    /// <summary>Sets the page title and the Admin breadcrumb (DESIGN 9.9).</summary>
    private void SetPageMeta(string title)
    {
        ViewData["Title"] = title;
        ViewData["Breadcrumb"] = new[] { new BreadcrumbItem("Admin"), new BreadcrumbItem(title) };
    }
}
