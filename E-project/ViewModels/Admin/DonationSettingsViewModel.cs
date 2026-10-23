using System.ComponentModel.DataAnnotations;
using System.Globalization;
using E_project.Helpers;

namespace E_project.ViewModels.Admin;

/// <summary>
/// The Admin donation-settings form (DESIGN 8.5): the preset amount list plus the two limits that the
/// donation page and the cause details page read. The list is a comma-separated field because that is how
/// the record stores it and how the public pages parse it; the page validates it on the server before
/// anything is written.
/// </summary>
public sealed class DonationSettingsViewModel : IValidatableObject
{
    /// <summary>The largest limit the form accepts, matching the causes form's ceiling.</summary>
    public const decimal MaxLimitAmount = 1_000_000_000m;

    /// <summary>The most quick amount buttons the page accepts.</summary>
    public const int MaxPresetCount = 8;

    private const string WholeRupeesMessage = "Enter whole rupee amounts (no decimals).";

    /// <summary>Required; a positive whole-rupee minimum.</summary>
    [Range(typeof(decimal), "1", "1000000000", ErrorMessage = "Enter a minimum amount of at least Rs. 1.")]
    [Display(Name = "Minimum donation (Rs.)")]
    public decimal MinAmount { get; set; }

    /// <summary>Required; a positive whole-rupee maximum, at least the minimum.</summary>
    [Range(typeof(decimal), "1", "1000000000", ErrorMessage = "Enter a maximum amount of at least Rs. 1.")]
    [Display(Name = "Maximum donation (Rs.)")]
    public decimal MaxAmount { get; set; }

    /// <summary>
    /// The quick amount buttons, comma-separated ("500, 1000, 2500"). Empty is allowed: the donation page
    /// then shows only the custom amount field (DESIGN 6.12). The property is nullable because MVC treats a
    /// non-nullable string as required, which would make the approved empty list impossible to save.
    /// </summary>
    [Display(Name = "Preset amounts")]
    public string? PresetAmountsText { get; set; }

    /// <summary>When the record was last saved, for the page's footer line.</summary>
    public DateTimeOffset? UpdatedAtUtc { get; set; }

    /// <summary>The formatted amount ceiling, shown as a hint next to the limits.</summary>
    public string MaxLimitLabel => Money.Format(MaxLimitAmount);

    /// <summary>The preset-count ceiling, shown as a hint next to the list.</summary>
    public int PresetLimit => MaxPresetCount;

    /// <summary>
    /// Reads the preset text into the sorted list the service stores. Returns an empty list when the text is
    /// blank or invalid; <see cref="Validate"/> reports the reason, so a valid form always parses.
    /// </summary>
    public IReadOnlyList<decimal> ParsePresets()
    {
        if (string.IsNullOrWhiteSpace(PresetAmountsText))
        {
            return Array.Empty<decimal>();
        }

        var amounts = new List<decimal>();

        foreach (var part in PresetAmountsText.Split(',', StringSplitOptions.TrimEntries))
        {
            if (part.Length == 0)
            {
                continue;
            }

            if (!decimal.TryParse(part, NumberStyles.Number, CultureInfo.InvariantCulture, out var amount))
            {
                return Array.Empty<decimal>();
            }

            amounts.Add(amount);
        }

        return amounts.Distinct().OrderBy(amount => amount).ToList();
    }

    /// <summary>
    /// Validates what the data annotations cannot express together: the two limits' relationship, whole
    /// rupees, and every rule DESIGN 8.5 implies for the amount list (positive, unique, inside the limits).
    /// </summary>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (MinAmount > MaxLimitAmount || decimal.Truncate(MinAmount) != MinAmount)
        {
            yield return new ValidationResult(
                MinAmount > MaxLimitAmount
                    ? $"Enter a minimum amount of {Money.Format(MaxLimitAmount)} or less."
                    : WholeRupeesMessage,
                new[] { nameof(MinAmount) });
        }

        if (MaxAmount > MaxLimitAmount || decimal.Truncate(MaxAmount) != MaxAmount)
        {
            yield return new ValidationResult(
                MaxAmount > MaxLimitAmount
                    ? $"Enter a maximum amount of {Money.Format(MaxLimitAmount)} or less."
                    : WholeRupeesMessage,
                new[] { nameof(MaxAmount) });
        }

        if (MaxAmount < MinAmount)
        {
            yield return new ValidationResult(
                "The maximum amount must be at least the minimum amount.",
                new[] { nameof(MaxAmount) });
        }

        if (string.IsNullOrWhiteSpace(PresetAmountsText))
        {
            // No quick buttons is a valid choice; the custom amount field still works.
            yield break;
        }

        var amounts = new List<decimal>();

        foreach (var part in PresetAmountsText.Split(',', StringSplitOptions.TrimEntries))
        {
            if (part.Length == 0)
            {
                continue;
            }

            if (!decimal.TryParse(part, NumberStyles.Number, CultureInfo.InvariantCulture, out var amount))
            {
                yield return new ValidationResult(
                    $"Enter the preset amounts as numbers separated by commas, for example 500, 1000, 2500.",
                    new[] { nameof(PresetAmountsText) });
                yield break;
            }

            amounts.Add(amount);
        }

        if (amounts.Any(amount => amount <= 0m || decimal.Truncate(amount) != amount))
        {
            yield return new ValidationResult(
                "Each preset amount must be a whole number of rupees greater than zero.",
                new[] { nameof(PresetAmountsText) });
            yield break;
        }

        if (amounts.Count > MaxPresetCount)
        {
            yield return new ValidationResult(
                $"Enter at most {MaxPresetCount} preset amounts.",
                new[] { nameof(PresetAmountsText) });
        }

        if (amounts.Distinct().Count() != amounts.Count)
        {
            yield return new ValidationResult(
                "Each preset amount can appear only once.",
                new[] { nameof(PresetAmountsText) });
        }

        var outsideLimits = amounts
            .Where(amount => amount < MinAmount || amount > MaxAmount)
            .Distinct()
            .OrderBy(amount => amount)
            .ToList();

        if (outsideLimits.Count > 0)
        {
            yield return new ValidationResult(
                $"Every preset amount must be between {Money.Format(MinAmount)} and {Money.Format(MaxAmount)}.",
                new[] { nameof(PresetAmountsText) });
        }
    }
}
