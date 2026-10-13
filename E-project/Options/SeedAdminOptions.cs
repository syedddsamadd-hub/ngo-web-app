namespace E_project.Options;

/// <summary>
/// Seeded Admin account settings (ARCHITECTURE Section 8).
/// The password is a secret supplied through User Secrets in development or
/// environment configuration in production.
/// </summary>
public sealed class SeedAdminOptions
{
    public const string SectionName = "SeedAdmin";

    /// <summary>Secret. Never written to source files, docs, logs, or commits.</summary>
    public string? Password { get; set; }
}
