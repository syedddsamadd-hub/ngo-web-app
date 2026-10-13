namespace E_project.Options;

/// <summary>
/// Non-secret application settings (ARCHITECTURE Section 29).
/// </summary>
public sealed class AppOptions
{
    public const string SectionName = "App";

    /// <summary>
    /// Public base URL used to build password reset, unsubscribe, and invitation links.
    /// Never derived from the request Host header (ARCHITECTURE Section 30).
    /// </summary>
    public string PublicBaseUrl { get; set; } = string.Empty;
}
