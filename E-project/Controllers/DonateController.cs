using E_project.Helpers;
using E_project.Models;
using E_project.Services;
using E_project.Services.Donations;
using E_project.ViewModels.Donations;
using E_project.ViewModels.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using DonationPaymentMethod = E_project.Models.PaymentMethod;

namespace E_project.Controllers;

/// <summary>
/// The dummy donation flow (ARCHITECTURE Section 14; PRD Section 9; DESIGN 6.12). Only signed-in users
/// donate: the controller is <c>[Authorize]</c>, so a guest is sent to Login with this page as the local
/// return URL. Card values are passed to <see cref="IDonationService"/> and are never stored, logged, or
/// echoed back by this controller; a successful POST redirects to the result (post/redirect/get), and a
/// result belongs to its owner only.
/// </summary>
[Authorize]
public class DonateController : Controller
{
    private readonly IDonationService _donationService;
    private readonly UserManager<ApplicationUser> _userManager;

    public DonateController(
        IDonationService donationService,
        UserManager<ApplicationUser> userManager)
    {
        _donationService = donationService;
        _userManager = userManager;
    }

    /// <summary>
    /// The donation form (DESIGN 6.12). Without a cause the page shows the category and cause selects;
    /// with one it shows the compact cause summary row. A cause that is missing or inactive is a 404, the
    /// same state the cause page uses, so a dead link cannot open a half-filled form.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Create(
        int? causeId,
        decimal? amount,
        CancellationToken cancellationToken = default)
    {
        var form = await BuildFormAsync(causeId, amount, cancellationToken);

        if (causeId is not null && form.Cause is null)
        {
            return NotFound();
        }

        return View(form);
    }

    /// <summary>
    /// Validates and records the demo donation (RULES Section 15: never trust client payment status) and
    /// redirects to the result page. A rejected attempt writes nothing and returns the form with the
    /// service's field messages; a created one is read back by the result action for its owner only.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create(DonationFormViewModel model, CancellationToken cancellationToken = default)
    {
        var userId = _userManager.GetUserId(User);
        if (userId is null)
        {
            return Challenge();
        }

        var attempt = await _donationService.DonateAsync(
            new DonationRequest(
                model.CauseId,
                model.Amount ?? 0m,
                // An unset or tampered value stays an undefined enum member, which the service rejects.
                model.PaymentMethod ?? (DonationPaymentMethod)0,
                model.CardNumber ?? string.Empty,
                model.CardholderName ?? string.Empty,
                model.Expiry ?? string.Empty,
                model.Cvv ?? string.Empty,
                model.IsAnonymous,
                userId),
            cancellationToken);

        if (attempt.Status == DonationAttemptStatus.Created)
        {
            return RedirectToAction(nameof(Result), new { id = attempt.DonationId });
        }

        foreach (var error in attempt.Errors)
        {
            ModelState.AddModelError(error.Key, error.Value);
        }

        var form = await BuildFormAsync(model.CauseId, model.Amount, cancellationToken);
        CopyPostedValues(model, form);

        return View(form);
    }

    /// <summary>
    /// One donation result (DESIGN 6.12). It is loaded for the signed-in owner only, so another user's
    /// donation answers 404 (RULES Section 15), and it stays readable after the cause is deactivated.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Result(int id, CancellationToken cancellationToken = default)
    {
        var userId = _userManager.GetUserId(User);
        if (userId is null)
        {
            return Challenge();
        }

        var receipt = await _donationService.GetReceiptAsync(id, userId, cancellationToken);
        if (receipt is null)
        {
            return NotFound();
        }

        var causeUrl = Url.Action("Details", "Cause", new { id = receipt.CauseId })
            ?? $"/Cause/Details/{receipt.CauseId}";
        var ngoUrl = Url.Action("Details", "Ngo", new { id = receipt.NgoId })
            ?? $"/Ngo/Details/{receipt.NgoId}";
        var myDonationsUrl = Url.Action("Donations", "MyAccount") ?? "/MyAccount/Donations";
        var donateAgainUrl = Url.Action("Create", "Donate", new
        {
            causeId = receipt.CauseId,
            amount = receipt.Amount
        }) ?? $"/Donate/Create?causeId={receipt.CauseId}&amount={receipt.Amount}";
        var raiseQueryUrl = Url.Action("Index", "Contact") ?? "/Contact";

        var firstName = receipt.UserFullName
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .FirstOrDefault();

        var viewModel = new DonationResultViewModel
        {
            DonationId = receipt.Id,
            Status = receipt.Status,
            Heading = receipt.Status switch
            {
                // The approved success heading greets the donor, except when they gave anonymously.
                DonationStatus.Success => receipt.IsAnonymous || string.IsNullOrEmpty(firstName)
                    ? "Thank you for your donation"
                    : $"Thank you, {firstName}!",
                DonationStatus.Pending => "Your payment is pending",
                _ => "Payment could not be completed"
            },
            DocumentTitle = receipt.Status switch
            {
                DonationStatus.Success => "Thank you for your donation",
                DonationStatus.Pending => "Payment pending",
                _ => "Payment failed"
            },
            Message = receipt.Status switch
            {
                // DESIGN 6.12 asks for a plain, demo-friendly reason; the wording is a placeholder
                // until the owner approves error copy (TASKS Section 4).
                DonationStatus.Failed => "The demo payment was declined. No money was charged.",
                DonationStatus.Pending =>
                    "Your demo payment is pending. You can check its status under My donations.",
                _ => null
            },
            Reference = receipt.Reference,
            Amount = receipt.Amount,
            CauseName = receipt.CauseName,
            CauseUrl = causeUrl,
            NgoName = receipt.NgoName,
            NgoUrl = ngoUrl,
            CreatedAtUtc = receipt.CreatedAtUtc,
            ConfirmationEmail = receipt.Status == DonationStatus.Success ? receipt.UserEmail : null,
            PrimaryActionLabel = receipt.Status == DonationStatus.Failed ? "Try again" : "View my donations",
            PrimaryActionUrl = receipt.Status == DonationStatus.Failed ? donateAgainUrl : myDonationsUrl,
            SecondaryActionLabel = receipt.Status switch
            {
                DonationStatus.Success => "Donate again",
                DonationStatus.Failed => "Raise a query",
                _ => null
            },
            SecondaryActionUrl = receipt.Status switch
            {
                DonationStatus.Success => donateAgainUrl,
                DonationStatus.Failed => raiseQueryUrl,
                _ => null
            }
        };

        return View(viewModel);
    }

    /// <summary>
    /// Builds the form with the settings, the cause choices, and the chosen cause. The amount defaults to
    /// the first preset (DESIGN 6.12) unless the cause page already passed one.
    /// </summary>
    private async Task<DonationFormViewModel> BuildFormAsync(
        int? causeId,
        decimal? amount,
        CancellationToken cancellationToken)
    {
        var settings = await _donationService.GetSettingsAsync(cancellationToken);
        var options = await _donationService.GetCauseOptionsAsync(cancellationToken);

        var selected = causeId is { } id
            ? options.FirstOrDefault(option => option.Id == id)
            : null;

        var groups = options
            .GroupBy(option => new { option.CategoryId, option.CategoryName })
            .Select(group => new DonationCategoryGroupModel(
                group.Key.CategoryId,
                group.Key.CategoryName,
                group.Select(option => new DonationCauseChoiceModel(option.Id, option.Name, option.NgoName))
                    .ToList()))
            .ToList();

        var presets = settings.PresetAmounts
            .Select(value => new DonationAmountPresetModel(value, Money.Format(value)))
            .ToList();

        var initialAmount = amount is > 0m
            ? amount
            : settings.PresetAmounts.Count > 0
                ? settings.PresetAmounts[0]
                : (decimal?)null;

        return new DonationFormViewModel
        {
            Header = new PageHeaderModel(
                "Make a donation",
                Breadcrumbs: new[]
                {
                    new BreadcrumbItem("Home", Url.Action("Index", "Home")),
                    new BreadcrumbItem("Causes", Url.Action("Index", "Cause")),
                    new BreadcrumbItem("Make a donation")
                }),
            Cause = selected is null
                ? null
                : new DonationCauseSummaryModel(
                    selected.Id,
                    selected.Name,
                    selected.NgoName,
                    selected.ImagePath),
            CauseGroups = groups,
            Presets = presets,
            MinAmount = settings.MinAmount,
            MaxAmount = settings.MaxAmount,
            ChangeCauseUrl = Url.Action("Index", "Cause") ?? "/Causes",
            HelpUrl = Url.Action("Index", "Contact") ?? "/Contact",
            CauseId = causeId,
            Amount = initialAmount,
            // Credit is preselected (DESIGN 6.12 shows both methods; the demo does not care which).
            PaymentMethod = DonationPaymentMethod.Credit
        };
    }

    /// <summary>
    /// Puts the submitted values back on the rebuilt form (the display fields are rebuilt, the posted
    /// fields are kept) so a rejected attempt never loses what the donor typed.
    /// </summary>
    private static void CopyPostedValues(DonationFormViewModel posted, DonationFormViewModel form)
    {
        form.CauseId = posted.CauseId;
        form.Amount = posted.Amount;
        form.PaymentMethod = posted.PaymentMethod;
        form.CardNumber = posted.CardNumber;
        form.CardholderName = posted.CardholderName;
        form.Expiry = posted.Expiry;
        form.Cvv = posted.Cvv;
        form.IsAnonymous = posted.IsAnonymous;
    }
}
