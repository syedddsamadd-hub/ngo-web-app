namespace E_project.ViewModels.Shared;

/// <summary>The four alert tones in DESIGN 9.8.</summary>
public enum AlertTone
{
    Success,
    Warning,
    Error,
    Info
}

/// <summary>
/// An inline alert (DESIGN 9.8): icon, text, and an optional close button. Errors are announced with
/// <c>role="alert"</c>; every other tone uses <c>role="status"</c>, so a screen reader does not interrupt
/// the reader for good news.
/// </summary>
/// <param name="Tone">The tone, which picks the icon, text colour, tint, and border.</param>
/// <param name="Text">The message.</param>
/// <param name="Heading">An optional short heading above the message.</param>
/// <param name="Dismissible">Whether the close button is shown.</param>
public sealed record AlertModel(
    AlertTone Tone,
    string Text,
    string? Heading = null,
    bool Dismissible = true);
