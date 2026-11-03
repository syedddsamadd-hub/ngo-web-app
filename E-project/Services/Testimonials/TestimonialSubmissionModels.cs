namespace E_project.Services.Testimonials;

/// <summary>
/// One raw testimonial submission exactly as it arrived from the Contact page form, before trimming or
/// validation. The controller fills this from the posted fields; nothing here is trusted.
/// </summary>
/// <param name="AuthorName">The visitor's name.</param>
/// <param name="RoleOrOrganization">The visitor's role or organization, for example "Donor".</param>
/// <param name="Quote">The testimonial text. Never logged.</param>
/// <param name="Honeypot">The hidden honeypot field; a filled value marks the submission as spam.</param>
public sealed record TestimonialSubmission(
    string? AuthorName,
    string? RoleOrOrganization,
    string? Quote,
    string? Honeypot);

/// <summary>The trimmed values of a submission, echoed back so a failed form keeps what was typed.</summary>
/// <param name="AuthorName">The visitor's name.</param>
/// <param name="RoleOrOrganization">The visitor's role or organization.</param>
/// <param name="Quote">The testimonial text.</param>
public sealed record TestimonialSubmissionValues(
    string AuthorName,
    string RoleOrOrganization,
    string Quote);

/// <summary>
/// The outcome of one testimonial submission. Validation errors are a normal result, not an error, so the
/// page can show them and keep the entered values.
/// </summary>
public sealed record TestimonialSubmissionOutcome
{
    private static readonly IReadOnlyDictionary<string, string> NoErrors =
        new Dictionary<string, string>();

    /// <summary>The trimmed values, shown again when the form has to be re-rendered.</summary>
    public required TestimonialSubmissionValues Values { get; init; }

    /// <summary>True when the submission was stored (or silently discarded as spam), so it redirects.</summary>
    public bool Succeeded { get; init; }

    /// <summary>Field errors keyed by <c>authorName</c>, <c>role</c>, or <c>quote</c>.</summary>
    public IReadOnlyDictionary<string, string> Errors { get; init; } = NoErrors;

    public static TestimonialSubmissionOutcome Accepted(TestimonialSubmissionValues values) => new()
    {
        Values = values,
        Succeeded = true
    };

    public static TestimonialSubmissionOutcome Invalid(
        TestimonialSubmissionValues values,
        IReadOnlyDictionary<string, string> errors) => new()
    {
        Values = values,
        Errors = errors
    };
}
