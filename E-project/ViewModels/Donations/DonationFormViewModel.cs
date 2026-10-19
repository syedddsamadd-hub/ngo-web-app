using System.Globalization;
using E_project.Helpers;
using E_project.Models;
using E_project.ViewModels.Shared;

namespace E_project.ViewModels.Donations;

/// <summary>
/// The donation form (DESIGN 6.12; PRD Section 9). The cause summary and every URL come from the
/// controller; the amount limits and presets come from the Admin donation settings. Card values are their
/// own properties only so ModelState can echo the user's input back; nothing here is stored or logged.
/// </summary>
public sealed class DonationFormViewModel
{
    public required PageHeaderModel Header { get; init; }

    /// <summary>The cause chosen before the form opened, or <c>null</c> when the visitor must choose one.</summary>
    public DonationCauseSummaryModel? Cause { get; init; }

    /// <summary>The active causes grouped by category, used by the "choose a cause" selects.</summary>
    public required IReadOnlyList<DonationCategoryGroupModel> CauseGroups { get; init; }

    /// <summary>The quick amount buttons from the donation settings, ascending.</summary>
    public required IReadOnlyList<DonationAmountPresetModel> Presets { get; init; }

    public required decimal MinAmount { get; init; }

    public required decimal MaxAmount { get; init; }

    /// <summary>"Rs. 100" to "Rs. 500,000" as the helper line under the amount field.</summary>
    public string AmountLimitsLabel =>
        $"{Money.Format(MinAmount)} to {Money.Format(MaxAmount)}";

    /// <summary>The amount input's min/max attributes without trailing zeros, so the HTML stays tidy.</summary>
    public string MinAmountValue => MinAmount.ToString("0.##", CultureInfo.InvariantCulture);

    public string MaxAmountValue => MaxAmount.ToString("0.##", CultureInfo.InvariantCulture);

    public string ChangeCauseUrl { get; init; } = "/Causes";

    public string HelpUrl { get; init; } = "/Contact";

    // --- Posted fields -----------------------------------------------------------------------------

    public int? CauseId { get; set; }

    public decimal? Amount { get; set; }

    public PaymentMethod? PaymentMethod { get; set; }

    public string? CardNumber { get; set; }

    public string? CardholderName { get; set; }

    public string? Expiry { get; set; }

    public string? Cvv { get; set; }

    public bool IsAnonymous { get; set; }

    /// <summary>The amount the page opens with (a preset or the amount passed from the cause page).</summary>
    public decimal? InitialAmount => Amount;

    /// <summary>"Donate Rs. 500", or "Donate" when no amount is set yet (DESIGN 6.12).</summary>
    public string SubmitLabel => Amount is { } amount && amount > 0m
        ? $"Donate {Money.Format(amount)}"
        : "Donate";

    /// <summary>The total line of the summary card; the amount control keeps it in step.</summary>
    public string TotalLabel => Amount is { } amount && amount > 0m
        ? Money.Format(amount)
        : Money.Format(0m);
}

/// <summary>One active cause of an active NGO that can be chosen on the form.</summary>
/// <param name="Id">The cause key.</param>
/// <param name="Name">The cause title.</param>
/// <param name="NgoName">The NGO that runs the cause.</param>
/// <param name="ImageUrl">The stored image path, when one was uploaded.</param>
public sealed record DonationCauseSummaryModel(int Id, string Name, string NgoName, string? ImageUrl)
{
    /// <summary>The two letters shown when the cause has no image (DESIGN 6.12's compact summary row).</summary>
    public string Initials
    {
        get
        {
            var words = Name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            return words.Length switch
            {
                0 => "?",
                1 => words[0][..Math.Min(2, words[0].Length)].ToUpperInvariant(),
                _ => $"{char.ToUpperInvariant(words[0][0])}{char.ToUpperInvariant(words[1][0])}"
            };
        }
    }
}

/// <summary>One category group of the cause select (DESIGN 6.12's category and cause selects).</summary>
/// <param name="CategoryId">The category key.</param>
/// <param name="CategoryName">The category name, used as the option group label.</param>
/// <param name="Causes">The active causes of that category.</param>
public sealed record DonationCategoryGroupModel(
    int CategoryId,
    string CategoryName,
    IReadOnlyList<DonationCauseChoiceModel> Causes);

/// <summary>One cause inside a category group.</summary>
/// <param name="Id">The cause key.</param>
/// <param name="Name">The cause title.</param>
/// <param name="NgoName">The NGO that runs the cause.</param>
public sealed record DonationCauseChoiceModel(int Id, string Name, string NgoName);

/// <summary>One quick amount button; the label is already formatted with the shared money helper.</summary>
/// <param name="Amount">The raw amount the control writes into the amount field.</param>
/// <param name="Label">The amount as the button shows it, for example "Rs. 500".</param>
public sealed record DonationAmountPresetModel(decimal Amount, string Label);
