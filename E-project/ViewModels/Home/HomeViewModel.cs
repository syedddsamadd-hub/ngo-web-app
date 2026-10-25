using E_project.ViewModels.Shared;

namespace E_project.ViewModels.Home;

/// <summary>
/// The Home page data contract (ARCHITECTURE Section 21; TASKS P6-01). The controller supplies one model
/// per section from <c>IHomeService</c>, and the sections themselves are built by P6-02 to P6-07.
/// <para>
/// Each section's approved empty state is decided by its <c>Has…</c> flag, which is derived from the data:
/// Featured Causes and Our Programmes keep their header and show their approved message, while Partner
/// NGOs and Testimonials hide the whole section (DESIGN Section 4). The compact Partners strip hides only
/// when no active partner exists, and the Welcome progress bars are always shown.
/// </para>
/// </summary>
public sealed class HomeViewModel
{
    /// <summary>Up to three Cause Cards, featured first (DESIGN 4; ARCHITECTURE 22.1).</summary>
    public required IReadOnlyList<CauseCardModel> FeaturedCauses { get; init; }

    /// <summary>Up to three NGO Cards (DESIGN 4; ARCHITECTURE 22.2).</summary>
    public required IReadOnlyList<NgoCardModel> PartnerNgos { get; init; }

    /// <summary>Up to eight programme tiles (DESIGN 4; ARCHITECTURE 22.3).</summary>
    public required IReadOnlyList<ProgramTileModel> Programmes { get; init; }

    /// <summary>
    /// The programme filter chips: "All" first, then the active programme categories. Each chip carries the
    /// URL the controller built, so the view never guesses a route.
    /// </summary>
    public required IReadOnlyList<HomeProgrammeFilterModel> ProgrammeFilters { get; init; }

    /// <summary>Up to six Testimonial Cards in the Admin's order (DESIGN 4; ARCHITECTURE 22.4).</summary>
    public required IReadOnlyList<TestimonialCardModel> Testimonials { get; init; }

    /// <summary>
    /// The active corporate partners of the compact logo marquee, alphabetically (DESIGN 4). A partner
    /// without a stored logo file carries a null <see cref="HomePartnerLogoModel.LogoUrl"/> and renders
    /// its name as a wordmark placeholder instead (owner instruction, 24 Oct 2026).
    /// </summary>
    public required IReadOnlyList<HomePartnerLogoModel> PartnerLogos { get; init; }

    /// <summary>The Causes page, the start of the donation flow (DESIGN 4 Hero and the navbar's rule).</summary>
    public required string CausesUrl { get; init; }

    /// <summary>Read About Us, the Hero's Learn More destination (DESIGN 4).</summary>
    public required string AboutUrl { get; init; }

    /// <summary>What We Do, the Welcome section's Learn more destination (DESIGN 4).</summary>
    public required string WhatWeDoUrl { get; init; }

    /// <summary>
    /// The four Hero mosaic slots in the design's tall, short, short, tall order. A <c>null</c> slot is an
    /// owner photo that has not been added yet and renders the approved neutral placeholder (DESIGN 4).
    /// </summary>
    public required IReadOnlyList<string?> HeroPhotos { get; init; }

    /// <summary>The portrait Welcome collage photo, or <c>null</c> for the placeholder (DESIGN 4).</summary>
    public string? WelcomeMainImageUrl { get; init; }

    /// <summary>The landscape Welcome collage photo, or <c>null</c> for the placeholder (DESIGN 4).</summary>
    public string? WelcomeSecondaryImageUrl { get; init; }

    /// <summary>
    /// The three What We Do pillars (DESIGN 4). The copy is static and the URLs are built by the controller
    /// from routing, so the section never guesses a category-filter link.
    /// </summary>
    public required IReadOnlyList<HomeMissionPillarModel> MissionPillars { get; init; }

