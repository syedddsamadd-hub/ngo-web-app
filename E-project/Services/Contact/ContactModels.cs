namespace E_project.Services.Contact;

/// <summary>
/// The hidden form identifier each query form posts (ARCHITECTURE Section 24.6). The value is not a URL:
/// it only selects the anchor the post/redirect/get returns to, so a client can never choose the
/// destination. Three forms exist: the Contact Us message form, the closing Raise a Query band on the
/// Contact Us page, and the Raise a Query band on the Help Centre.
/// </summary>
public static class ContactFormKeys
{
    public const string Contact = "contact";

    public const string Cta = "cta";

    public const string Help = "help";

    /// <summary>
    /// Maps a posted value onto the whitelist. Anything unknown falls back to the message form, so a
    /// missing or tampered value can never redirect somewhere unexpected.
    /// </summary>
    public static string Normalize(string? value) => value switch
    {
        not null when string.Equals(value, Cta, StringComparison.Ordinal) => Cta,
        not null when string.Equals(value, Help, StringComparison.Ordinal) => Help,
        _ => Contact
    };

    /// <summary>
    /// The anchor of the form that was used, so the page returns to that form (DESIGN 6.3).
    /// </summary>
    public static string AnchorFor(string formKey) => formKey switch
    {
        Cta => "raise-query",
        Help => "raise-query",
        _ => "contact"
    };
}

/// <summary>
/// The approved Subject options of the Contact Us message form (DESIGN 6.3, decision 3). The chosen text
/// is stored in the existing <c>ContactQuery.Subject</c> value.
/// </summary>
public static class ContactSubjectOptions
{
    public static IReadOnlyList<string> All { get; } = new[]
    {
        "General question",
        "Donations",
        "NGOs",
        "Partnerships",
        "Technical issue",
        "Other"
    };

    public static bool IsApproved(string? value) =>
        value is not null && All.Any(option => string.Equals(option, value, StringComparison.Ordinal));
}

/// <summary>
/// One raw query submission exactly as it arrived from a form, before trimming or validation.
/// The controller fills this from the posted fields; nothing here is trusted.
/// </summary>
/// <param name="Name">The "Your name" value, or <c>null</c>.</param>
/// <param name="Email">The "Email address" value, or <c>null</c>.</param>
/// <param name="Phone">The optional Contact Us phone value, or <c>null</c> (the query bands have no phone).</param>
/// <param name="Subject">The subject (free text, or one of <see cref="ContactSubjectOptions"/>).</param>
/// <param name="Message">The message body. Never logged.</param>
/// <param name="Honeypot">The hidden honeypot field; a filled value marks the submission as spam.</param>
/// <param name="FormKey">One of <see cref="ContactFormKeys"/>.</param>
/// <param name="UserId">The signed-in user's id, or <c>null</c> for a guest.</param>
/// <param name="IpAddress">The request's remote address, used only for the in-memory per-IP limit.</param>
public sealed record ContactQuerySubmission(
    string? Name,
    string? Email,
    string? Phone,
    string? Subject,
    string? Message,
    string? Honeypot,
    string FormKey,
    string? UserId,
    string? IpAddress);

/// <summary>The trimmed values of a submission, echoed back so a failed form keeps what was typed.</summary>
public sealed record ContactQueryValues(
    string Name,
    string Email,
    string Phone,
    string Subject,
    string Message);

/// <summary>
/// The outcome of one submission. Validation errors and a reached limit are normal results, not errors,
/// so the page can show them and keep the entered values.
/// </summary>
public sealed record ContactQueryOutcome
{
    private static readonly IReadOnlyDictionary<string, string> NoErrors =
        new Dictionary<string, string>();

    /// <summary>The trimmed values, shown again when the form has to be re-rendered.</summary>
    public required ContactQueryValues Values { get; init; }

    /// <summary>True when the submission was stored (or silently discarded as spam), so it redirects.</summary>
    public bool Succeeded { get; init; }

    /// <summary>Field errors keyed by <c>name</c>, <c>email</c>, <c>phone</c>, <c>subject</c>, or <c>message</c>.</summary>
    public IReadOnlyDictionary<string, string> Errors { get; init; } = NoErrors;

    /// <summary>A form-level message (the submission limit), or <c>null</c>.</summary>
    public string? FormMessage { get; init; }

    public static ContactQueryOutcome Accepted(ContactQueryValues values) => new()
    {
        Values = values,
        Succeeded = true
    };

    public static ContactQueryOutcome Invalid(
        ContactQueryValues values,
        IReadOnlyDictionary<string, string> errors) => new()
    {
        Values = values,
        Errors = errors
    };

    public static ContactQueryOutcome Blocked(ContactQueryValues values) => new()
    {
        Values = values,
        // The approved copy does not cover a reached limit; the owner set this wording on 22 Oct 2026.
        FormMessage = "You have sent several messages in a short time. Please wait a little while and try again."
    };
}
