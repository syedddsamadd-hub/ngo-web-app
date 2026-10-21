namespace E_project.ViewModels.Shared;

/// <summary>
/// The reusable Raise a Query form (DESIGN 6.2, "Still Have Questions? band with the Raise a Query
/// form"), used by the Help Centre page and the Contact Us closing band. The component owns the
/// approved structure, copy, honeypot, character counter, and success state; the POST destination and
/// the validation rules belong to the pages that host it (P3-12), which pass the current values and any
/// field errors through this model.
/// </summary>
/// <param name="ActionUrl">The POST destination, built by the caller; the form adds no route of its own.</param>
/// <param name="FormId">
/// The id prefix that keeps two forms on one page unique (for example <c>help</c> and <c>cta</c>); the
/// field ids become <c>{FormId}-name</c>, <c>{FormId}-email</c>, <c>{FormId}-subject</c>, and
/// <c>{FormId}-message</c>.
/// </param>
/// <param name="Name">The current "Your name" value, or <c>null</c>.</param>
/// <param name="Email">The current "Email address" value, or <c>null</c>.</param>
/// <param name="Subject">The current "Subject" value, or <c>null</c>.</param>
/// <param name="Message">The current "How can we help?" value, or <c>null</c>.</param>
/// <param name="MessageMaxLength">The approved message limit shown by the counter (2000 characters).</param>
/// <param name="ReplyTargetHours">
/// The configured reply target (<c>Support:ReplyTargetHours</c>), so the pill and the confirmation repeat
/// the same promise as the page copy (ARCHITECTURE Section 24.5).
/// </param>
/// <param name="PrivacyNote">The short privacy note in the footer row.</param>
/// <param name="SubmitLabel">The submit button label.</param>
/// <param name="Submitted">When true the card shows the confirmation instead of the form.</param>
/// <param name="SubmittedEmail">The email the confirmation refers to.</param>
/// <param name="Anchor">The anchor id of this form's band, used by the "Raise another query" link.</param>
public sealed record QueryFormModel(
    string ActionUrl,
    string FormId,
    string? Name = null,
    string? Email = null,
    string? Subject = null,
    string? Message = null,
    int MessageMaxLength = 2000,
    int ReplyTargetHours = 24,
    string PrivacyNote = "We use your email only to reply to your query.",
    string SubmitLabel = "Send Query",
    bool Submitted = false,
    string? SubmittedEmail = null,
    string? Anchor = null)
{
    /// <summary>The name of the visually hidden honeypot field (spam protection, DESIGN 6.2).</summary>
    public string HoneypotName { get; init; } = "website";

    /// <summary>
    /// The hidden form identifier posted with the form (<c>help</c> or <c>cta</c>); the post/redirect/get
    /// uses it to return to this form's anchor (ARCHITECTURE Section 24.6).
    /// </summary>
    public string? FormKey { get; init; }

    /// <summary>
    /// The field errors to show, keyed by field (<c>name</c>, <c>email</c>, <c>subject</c>, <c>message</c>).
    /// The component renders the summary and the per-field messages; the pages own the rules.
    /// </summary>
    public IReadOnlyDictionary<string, string> Errors { get; init; } =
        new Dictionary<string, string>();

    /// <summary>A form-level message shown in the summary, for example the reached submission limit.</summary>
    public string? FormMessage { get; init; }

    /// <summary>
    /// An explicit "Raise another query" destination. A page passes its own URL plus the anchor so the
    /// link reloads the page and shows the empty form again instead of keeping the confirmation.
    /// </summary>
    public string? AnotherLink { get; init; }

    public string ReplyTimeText =>
        ReplyTargetHours == 1 ? "We reply within 1 hour" : $"We reply within {ReplyTargetHours} hours";

    public string ReplyTimePhrase =>
        ReplyTargetHours == 1 ? "within 1 hour" : $"within {ReplyTargetHours} hours";

    public string NameFieldId => $"{FormId}-name";

    public string EmailFieldId => $"{FormId}-email";

    public string SubjectFieldId => $"{FormId}-subject";

    public string MessageFieldId => $"{FormId}-message";

    public bool HasErrors => Errors.Count > 0 || !string.IsNullOrWhiteSpace(FormMessage);

    public string? ErrorFor(string field) =>
        Errors.TryGetValue(field, out var message) ? message : null;

    /// <summary>The "Raise another query" destination: a fresh page, this band's anchor, or the form itself.</summary>
    public string AnotherUrl =>
        AnotherLink
        ?? (string.IsNullOrWhiteSpace(Anchor) ? $"#{FormId}" : $"#{Anchor}");
}
