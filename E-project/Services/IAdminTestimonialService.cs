using E_project.Services.Testimonials;

namespace E_project.Services;

/// <summary>
/// The Admin Testimonials module (DESIGN 8.16; TASKS P5-12). It is the moderation list for the testimonials
/// visitors send from the Contact page: the Admin shows or hides one, or deletes it permanently (DESIGN 8.16
/// is the one Admin content module that allows that, with confirmation). There is no Admin-entered
/// testimonial any more, so the module has no create or edit form.
/// </summary>
public interface IAdminTestimonialService
{
    /// <summary>The page size approved for the Admin lists (ARCHITECTURE Section 29).</summary>
    const int PageSize = 15;

    /// <summary>
    /// The requested page of testimonials for the values in <paramref name="query"/>, in display order.
    /// Both shown and hidden testimonials are included, because the Admin moderates all of them.
    /// </summary>
    Task<AdminTestimonialListing> GetListingAsync(
        AdminTestimonialQuery query,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Shows or hides one testimonial. A shown testimonial appears on the site on its next request and
    /// moves to the front of the display order, because Home shows a fixed number of them; a hidden one
    /// disappears from the site. Repeating the same state changes nothing.
    /// </summary>
    /// <returns><c>false</c> when the id does not exist.</returns>
    Task<bool> SetActiveAsync(int id, bool isActive, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes one testimonial permanently (DESIGN 8.16 allows it, with confirmation) and removes its
    /// stored avatar. The record is the only content the Admin may delete outright here.
    /// </summary>
    /// <returns><c>false</c> when the id does not exist.</returns>
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
