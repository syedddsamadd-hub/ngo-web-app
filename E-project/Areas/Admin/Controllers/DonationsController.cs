using System.Globalization;
using E_project.Data;
using E_project.Helpers;
using E_project.Services;
using E_project.Services.Donations;
using E_project.ViewModels.Admin;
using E_project.ViewModels.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace E_project.Areas.Admin.Controllers;

/// <summary>
/// The read-only Admin donations list (DESIGN 8.13; TASKS P5-15): the status, NGO, cause, and date
/// filters, the totals row, and the paged table. The Admin guard is the same as the other modules: a guest
/// is sent to Login and a signed-in non-admin sees the approved 403 page.
/// <para>
/// There is no create, edit, or delete action and no CSV export, and the page shows only the eight
/// approved columns. Card data is validated and discarded by the donation form, so it does not exist in
/// storage and can never be listed here.
/// </para>
/// </summary>
[Area("Admin")]
[Authorize(Roles = DbInitializer.AdminRole)]
public sealed class DonationsController : Controller
{
    private const string StatusAll = "all";
    private const string StatusSuccess = "success";
    private const string StatusPending = "pending";
    private const string StatusFailed = "failed";

    /// <summary>The HTML date value the filter form submits.</summary>
    private const string DateQueryFormat = "yyyy-MM-dd";

    private readonly IAdminDonationService _donationService;

    public DonationsController(IAdminDonationService donationService)
    {
        _donationService = donationService;
    }

