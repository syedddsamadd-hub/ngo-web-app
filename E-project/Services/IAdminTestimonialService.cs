using E_project.Services.Testimonials;

namespace E_project.Services;

/// <summary>
/// The Admin Testimonials module (DESIGN 8.16; TASKS P5-12). It is the only place the Admin list reads and
/// the only place a testimonial is written. Testimonials are entered by the Admin only (there is no public
/// submission) and DESIGN 8.16 allows them to be deleted permanently, with confirmation.
/// </summary>
public interface IAdminTestimonialService
{
    /// <summary>The page size approved for the Admin lists (ARCHITECTURE Section 29).</summary>
    const int PageSize = 15;

    /// <summary>
    /// The requested page of testimonials for the values in <paramref name="query"/>, in the Admin's
    /// display order. Both active and inactive testimonials are included, because the Admin manages all.
    /// </summary>
    Task<AdminTestimonialListing> GetListingAsync(
        AdminTestimonialQuery query,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// One testimonial with every field the form edits, or <c>null</c> when the id does not exist (the page
    /// then answers 404).
    /// </summary>
    Task<AdminTestimonialEditor?> GetForEditAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a testimonial after validating and storing its avatar. An invalid upload writes nothing and
    /// reports the reason against the avatar field.
    /// </summary>
    Task<AdminTestimonialSaveResult> CreateAsync(
        AdminTestimonialInput input,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates one testimonial. A replaced or removed avatar is deleted from disk only after the new path
    /// is stored, and only when the old file lives under <c>/uploads/</c> (RULES Section 14).
    /// </summary>
    Task<AdminTestimonialSaveResult> UpdateAsync(
        int id,
        AdminTestimonialInput input,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes one testimonial permanently (DESIGN 8.16 allows it, with confirmation) and removes its
    /// stored avatar. The record is the only content the Admin may delete outright here.
    /// </summary>
    /// <returns><c>false</c> when the id does not exist.</returns>
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
