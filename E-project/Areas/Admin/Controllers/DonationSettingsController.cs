using E_project.Data;
using E_project.Services;
using E_project.Services.DonationSettings;
using E_project.ViewModels.Admin;
using E_project.ViewModels.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace E_project.Areas.Admin.Controllers;

/// <summary>
/// The Admin Donation settings page (DESIGN 8.5; TASKS P5-05): the quick amount buttons and the two limits,
/// as one small form. The donation page and the cause details page already read this record, so saving here
/// changes both without another write path. The Admin guard is the one the dashboard established (RULES
/// Section 9.1).
/// </summary>
[Area("Admin")]
[Authorize(Roles = DbInitializer.AdminRole)]
public sealed class DonationSettingsController : Controller
{
    private readonly IAdminDonationSettingsService _settingsService;

    public DonationSettingsController(IAdminDonationSettingsService settingsService)
    {
        _settingsService = settingsService;
    }

    /// <summary>The settings form, filled from the single stored record.</summary>
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var settings = await _settingsService.GetAsync(cancellationToken);

        SetPageMeta();
        return View(ToForm(settings));
    }

    /// <summary>
    /// Saves the settings. The amount list and the two limits are validated by the page model before
    /// anything is written; a successful save returns to the form with a toast (post/redirect/get).
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Index(
        DonationSettingsViewModel form,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return IndexPage(form);
        }

        await _settingsService.SaveAsync(
            new AdminDonationSettingsInput(form.MinAmount, form.MaxAmount, form.ParsePresets()),
            cancellationToken);

        TempData["DonationSettingsSaved"] = "The donation settings were updated.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>Re-renders the form after a failed submit, with what the Admin entered.</summary>
    private IActionResult IndexPage(DonationSettingsViewModel form)
    {
        SetPageMeta();
        return View(nameof(Index), form);
    }

    /// <summary>Copies the stored record into the form.</summary>
    private static DonationSettingsViewModel ToForm(AdminDonationSettings settings) => new()
    {
        MinAmount = settings.MinAmount,
        MaxAmount = settings.MaxAmount,
        PresetAmountsText = string.Join(", ", settings.PresetAmounts),
        UpdatedAtUtc = settings.UpdatedAtUtc
    };

    /// <summary>Sets the page title and the Admin breadcrumb (DESIGN 9.9).</summary>
    private void SetPageMeta()
    {
        ViewData["Title"] = "Donation settings";
        ViewData["Breadcrumb"] = new[]
        {
            new BreadcrumbItem("Admin"),
            new BreadcrumbItem("Donation settings")
        };
    }
}
