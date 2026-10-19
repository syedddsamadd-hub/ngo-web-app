using E_project.Helpers;
using E_project.ViewModels.Shared;

namespace E_project.ViewModels.Causes;

/// <summary>
/// The Cause Details page (DESIGN 6.11): the title block, the cause body, the sticky donate card with the
/// Admin settings' preset amounts, and three related Cause Cards. Every URL and every number is built by
/// the controller or this model, so the view measures nothing itself.
/// </summary>
public sealed class CauseDetailsViewModel
{
    /// <summary>The percentage shown above which the label sits inside the bar (DESIGN 4).</summary>
    private const int InsidePercentFloor = 15;

    public required int CauseId { get; init; }

    /// <summary>The cause title, rendered as the page <c>h1</c>.</summary>
    public required string Name { get; init; }

    /// <summary>Home &gt; Causes &gt; name (DESIGN 6.11).</summary>
    public required IReadOnlyList<BreadcrumbItem> Breadcrumbs { get; init; }

    public required string CategoryName { get; init; }

    public required string NgoName { get; init; }

    /// <summary>The NGO details destination, built by the controller (provisional until P3-05).</summary>
    public required string NgoUrl { get; init; }

    public string? NgoLogoUrl { get; init; }

    public string? NgoCity { get; init; }

    /// <summary>The two letters shown when the NGO has no logo (DESIGN 5).</summary>
    public string NgoInitials
    {
        get
        {
            var words = NgoName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            return words.Length switch
            {
                0 => "?",
                1 => words[0][..Math.Min(2, words[0].Length)].ToUpperInvariant(),
                _ => $"{char.ToUpperInvariant(words[0][0])}{char.ToUpperInvariant(words[1][0])}"
            };
        }
    }

    public string? ImageUrl { get; init; }

    public required decimal RaisedAmount { get; init; }

    public required decimal GoalAmount { get; init; }

    /// <summary>Successful donations only (ARCHITECTURE Section 28.2).</summary>
    public required int DonationCount { get; init; }

    public required string Description { get; init; }

    /// <summary>The Admin-entered "How your donation helps" points; the section is hidden when empty.</summary>
    public required IReadOnlyList<string> HowItHelps { get; init; }

    /// <summary>The quick amount pills from the donation settings, in the Admin's order.</summary>
    public required IReadOnlyList<DonatePresetModel> Presets { get; init; }

    /// <summary>The donation page with the first preset (or no amount) already attached.</summary>
    public required string DonateUrl { get; init; }

    /// <summary>
    /// The donation page with only the cause attached. The amount picker appends the chosen amount to this,
    /// so the no-JavaScript default stays the link above (DESIGN 6.11).
    /// </summary>
    public required string DonateUrlBase { get; init; }

    /// <summary>The amount the link starts with, or <c>null</c> when no preset exists.</summary>
    public decimal? DefaultAmount { get; init; }

    public required IReadOnlyList<CauseCardModel> RelatedCauses { get; init; }

    /// <summary>Server-computed, rounded, and clamped 0 to 100 (ARCHITECTURE Section 27).</summary>
    public int Percent => Progress.Percent(RaisedAmount, GoalAmount);

    public bool ShowPercentInside => Percent > InsidePercentFloor;

    public bool GoalReached => GoalAmount > 0 && RaisedAmount >= GoalAmount;

    public string ProgressLabel => $"{Name}: {Percent}% of goal raised";

    /// <summary>"1 donation" / "3 donations"; hidden when no donation exists (DESIGN 6.11).</summary>
    public string DonationCountLabel => DonationCount == 1 ? "1 donation" : $"{DonationCount} donations";

    /// <summary>"Donate Rs. 500" for the first preset (DESIGN 6.11).</summary>
    public string DonateLabel => DefaultAmount is { } amount
        ? $"Donate {Money.Format(amount)}"
        : "Donate";
}

/// <summary>
/// One quick amount pill of the donate card (DESIGN 6.11). The amount is sent to the donation page, and the
/// label is formatted with the shared money helper so the page and the button never disagree.
/// </summary>
/// <param name="Amount">The raw amount passed to the donation page.</param>
/// <param name="Label">The amount as the pill shows it, for example "Rs. 500".</param>
/// <param name="IsSelected">True for the preset the page opens with.</param>
public sealed record DonatePresetModel(decimal Amount, string Label, bool IsSelected);
