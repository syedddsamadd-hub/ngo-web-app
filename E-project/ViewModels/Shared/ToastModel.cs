namespace E_project.ViewModels.Shared;

/// <summary>The four toast tones in DESIGN 9.8.</summary>
public enum ToastTone
{
    Success,
    Warning,
    Error,
    Info
}

/// <summary>
/// A toast (DESIGN 9.8): top right on desktop, bottom on mobile, always with a close button. DESIGN 9.8
/// fixes two cases only - a success toast closes after about 6 seconds and an error toast stays until it
/// is closed - so every other tone stays until closed unless the caller passes a duration.
/// </summary>
/// <param name="Tone">The tone, which picks the leading status icon.</param>
/// <param name="Text">The message.</param>
/// <param name="Heading">An optional short heading above the message.</param>
/// <param name="AutoCloseSeconds">
/// How long the toast stays before it closes itself; <c>null</c> means it stays until the reader closes
/// it. The default follows DESIGN 9.8: six seconds for a success toast, no auto-close otherwise.
/// </param>
public sealed record ToastModel(
    ToastTone Tone,
    string Text,
    string? Heading = null,
    int? AutoCloseSeconds = null)
{
    /// <summary>The duration the timer should use, in milliseconds; <c>null</c> keeps the toast open.</summary>
    public int? AutoCloseMilliseconds =>
        (AutoCloseSeconds ?? (Tone == ToastTone.Success ? 6 : (int?)null)) is int seconds
            ? seconds * 1000
            : null;
}
