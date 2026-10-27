using E_project.Services.Content;

namespace E_project.Services;

/// <summary>
/// Reads the Admin-editable About Us content and the structured items shown on those pages
/// (PRD Section 7.2; DESIGN Sections 6.1, 6.13, and 8.9; ARCHITECTURE Sections 10 and 28.4).
/// </summary>
public interface IContentService
{
    /// <summary>
    /// Reads one seeded page by its slug.
    /// </summary>
    /// <returns>
    /// The page, or <c>null</c> when that slug has no row, which the controller turns into the page's 404
    /// state rather than an empty page.
    /// </returns>
    Task<ContentPageContent?> GetPageAsync(string slug, CancellationToken cancellationToken = default);

    /// <summary>Counts the four approved About Us figures from active records (DESIGN 6.1).</summary>
    Task<AboutStats> GetStatsAsync(CancellationToken cancellationToken = default);

    /// <summary>Active team members in display order (DESIGN 6.13).</summary>
    Task<IReadOnlyList<TeamMemberItem>> GetTeamAsync(CancellationToken cancellationToken = default);

    /// <summary>Active open positions in display order (DESIGN 6.13).</summary>
    Task<IReadOnlyList<OpenPositionItem>> GetOpenPositionsAsync(CancellationToken cancellationToken = default);

    /// <summary>Active milestones in display order, newest year first (DESIGN 6.13).</summary>
    Task<IReadOnlyList<MilestoneItem>> GetMilestonesAsync(CancellationToken cancellationToken = default);

    /// <summary>Active corporate partners ordered by name, used by the Our Supporters grid (DESIGN 6.13).</summary>
    Task<IReadOnlyList<PartnerItem>> GetPartnersAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Upcoming active programmes of active NGOs, soonest first, for the What We Do page
    /// (about-subpages-design.md Section 1).
    /// </summary>
    Task<IReadOnlyList<UpcomingProgrammeItem>> GetUpcomingProgrammesAsync(
        int take,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// The newest gallery stories, used by the Our Achievements page (about-subpages-design.md Section 5).
    /// </summary>
    Task<IReadOnlyList<StoryItem>> GetLatestStoriesAsync(
        int take,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Active testimonials in the Admin's display order, used by the Our Supporters page
    /// (about-subpages-design.md Section 6).
    /// </summary>
    Task<IReadOnlyList<TestimonialItem>> GetTestimonialsAsync(
        int take,
        CancellationToken cancellationToken = default);
}
