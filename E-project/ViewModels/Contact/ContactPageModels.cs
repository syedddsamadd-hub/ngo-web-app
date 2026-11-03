using E_project.Models;
using E_project.ViewModels.Shared;

namespace E_project.ViewModels.Contact;

/// <summary>
/// The query fields exactly as a form posts them (ARCHITECTURE Section 24.5). Both query forms and the
/// Contact Us message form bind this model; the values are trimmed and validated by
/// <c>IContactQueryService</c>, never by the page.
/// </summary>
public sealed class ContactQueryInputModel
{
    public string? Name { get; set; }

    public string? Email { get; set; }

    /// <summary>The optional Contact Us phone value (DESIGN 6.3); the query bands do not send it.</summary>
    public string? Phone { get; set; }

    public string? Subject { get; set; }

    public string? Message { get; set; }

    /// <summary>The honeypot field; a real visitor leaves it empty (DESIGN 6.2 and 6.3).</summary>
    public string? Website { get; set; }

    /// <summary>One of <c>contact</c>, <c>cta</c>, or <c>help</c>; the redirect target after success.</summary>
    public string? Form { get; set; }
}

/// <summary>
/// The entered values, field errors, and success state of one form on a page. The controllers build a
/// state for each form so a failed submit re-renders every form on the page with its own content
/// (DESIGN 6.3).
/// </summary>
/// <param name="Name">The current name, or <c>null</c>.</param>
/// <param name="Email">The current email, or <c>null</c>.</param>
/// <param name="Phone">The current phone, or <c>null</c>.</param>
/// <param name="Subject">The current subject, or <c>null</c>.</param>
/// <param name="Message">The current message, or <c>null</c>.</param>
/// <param name="Errors">Field errors keyed by <c>name</c>, <c>email</c>, <c>phone</c>, <c>subject</c>, <c>message</c>.</param>
/// <param name="FormMessage">A form-level message, for example the reached limit.</param>
/// <param name="SubmittedEmail">The address the confirmation refers to; set only for the used form.</param>
public sealed record ContactFormState(
    string? Name = null,
    string? Email = null,
    string? Phone = null,
    string? Subject = null,
    string? Message = null,
    IReadOnlyDictionary<string, string>? Errors = null,
    string? FormMessage = null,
    string? SubmittedEmail = null);

/// <summary>
/// The Contact Us message form (DESIGN 6.3): Your name, Email address, Phone (optional), Subject (fixed
/// list), and Message with a counter. It posts to the same query pipeline as the Raise a Query band.
/// </summary>
public sealed class ContactMessageFormModel
{
    public required string ActionUrl { get; init; }

    /// <summary>The id prefix that keeps this form and the band unique on the page (<c>contact</c>).</summary>
    public required string FormId { get; init; }

    /// <summary>The hidden form identifier posted with the form (<c>contact</c>).</summary>
    public required string FormKey { get; init; }

    public string? Name { get; init; }

    public string? Email { get; init; }

    public string? Phone { get; init; }

    public string? Subject { get; init; }

    public string? Message { get; init; }

    /// <summary>The approved subject choices (DESIGN 6.3, decision 3).</summary>
    public required IReadOnlyList<string> SubjectOptions { get; init; }

    /// <summary>The configured reply target; one value drives the pill, the copy, and the confirmation.</summary>
    public int ReplyTargetHours { get; init; } = 24;

    /// <summary>The approved message limit shown by the counter (2000).</summary>
    public int MessageMaxLength { get; init; } = 2000;

    /// <summary>When true the card shows the confirmation instead of the form.</summary>
    public bool Submitted { get; init; }

    public string? SubmittedEmail { get; init; }

    /// <summary>The field errors to show, keyed by field.</summary>
    public IReadOnlyDictionary<string, string> Errors { get; init; } = new Dictionary<string, string>();

    /// <summary>A form-level message shown above the fields, or <c>null</c>.</summary>
    public string? FormMessage { get; init; }

    /// <summary>
    /// The "Send another message" destination: a fresh page so the card returns to its empty form.
    /// </summary>
    public required string AnotherUrl { get; init; }

    public string ReplyTimeText =>
        ReplyTargetHours == 1 ? "We reply within 1 hour" : $"We reply within {ReplyTargetHours} hours";

    public string ReplyTimePhrase =>
        ReplyTargetHours == 1 ? "within 1 hour" : $"within {ReplyTargetHours} hours";

    public string NameFieldId => $"{FormId}-name";

    public string EmailFieldId => $"{FormId}-email";

