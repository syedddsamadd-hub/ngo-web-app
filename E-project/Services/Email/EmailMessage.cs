namespace E_project.Services.Email;

/// <summary>
/// The parts of one outbound email (RULES Section 11; PRD Section 14).
/// Only approved, already-validated values are passed in: the message carries the layout parts
/// (heading, paragraphs, optional action link, optional small-print note) and never HTML.
/// Caller text is treated as plain text and encoded by <see cref="EmailTemplates"/>.
/// </summary>
public sealed class EmailMessage
{
    /// <summary>Recipient address. Validated by the caller before it is passed here.</summary>
    public required string ToEmail { get; init; }

    /// <summary>Optional recipient display name.</summary>
    public string? ToName { get; init; }

    public required string Subject { get; init; }

    /// <summary>Heading shown at the top of the branded shell.</summary>
    public required string Heading { get; init; }

    /// <summary>Body paragraphs. Line breaks inside a paragraph are kept as line breaks.</summary>
    public IReadOnlyList<string> Paragraphs { get; init; } = Array.Empty<string>();

    /// <summary>Optional call-to-action button (for example the password reset or unsubscribe link).</summary>
    public EmailAction? Action { get; init; }

    /// <summary>Optional small-print line under the action, for example how long a link stays valid.</summary>
    public string? Note { get; init; }

    /// <summary>
    /// Optional reply-to address. Used by the Admin query reply, which answers from the support target
    /// while still sending through the configured sender account.
    /// </summary>
    public string? ReplyToEmail { get; init; }
}

/// <summary>A call-to-action link shown inside the email body.</summary>
/// <param name="Label">Button text.</param>
/// <param name="Url">Absolute public link, built by the caller from the configured public base URL.</param>
public sealed record EmailAction(string Label, string Url);
