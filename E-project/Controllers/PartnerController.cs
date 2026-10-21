using E_project.Services;
using E_project.ViewModels.Partners;
using E_project.ViewModels.Shared;
using Microsoft.AspNetCore.Mvc;

namespace E_project.Controllers;

/// <summary>
/// The public Our Partners page (DESIGN 6.14; ARCHITECTURE Section 27). It lists the active corporate
/// partners with a partnership-type filter, and it is a normal GET page, so every control works without
/// JavaScript. The approved public URL is <c>/Partner</c>, the target the shared navbar and footer
/// already use.
/// </summary>
public class PartnerController : Controller
{
    private readonly IPartnerService _partnerService;

    public PartnerController(IPartnerService partnerService)
    {
        _partnerService = partnerService;
    }

    /// <summary>
    /// Lists the active partners with the type filter (DESIGN 6.14): the page header, the filter chips,
    /// the partner grid, and the become-a-partner band. An unknown type falls back to "All".
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Index(string? type, CancellationToken cancellationToken = default)
    {
        var listing = await _partnerService.GetListingAsync(type, cancellationToken);

        // Every destination is built here from routing, so the view never guesses a URL. The unfiltered
        // chip drops the whole query string, and an unknown type never appears as a selected chip.
        string UrlFor(string? typeName) => typeName is null
            ? Url.Action(nameof(Index), "Partner") ?? "/Partner"
            : Url.Action(nameof(Index), "Partner", new { type = typeName })
                ?? $"/Partner?type={Uri.EscapeDataString(typeName)}";

        var chips = new List<PartnerTypeChipModel>
        {
            new("All", UrlFor(null), listing.SelectedType is null)
        };

        chips.AddRange(listing.Types.Select(name => new PartnerTypeChipModel(
            name,
            UrlFor(name),
            string.Equals(name, listing.SelectedType, StringComparison.Ordinal))));

        var partners = listing.Partners
            .Select(partner => new PartnerCardModel(
                partner.Name,
                partner.LogoUrl,
                partner.WebsiteUrl,
                partner.Description,
                partner.PartnershipType))
            .ToList();

        var viewModel = new PartnerListViewModel
        {
            Header = new PageHeaderModel(
                "Our Partners",
                "Companies and organisations that help Give-AID reach more people.",
                new[]
                {
                    new BreadcrumbItem("Home", Url.Action("Index", "Home")),
                    new BreadcrumbItem("Our Partners")
                }),

            TypeChips = chips,

            Partners = partners,

            // DESIGN 6.14 approves exactly one empty-state sentence, so it is used as the heading and no
            // second line is invented.
            EmptyState = partners.Count == 0
                ? new EmptyStateModel("Our partners will appear here soon.", IconKey: "ngo")
                : null,

            RaiseQueryUrl = HelpQueryUrl()
        };

        return View(viewModel);
    }

    /// <summary>The Help Centre query form with the design's anchor (DESIGN 6.14).</summary>
    private string HelpQueryUrl() =>
        string.Concat(Url.Action("Index", "Help") ?? "/Help", "#raise-query");
}