    /// <summary>
    /// The donation list (DESIGN 8.13): the four approved filters, the totals for the successful rows in
    /// the same read, the paged table, and its pagination. Every filter is read from the query string, so
    /// the page works without JavaScript.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Index(
        string? status,
        int? ngo,
        int? cause,
        string? from,
        string? to,
        int page = 1,
        CancellationToken cancellationToken = default)
    {
        var filter = ParseStatus(status);
        var ngoId = ngo is > 0 ? ngo : null;
        var causeId = cause is > 0 ? cause : null;
        var fromDate = ParseDate(from);
        var toDate = ParseDate(to);

        var listing = await _donationService.GetListingAsync(
            new AdminDonationQuery(filter, ngoId, causeId, fromDate, toDate, page),
            cancellationToken);

        SetPageMeta("Donations");

        var rows = listing.Page.Items
            .Select(row => new DonationListRowModel(
                PakistanTime.FormatDateTime(row.CreatedAtUtc),
                row.IsAnonymous ? "Anonymous" : row.DonorName,
                row.IsAnonymous,
                row.CauseName,
                row.NgoName,
                Money.Format(row.Amount),
                "Card (demo)",
                StatusBadges.ForDonation(row.Status),
                row.TransactionReference))
            .ToList();

        var statusValue = StatusValue(filter);
        var fromValue = DateValue(fromDate);
        var toValue = DateValue(toDate);

        var indexUrl = Url.Action(nameof(Index), new { area = "Admin" }) ?? "/Admin/Donations";

        // Every removal URL keeps the other filters, so dropping one chip never resets the rest.
        var removeStatusUrl = Url.Action(nameof(Index), new
        {
            area = "Admin",
            ngo = ngoId,
            cause = causeId,
            from = fromValue,
            to = toValue
        }) ?? indexUrl;

        var removeNgoUrl = Url.Action(nameof(Index), new
        {
            area = "Admin",
            status = statusValue,
            cause = causeId,
            from = fromValue,
            to = toValue
        }) ?? indexUrl;

        var removeCauseUrl = Url.Action(nameof(Index), new
        {
            area = "Admin",
            status = statusValue,
            ngo = ngoId,
            from = fromValue,
            to = toValue
        }) ?? indexUrl;

        var removeFromUrl = Url.Action(nameof(Index), new
        {
            area = "Admin",
            status = statusValue,
            ngo = ngoId,
            cause = causeId,
            to = toValue
        }) ?? indexUrl;

        var removeToUrl = Url.Action(nameof(Index), new
        {
            area = "Admin",
            status = statusValue,
            ngo = ngoId,
            cause = causeId,
            from = fromValue
        }) ?? indexUrl;

        var activeFilters = new List<FilterChip>();

        if (filter != AdminDonationFilter.All)
        {
            activeFilters.Add(new FilterChip($"Status: {StatusLabel(filter)}", removeStatusUrl));
        }

        if (ngoId is int selectedNgo)
        {
            activeFilters.Add(new FilterChip(
                $"NGO: {OptionText(listing.Ngos, selectedNgo)}",
                removeNgoUrl));
        }

        if (causeId is int selectedCause)
        {
            activeFilters.Add(new FilterChip(
                $"Cause: {OptionText(listing.Causes, selectedCause)}",
                removeCauseUrl));
        }

        if (fromDate is DateOnly fromDay)
        {
            activeFilters.Add(new FilterChip($"From {PakistanTime.FormatDate(fromDay)}", removeFromUrl));
        }

        if (toDate is DateOnly toDay)
        {
            activeFilters.Add(new FilterChip($"Until {PakistanTime.FormatDate(toDay)}", removeToUrl));
        }

        var pagination = new PaginationModel(
            listing.Page.Page,
            listing.Page.TotalPages,
            number => Url.Action(nameof(Index), new
            {
                area = "Admin",
                status = statusValue,
                ngo = ngoId,
                cause = causeId,
                from = fromValue,
                to = toValue,
                page = number
            }) ?? indexUrl);

        return View(new DonationListViewModel
        {
            FilterActionUrl = indexUrl,
            Filters = new DonationFiltersViewModel
            {
                Statuses = BuildStatusChoices(filter),
                Ngos = BuildOptionChoices("All NGOs", listing.Ngos, ngoId),
                Causes = BuildOptionChoices("All causes", listing.Causes, causeId),
                FromValue = fromValue,
                ToValue = toValue,
                ClearUrl = indexUrl,
                Chips = activeFilters
            },
            Totals = new DonationTotalsModel(
                listing.Totals.SuccessfulCount,
                Money.Format(listing.Totals.SuccessfulAmount)),
            Page = new PagedResult<DonationListRowModel>(
                rows,
                listing.Page.Page,
                listing.Page.PageSize,
                listing.Page.TotalCount),
            Pagination = pagination,
            ResultCountLabel = $"Showing {rows.Count} of {listing.Page.TotalCount} donations",
            ClearFiltersUrl = indexUrl,
            HasAnyDonation = listing.TotalDonationCount > 0
        });
    }

    /// <summary>The three status choices plus "All statuses" (DESIGN 8.13).</summary>
    private static IReadOnlyList<DonationFilterChoice> BuildStatusChoices(AdminDonationFilter filter) =>
        new List<DonationFilterChoice>
        {
            new(StatusAll, "All statuses", filter == AdminDonationFilter.All),
            new(StatusSuccess, "Success", filter == AdminDonationFilter.Success),
            new(StatusPending, "Pending", filter == AdminDonationFilter.Pending),
            new(StatusFailed, "Failed", filter == AdminDonationFilter.Failed)
        };

    /// <summary>One "all" choice followed by every stored option, with the current one selected.</summary>
    private static IReadOnlyList<DonationFilterChoice> BuildOptionChoices(
        string allText,
        IReadOnlyList<AdminDonationOption> options,
        int? selectedId)
    {
        var choices = new List<DonationFilterChoice>
        {
            new(string.Empty, allText, selectedId is null)
        };

        choices.AddRange(options.Select(option => new DonationFilterChoice(
            option.Value.ToString(CultureInfo.InvariantCulture),
            option.Text,
            option.Value == selectedId)));

        return choices;
    }

    /// <summary>The stored name of a selected option, used by its filter chip.</summary>
    private static string OptionText(IReadOnlyList<AdminDonationOption> options, int id) =>
        options.FirstOrDefault(option => option.Value == id)?.Text ?? "Unknown";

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

    /// <summary>Maps the query-string status value; an unknown value falls back to All.</summary>
    private static AdminDonationFilter ParseStatus(string? status) =>
        status?.Trim().ToLowerInvariant() switch
        {
            StatusSuccess => AdminDonationFilter.Success,
            StatusPending => AdminDonationFilter.Pending,
            StatusFailed => AdminDonationFilter.Failed,
            _ => AdminDonationFilter.All
        };

    /// <summary>The query-string value of a status filter.</summary>
    private static string StatusValue(AdminDonationFilter filter) => filter switch
    {
        AdminDonationFilter.Success => StatusSuccess,
        AdminDonationFilter.Pending => StatusPending,
        AdminDonationFilter.Failed => StatusFailed,
        _ => StatusAll
    };

    /// <summary>The label of a status filter, used by its chip.</summary>
    private static string StatusLabel(AdminDonationFilter filter) => filter switch
    {
        AdminDonationFilter.Success => "Success",
        AdminDonationFilter.Pending => "Pending",
        AdminDonationFilter.Failed => "Failed",
        _ => "All statuses"
    };

    /// <summary>Sets the page title and the Admin breadcrumb (DESIGN 9.9).</summary>
    private void SetPageMeta(string title)
    {
        ViewData["Title"] = title;
        ViewData["Breadcrumb"] = new[] { new BreadcrumbItem("Admin"), new BreadcrumbItem(title) };
    }
}
