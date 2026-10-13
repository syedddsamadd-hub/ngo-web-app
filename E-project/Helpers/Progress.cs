namespace E_project.Helpers;

/// <summary>
/// The one place a raised-versus-target percentage is calculated, used by the cause cards, the cause
/// details page, and the Home progress bars (ARCHITECTURE Section 27: progress is computed on the
/// server, rounded and clamped 0 to 100; DESIGN Sections 4 and 6.11 drive the bar and its
/// <c>aria-valuenow</c> from the same number).
/// </summary>
public static class Progress
{
    /// <summary>
    /// The percentage of a target that has been raised, as a whole number from 0 to 100.
    /// Returns 0 when the target is not positive (nothing to measure against) and 100 once the target
    /// is met or passed; a half percentage rounds away from zero.
    /// </summary>
    public static int Percent(decimal raised, decimal target)
    {
        if (target <= 0m || raised <= 0m)
        {
            return 0;
        }

        var percent = Math.Round(raised / target * 100m, 0, MidpointRounding.AwayFromZero);
        return (int)Math.Clamp(percent, 0m, 100m);
    }
}
