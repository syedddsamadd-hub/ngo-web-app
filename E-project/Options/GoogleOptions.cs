namespace E_project.Options;

/// <summary>
/// Google sign-in credentials (ARCHITECTURE Section 25.6).
/// Both values are secrets supplied through User Secrets or environment configuration.
/// When either is missing, the Register and Login pages must not render the Google
/// button or its divider.
/// </summary>
public sealed class GoogleOptions
{
    public const string SectionName = "Authentication:Google";

    /// <summary>Secret.</summary>
    public string? ClientId { get; set; }

    /// <summary>Secret.</summary>
    public string? ClientSecret { get; set; }

    /// <summary>True when both the client ID and the client secret are present.</summary>
    public bool IsConfigured => !string.IsNullOrWhiteSpace(ClientId) && !string.IsNullOrWhiteSpace(ClientSecret);
}
