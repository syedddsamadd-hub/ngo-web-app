using System.Globalization;

namespace E_project.Helpers;

/// <summary>
/// The one place UTC values are turned into Pakistan time for display (ARCHITECTURE Section 29: time is
/// stored in UTC and displayed and compared in Pakistan time, UTC+5, with no daylight saving).
/// <para>
/// The offset is applied as a fixed five hours rather than through the time-zone database, because the
/// documented rule is exactly a fixed UTC+5 offset with no daylight saving, which also keeps the result
/// identical on Windows and Linux hosts.
/// </para>
/// </summary>
public static class PakistanTime
{
    /// <summary>Pakistan Standard Time offset: UTC+5, no daylight saving.</summary>
    public static readonly TimeSpan Offset = TimeSpan.FromHours(5);

    /// <summary>Formats used across the site. The approved display format is "12 Oct 2026, 3:45 PM".</summary>
    private const string DateTimeFormat = "dd MMM yyyy, h:mm tt";

    private const string DateFormat = "dd MMM yyyy";

    /// <summary>Converts a stored UTC value to Pakistan time.</summary>
    public static DateTimeOffset ToPakistan(DateTimeOffset value) => value.ToOffset(Offset);

    /// <summary>The Pakistan-time date of a stored UTC value.</summary>
    public static DateOnly ToPakistanDate(DateTimeOffset value) =>
        DateOnly.FromDateTime(ToPakistan(value).DateTime);

    /// <summary>
    /// Today in Pakistan time. Used for the "upcoming" comparison on programmes, which is made on the
    /// site's local date (ARCHITECTURE Sections 22.3 and 29).
    /// </summary>
    public static DateOnly TodayInPakistan() => ToPakistanDate(DateTimeOffset.UtcNow);

    /// <summary>Formats a stored UTC value as "12 Oct 2026, 3:45 PM" in Pakistan time.</summary>
    public static string FormatDateTime(DateTimeOffset value) =>
        ToPakistan(value).ToString(DateTimeFormat, CultureInfo.InvariantCulture);

    /// <summary>Formats a stored UTC value as "12 Oct 2026" in Pakistan time.</summary>
    public static string FormatDate(DateTimeOffset value) =>
        ToPakistan(value).ToString(DateFormat, CultureInfo.InvariantCulture);

    /// <summary>Formats a stored date (for example a date of birth or a programme start date).</summary>
    public static string FormatDate(DateOnly value) =>
        value.ToString(DateFormat, CultureInfo.InvariantCulture);
}
