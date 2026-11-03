using E_project.Data;
using E_project.Models;
using E_project.Services.Testimonials;
using Microsoft.EntityFrameworkCore;

namespace E_project.Services;

/// <summary>
/// The visitor-facing testimonial pipeline. Reads and writes stay here: the page receives the outcome from
/// <c>Services/Testimonials/TestimonialSubmissionModels.cs</c> and never touches <c>AppDbContext</c>.
/// <para>
/// A submission is always stored hidden (<see cref="Testimonial.IsActive"/> is <c>false</c>) and last in
/// the display order, so it can only reach Home after an Admin shows it in the Admin Testimonials list.
/// </para>
/// </summary>
public sealed class TestimonialSubmissionService : ITestimonialSubmissionService
{
    /// <summary>The shortest testimonial accepted, so a stray character cannot become content.</summary>
    private const int QuoteMinLength = 10;

    private readonly AppDbContext _context;

    public TestimonialSubmissionService(AppDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<TestimonialSubmissionOutcome> SubmitAsync(
        TestimonialSubmission submission,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(submission);

        var values = new TestimonialSubmissionValues(
            (submission.AuthorName ?? string.Empty).Trim(),
            (submission.RoleOrOrganization ?? string.Empty).Trim(),
            (submission.Quote ?? string.Empty).Trim());

        // The honeypot is read first, so a bot neither spends time in validation nor fills the table, and
        // it receives the same confirmation a real visitor gets.
        if (!string.IsNullOrWhiteSpace(submission.Honeypot))
        {
            return TestimonialSubmissionOutcome.Accepted(values);
        }

        var errors = Validate(values);
        if (errors.Count > 0)
        {
            return TestimonialSubmissionOutcome.Invalid(values, errors);
        }

        var nextOrder = (await _context.Testimonials
            .MaxAsync(testimonial => (int?)testimonial.DisplayOrder, cancellationToken) ?? 0) + 1;

        _context.Testimonials.Add(new Testimonial
        {
            AuthorName = values.AuthorName,
            RoleOrOrganization = values.RoleOrOrganization,
            Quote = values.Quote,
            DisplayOrder = nextOrder,
            IsActive = false,
            CreatedAtUtc = DateTimeOffset.UtcNow
        });

        await _context.SaveChangesAsync(cancellationToken);

        return TestimonialSubmissionOutcome.Accepted(values);
    }

    /// <summary>
    /// The field rules follow the stored column lengths (ARCHITECTURE Section 28.4) and the design's
    /// shorter quote limit, so the form and the database can never disagree.
    /// </summary>
    private static Dictionary<string, string> Validate(TestimonialSubmissionValues values)
    {
        var errors = new Dictionary<string, string>();

        if (values.AuthorName.Length == 0)
        {
            errors["authorName"] = "Enter your name.";
        }
        else if (values.AuthorName.Length > 100)
        {
            errors["authorName"] = "The name cannot be longer than 100 characters.";
        }

        if (values.RoleOrOrganization.Length == 0)
        {
            errors["role"] = "Enter your role or organization.";
        }
        else if (values.RoleOrOrganization.Length > 120)
        {
            errors["role"] = "The role or organization cannot be longer than 120 characters.";
        }

        if (values.Quote.Length == 0)
        {
            errors["quote"] = "Write your testimonial.";
        }
        else if (values.Quote.Length < QuoteMinLength)
        {
            errors["quote"] = $"The testimonial needs at least {QuoteMinLength} characters.";
        }
        else if (values.Quote.Length > ITestimonialSubmissionService.QuoteMaxLength)
        {
            errors["quote"] =
                $"The testimonial cannot be longer than {ITestimonialSubmissionService.QuoteMaxLength} characters.";
        }

        return errors;
    }
}