    /// <summary>
    /// The owner's What We Do background photo, or <c>null</c> for the approved dark-surface fallback
    /// (DESIGN 4).
    /// </summary>
    public string? MissionBackgroundImageUrl { get; init; }

    /// <summary>The NGO listing, the Partner NGOs section's "View all NGOs" destination (DESIGN 4).</summary>
    public required string NgosUrl { get; init; }

    /// <summary>The Programmes listing, the Our Programmes section's "View all programmes" destination.</summary>
    public required string ProgrammesUrl { get; init; }

    /// <summary>
    /// The Closing CTA, Home's last section before the footer (DESIGN 4). It reuses the shared CTA Band
    /// with the approved copy, the two Causes buttons, and the optional owner photo.
    /// </summary>
    public required CtaBandModel ClosingCta { get; init; }

    /// <summary>The "Funding goal reached" percentage, computed by the service (DESIGN 4).</summary>
    public required int FundingGoalReachedPercent { get; init; }

    /// <summary>The "Programmes completed" percentage, computed by the service (DESIGN 4).</summary>
    public required int ProgrammesCompletedPercent { get; init; }

    /// <summary>The section keeps its header and shows "No active causes right now. Please check back soon."</summary>
    public bool HasFeaturedCauses => FeaturedCauses.Count > 0;

    /// <summary>The Partner NGOs section is hidden when no active NGO exists (DESIGN 4).</summary>
    public bool HasPartnerNgos => PartnerNgos.Count > 0;

    /// <summary>
    /// False when no programme matches the current filter, which shows the approved empty message
    /// "No programmes in this category yet." while the section keeps its header, chips, and action (DESIGN 4).
    /// </summary>
    public bool HasProgrammes => Programmes.Count > 0;

    /// <summary>The whole Testimonials section is hidden when nothing is published (DESIGN 4).</summary>
    public bool HasTestimonials => Testimonials.Count > 0;

    /// <summary>The compact Partners strip is hidden only when the Admin has no active partner at all.</summary>
    public bool HasPartnerLogos => PartnerLogos.Count > 0;

    /// <summary>
    /// True whenever a partner exists, so the strip always scrolls where motion is allowed. This follows
    /// the owner's instruction of 24 Oct 2026 (a continuously moving logo marquee) over DESIGN 4's
    /// six-logo threshold; reduced motion still shows the static row.
    /// </summary>
    public bool HasMarqueePartnerLogos => PartnerLogos.Count > 0;

    /// <summary>True when at least one real category chip exists beside "All".</summary>
    public bool HasProgrammeCategories => ProgrammeFilters.Count > 1;
}

/// <summary>One Home programme filter chip (DESIGN 4: "All" plus the categories).</summary>
/// <param name="Label">The chip text.</param>
/// <param name="Value">The category name, or <c>null</c> for "All".</param>
/// <param name="Url">The destination the controller built for this chip.</param>
/// <param name="IsSelected">True for the chip that produced the current tiles.</param>
public sealed record HomeProgrammeFilterModel(
    string Label,
    string? Value,
    string Url,
    bool IsSelected);

/// <summary>One What We Do pillar (DESIGN 4).</summary>
/// <param name="Title">The one-line pillar title, also the start of its link's accessible name.</param>
/// <param name="Description">The short marketing description, clamped to three lines.</param>
/// <param name="Url">The category-filtered Causes destination, built by the controller.</param>
/// <param name="IconKey">Which approved pillar icon to draw: <c>heart</c>, <c>meal</c>, or <c>education</c>.</param>
public sealed record HomeMissionPillarModel(string Title, string Description, string Url, string IconKey);

/// <summary>One corporate partner logo tile (DESIGN 4): not clickable, with the name as its alt text.</summary>
/// <param name="Name">The partner name, used for the logo's alternative text.</param>
/// <param name="LogoUrl">The stored relative logo path.</param>
public sealed record HomePartnerLogoModel(string Name, string? LogoUrl);
