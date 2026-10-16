using E_project.Helpers;

namespace E_project.ViewModels.Shared;

/// <summary>
/// The Cause Card (DESIGN 4): image, category pill, title, description, progress bar, amounts, and the
/// Donate action. The card body is one link to the cause details page and Donate is a separate action.
/// </summary>
/// <param name="Title">The cause title (<c>h3</c>, clamped to two lines).</param>
/// <param name="DetailsUrl">The cause details destination, built by the caller.</param>
/// <param name="DonateUrl">The donation destination for this cause, built by the caller.</param>
/// <param name="ImageAlt">Alt text for the cause image; empty when it is decorative.</param>
/// <param name="ProgressPercent">
/// The fill percentage. It is supplied (or taken from <see cref="Progress"/>) rather than measured in the
/// view, and the partial shows it inside the fill only above 15% (DESIGN 4).
/// </param>
public sealed record CauseCardModel(
    string Title,
    string DetailsUrl,
    string DonateUrl,
    string? ImageUrl = null,
    string? ImageAlt = null,
    string? CategoryName = null,
    string? Description = null,
    decimal RaisedAmount = 0,
    decimal GoalAmount = 0,
    int? ProgressPercent = null)
{
    /// <summary>The fill below which the percentage is written outside the bar (DESIGN 4).</summary>
    private const int InsidePercentFloor = 15;

    public int Percent => ProgressPercent ?? Progress.Percent(RaisedAmount, GoalAmount);

    /// <summary>
    /// True when the cause has reached its goal; the Causes page shows a "Goal reached" chip while the
    /// Donate action stays available (DESIGN 6.10).
    /// </summary>
    public bool GoalReached => GoalAmount > 0 && RaisedAmount >= GoalAmount;

    /// <summary>True when the percentage fits inside the fill without clipping (DESIGN 4).</summary>
    public bool ShowPercentInside => Percent > InsidePercentFloor;

    /// <summary>The accessible progress name (DESIGN 4).</summary>
    public string ProgressLabel => $"{Title}: {Percent}% of goal raised";
}
