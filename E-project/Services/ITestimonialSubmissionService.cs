using E_project.Services.Testimonials;

namespace E_project.Services;

/// <summary>
/// The visitor-facing testimonial pipeline (Contact page, DESIGN 6.3). Testimonials arrive from visitors,
/// are stored hidden, and only appear on the site once an Admin shows them in the Admin Testimonials list.
/// </summary>
public interface ITestimonialSubmissionService
{
    /// <summary>
    /// The stored quote limit (DESIGN 8.16 and the Home Testimonials section), shared by the service and
    /// the form so the counter and the validation agree.
    /// </summary>
    const int QuoteMaxLength = 220;

    /// <summary>
    /// Validates and stores one submission as a hidden testimonial. A filled honeypot reports success and
    /// writes nothing, so a bot learns nothing from the response.
    /// </summary>
    Task<TestimonialSubmissionOutcome> SubmitAsync(
        TestimonialSubmission submission,
        CancellationToken cancellationToken = default);
}
