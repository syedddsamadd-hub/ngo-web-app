using System.Globalization;

namespace E_project.Helpers;

/// <summary>
/// The one place money is turned into text (ARCHITECTURE Section 29: currency reads "Rs. 1,250,000";
/// DESIGN Sections 6.7 and 6.11 use "Rs. 185,000", "Rs. 305,000", and "Rs. 0").
/// <para>
/// Amounts are whole rupees with thousands separators. A stored amount with cents is rounded half away
/// from zero (owner decision, TASKS P0-09), so a cent value is never shown as a decimal.
/// </para>
/// </summary>
public static class Money
{
    /// <summary>The approved currency prefix. The site is single-currency and never shows "$".</summary>
    public const string Prefix = "Rs.";

    /// <summary>Formats an amount as "Rs. 1,250,000" / "Rs. 0".</summary>
    public static string Format(decimal amount)
    {
        var rounded = Math.Round(amount, 0, MidpointRounding.AwayFromZero);
        return $"{Prefix} {rounded.ToString("N0", CultureInfo.InvariantCulture)}";
    }
}
