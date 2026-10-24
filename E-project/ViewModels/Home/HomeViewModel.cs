using E_project.ViewModels.Shared;

namespace E_project.ViewModels.Home;

/// <summary>
/// The Home page data contract (ARCHITECTURE Section 21; TASKS P6-01). The controller supplies one model
/// per section from <c>IHomeService</c>, and the sections themselves are built by P6-02 to P6-07.
/// <para>
/// Each section's approved empty state is decided by its <c>Has…</c> flag, which is derived from the data:
/// Featured Causes, Our Programmes, and Gallery keep their header and show their approved message, while
/// Partner NGOs and Testimonials hide the whole section (DESIGN Section 4). The Welcome progress bars are
/// always shown and never hidden because of empty data.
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

    /// <summary>The latest eight gallery photos, every one linking to the Gallery page (DESIGN 4).</summary>
    public required IReadOnlyList<HomeGalleryPhotoModel> GalleryPhotos { get; init; }

    /// <summary>The corporate partner logos of the marquee, alphabetically (DESIGN 4).</summary>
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

    /// <summary>The Gallery page, the destination of every photo and the "View gallery" button (DESIGN 4).</summary>
    public required string GalleryUrl { get; init; }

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

    /// <summary>The Gallery keeps its header and shows "No photos yet. Please check back soon." (DESIGN 4).</summary>
    public bool HasGalleryPhotos => GalleryPhotos.Count > 0;

    /// <summary>The whole corporate Partners section is hidden when no partner has a usable logo (DESIGN 4).</summary>
    public bool HasPartnerLogos => PartnerLogos.Count > 0;

    /// <summary>Six or more logos scroll; fewer than six show the approved static, wrapping row (DESIGN 4).</summary>
    public bool HasMarqueePartnerLogos => PartnerLogos.Count >= 6;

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

/// <summary>One Home gallery photo (DESIGN 4): the whole tile is a link to the Gallery page.</summary>
/// <param name="ImageUrl">The stored relative image path, which the controller also confirmed exists.</param>
/// <param name="Alt">The image's alternative text.</param>
/// <param name="Url">The Gallery page destination.</param>
public sealed record HomeGalleryPhotoModel(string ImageUrl, string Alt, string Url);

/// <summary>One corporate partner logo tile (DESIGN 4): not clickable, with the name as its alt text.</summary>
/// <param name="Name">The partner name, used for the logo's alternative text.</param>
/// <param name="LogoUrl">The stored relative logo path.</param>
public sealed record HomePartnerLogoModel(string Name, string LogoUrl);
