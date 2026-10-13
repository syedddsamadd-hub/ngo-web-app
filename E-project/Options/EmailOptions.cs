namespace E_project.Options;

/// <summary>
/// Email and SMTP settings (RULES Section 11; ARCHITECTURE Section 29).
/// The sender name, host, and port are normal configuration; the account name and
/// app password are secrets supplied through User Secrets or environment configuration
/// and are never committed.
/// </summary>
public sealed class EmailOptions
{
    public const string SectionName = "Email";

    public string SenderName { get; set; } = string.Empty;

    public string SmtpHost { get; set; } = "smtp.gmail.com";

    public int SmtpPort { get; set; } = 587;

    /// <summary>Secret. Gmail account name (User Secrets or environment configuration).</summary>
    public string? SmtpUser { get; set; }

    /// <summary>Secret. Gmail app password (User Secrets or environment configuration).</summary>
    public string? SmtpPassword { get; set; }
}