    public string PhoneFieldId => $"{FormId}-phone";

    public string SubjectFieldId => $"{FormId}-subject";

    public string MessageFieldId => $"{FormId}-message";

    public bool HasErrors => Errors.Count > 0 || !string.IsNullOrWhiteSpace(FormMessage);

    public string? ErrorFor(string field) =>
        Errors.TryGetValue(field, out var message) ? message : null;
}

/// <summary>
/// The testimonial fields exactly as the Contact page form posts them. The values are trimmed and validated
/// by <c>ITestimonialSubmissionService</c>, never by the page, and a stored testimonial stays hidden until
/// an Admin shows it.
/// </summary>
public sealed class TestimonialSubmissionInputModel
{
    public string? AuthorName { get; set; }

    public string? RoleOrOrganization { get; set; }

    public string? Quote { get; set; }

    /// <summary>The honeypot field; a real visitor leaves it empty (DESIGN 6.2 and 6.3).</summary>
    public string? Website { get; set; }
}

/// <summary>
/// The entered values, field errors, and success state of the testimonial form. The controller builds one
/// state so a failed submit re-renders the page with what the visitor typed.
/// </summary>
/// <param name="AuthorName">The current name, or <c>null</c>.</param>
/// <param name="RoleOrOrganization">The current role or organization, or <c>null</c>.</param>
/// <param name="Quote">The current testimonial text, or <c>null</c>.</param>
/// <param name="Errors">Field errors keyed by <c>authorName</c>, <c>role</c>, or <c>quote</c>.</param>
/// <param name="Submitted">True when the form shows its confirmation instead of the fields.</param>
public sealed record TestimonialFormState(
    string? AuthorName = null,
    string? RoleOrOrganization = null,
    string? Quote = null,
    IReadOnlyDictionary<string, string>? Errors = null,
    bool Submitted = false);

/// <summary>
/// The visitor testimonial form under the Contact Us message form: name, role or organization, and the
/// testimonial with a counter. It posts to its own action, so it never shares the query pipeline.
/// </summary>
public sealed class TestimonialFormModel
{
    /// <summary>The POST destination, built by the controller from routing.</summary>
    public required string ActionUrl { get; init; }

    /// <summary>The id prefix that keeps every field unique on the page (<c>testimonial</c>).</summary>
    public required string FormId { get; init; }

    public string? AuthorName { get; init; }

    public string? RoleOrOrganization { get; init; }

    public string? Quote { get; init; }

    /// <summary>The quote limit the counter and the field share (220).</summary>
    public int QuoteMaxLength { get; init; } = 220;

    /// <summary>When true the card shows the confirmation instead of the form.</summary>
    public bool Submitted { get; init; }

    /// <summary>The field errors to show, keyed by field.</summary>
    public IReadOnlyDictionary<string, string> Errors { get; init; } = new Dictionary<string, string>();

    /// <summary>The fresh-page destination of "Write another testimonial".</summary>
    public required string AnotherUrl { get; init; }

    public string NameFieldId => $"{FormId}-name";

    public string RoleFieldId => $"{FormId}-role";

    public string QuoteFieldId => $"{FormId}-quote";

    public bool HasErrors => Errors.Count > 0;

    public string? ErrorFor(string field) =>
        Errors.TryGetValue(field, out var message) ? message : null;
}

/// <summary>
/// The Contact Us page (DESIGN 6.3): the message form, the Admin-editable contact details shown by Get In
/// Touch, the testimonial form visitors use to share their experience, and the closing Raise a Query band.
/// Every URL is built by the controller from routing.
/// </summary>
public sealed class ContactPageViewModel
{
    public required ContactMessageFormModel MessageForm { get; init; }

    /// <summary>The testimonial form that sits below the message form.</summary>
    public required TestimonialFormModel TestimonialForm { get; init; }

    /// <summary>The single Admin-editable contact record, or <c>null</c> when it cannot be read.</summary>
    public SiteContact? Contact { get; init; }

    /// <summary>The closing band with the shared Query Form card.</summary>
    public required CtaBandModel Band { get; init; }

    /// <summary>True when at least one Get In Touch value exists.</summary>
    public bool HasContactDetails =>
        Contact is not null
        && (!string.IsNullOrWhiteSpace(Contact.Address)
            || !string.IsNullOrWhiteSpace(Contact.Email)
            || !string.IsNullOrWhiteSpace(Contact.Phone)
            || !string.IsNullOrWhiteSpace(Contact.OfficeHours));
}
