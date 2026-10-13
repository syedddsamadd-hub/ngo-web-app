namespace E_project.Options;

/// <summary>
/// Help Centre and query settings (ARCHITECTURE Sections 24.5 and 29).
/// </summary>
public sealed class SupportOptions
{
    public const string SectionName = "Support";

    /// <summary>
    /// Continuous hours allowed before a query is shown as overdue (default 24).
    /// Used by the page text and the Admin overdue indicator.
    /// </summary>
    public int ReplyTargetHours { get; set; } = 24;
}
