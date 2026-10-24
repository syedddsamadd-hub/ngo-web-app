namespace E_project.Services.Home;

/// <summary>
/// One cause as the Home "Featured Causes" section needs it (ARCHITECTURE Section 21; DESIGN 4). The
/// raised amount is the sum of successful donations, and the percentage is calculated by the service with
/// the shared helper, so the view never measures anything (ARCHITECTURE 22.1).
/// </summary>
/// <param name="Id">The cause key, used to build the details and donation destinations.</param>
/// <param name="Name">The cause title.</param>
/// <param name="Description">The cause description; the card clamps three lines visually.</param>
/// <param name="ImagePath">The stored relative image path, when one was uploaded.</param>
/// <param name="CategoryName">The cause category shown as the card's pill.</param>
/// <param name="TargetAmount">The goal amount.</param>
/// <param name="RaisedAmount">Successful donations to this cause.</param>
/// <param name="ProgressPercent">Raised over goal, rounded and clamped 0 to 100.</param>
public sealed record HomeCauseCard(
    int Id,
    string Name,
    string Description,
    string? ImagePath,
    string CategoryName,
    decimal TargetAmount,
    decimal RaisedAmount,
    int ProgressPercent);

/// <summary>
/// One NGO as a Home "Partner NGOs" card (ARCHITECTURE Section 21; DESIGN 5). The figures come from
/// active causes and successful donations only (ARCHITECTURE 22.2).
/// </summary>
/// <param name="Id">The NGO key, used to build the details destination.</param>
/// <param name="Name">The NGO name.</param>
/// <param name="Description">The description shortened for the card's two lines.</param>
/// <param name="CoverImagePath">The stored cover path, or <c>null</c> for the placeholder.</param>
/// <param name="LogoPath">The stored logo path, or <c>null</c> for the initials.</param>
/// <param name="RegistrationNumber">Shown as the "Registered NGO" badge only when it exists.</param>
/// <param name="City">The NGO's city.</param>
/// <param name="Province">The NGO's province.</param>
/// <param name="Categories">The distinct categories of the NGO's active causes, in display order.</param>
/// <param name="RaisedAmount">Successful donations to the NGO's active causes.</param>
/// <param name="CauseCount">The number of the NGO's active causes.</param>
/// <param name="ProgrammeCount">The number of the NGO's active programmes.</param>
public sealed record HomeNgoCard(
    int Id,
    string Name,
    string? Description,
    string? CoverImagePath,
    string? LogoPath,
    string? RegistrationNumber,
    string City,
    string Province,
    IReadOnlyList<string> Categories,
    decimal RaisedAmount,
    int CauseCount,
    int ProgrammeCount);

/// <summary>
/// One programme as a Home tile (ARCHITECTURE Section 21; DESIGN 4): the tile shows a date for an upcoming
/// programme or <c>Completed</c> for a finished one.
/// </summary>
/// <param name="Id">The programme key, used to build the details destination.</param>
/// <param name="Name">The programme name.</param>
/// <param name="ImagePath">The stored relative image path, when one was uploaded.</param>
/// <param name="CategoryName">The programme area's name.</param>
/// <param name="StartDate">The first day of the programme.</param>
/// <param name="EndDate">The last day, or <c>null</c> for a single-day programme.</param>
/// <param name="IsCompleted">True when the start date is before today in Pakistan time.</param>
public sealed record HomeProgrammeTile(
    int Id,
    string Name,
    string? ImagePath,
    string CategoryName,
    DateOnly StartDate,
    DateOnly? EndDate,
    bool IsCompleted);

/// <summary>
/// One active testimonial of the Home carousel (ARCHITECTURE 22.4). The Admin enters and orders these;
/// Home shows at most six in <c>DisplayOrder</c>.
/// </summary>
/// <param name="Id">The testimonial key.</param>
/// <param name="Quote">The quote, plain text.</param>
/// <param name="AuthorName">The author's name.</param>
/// <param name="RoleOrOrganization">The author's role or organization, shown under the name.</param>
/// <param name="AvatarPath">The stored avatar path, or <c>null</c> for the initials.</param>
public sealed record HomeTestimonialItem(
    int Id,
    string Quote,
    string AuthorName,
    string RoleOrOrganization,
    string? AvatarPath);

/// <summary>
/// One photo of the Home gallery masonry (DESIGN 4): the latest eight uploaded items whose image file
/// exists. Home links every photo to the Gallery page, so no story destination is needed.
/// </summary>
/// <param name="Id">The gallery item key.</param>
/// <param name="ImagePath">The stored relative image path.</param>
/// <param name="Alt">The image's alternative text (the item's title; the model has no caption field).</param>
public sealed record HomeGalleryPhoto(int Id, string ImagePath, string Alt);

/// <summary>
/// One corporate partner logo of the Home marquee (DESIGN 4): active partners with a usable logo file,
/// in alphabetical order. The logo is the partner's name for alternative text.
/// </summary>
/// <param name="Id">The partner key.</param>
/// <param name="Name">The partner name.</param>
/// <param name="LogoPath">The stored relative logo path.</param>
public sealed record HomePartnerLogo(int Id, string Name, string LogoPath);

/// <summary>
/// One slot of the static Hero mosaic (DESIGN 4). The photos are owner-supplied files under
/// <c>wwwroot/images/hero/</c>, not database content, so a missing file leaves <see cref="Url"/> null and
/// the view shows the approved neutral placeholder in that slot instead.
/// </summary>
/// <param name="Url">The relative photo path, or <c>null</c> when the owner's file has not been added.</param>
public sealed record HomeHeroPhoto(string? Url);

/// <summary>
/// The static owner-supplied Home artwork (DESIGN 4): the four Hero mosaic photos and the two Welcome
/// collage photos. Every path is checked against <c>wwwroot</c>, so a file that has not been added yet is
/// reported as <c>null</c> and the section shows its approved placeholder rather than a broken image.
/// </summary>
/// <param name="HeroPhotos">Four slots in the design's tall, short, short, tall order.</param>
/// <param name="WelcomeMainImageUrl">The portrait Welcome photo, or <c>null</c>.</param>
/// <param name="WelcomeSecondaryImageUrl">The landscape Welcome photo, or <c>null</c>.</param>
public sealed record HomeMedia(
    IReadOnlyList<HomeHeroPhoto> HeroPhotos,
    string? WelcomeMainImageUrl,
    string? WelcomeSecondaryImageUrl,
    string? MissionBackgroundImageUrl);

/// <summary>
/// Everything the Home page needs in one call (ARCHITECTURE Section 21 and 22): the four data-contract
/// sections plus the gallery, the corporate partner logos, the two Welcome progress percentages, and the
/// static owner artwork. Every figure is computed here or by the database; nothing is stored.
/// </summary>
/// <param name="FeaturedCauses">Up to three active causes of active NGOs, featured first (ARCHITECTURE 22.1).</param>
/// <param name="PartnerNgos">Up to three active NGOs with their figures (ARCHITECTURE 22.2).</param>
/// <param name="Programmes">The first eight eligible programmes of the selected category (ARCHITECTURE 22.3).</param>
/// <param name="ProgrammeCategories">The active programme categories offered as Home filter chips.</param>
/// <param name="SelectedProgrammeCategory">The resolved category, or <c>null</c> when all programmes are shown.</param>
/// <param name="Testimonials">Up to six active testimonials in the Admin's order (ARCHITECTURE 22.4).</param>
/// <param name="GalleryPhotos">The latest eight gallery items whose image file exists (DESIGN 4).</param>
/// <param name="PartnerLogos">Every active corporate partner whose logo file exists, by name (DESIGN 4).</param>
/// <param name="FundingGoalReachedPercent">
/// Raised over target across the active causes of active NGOs, rounded and clamped (DESIGN 4).
/// </param>
/// <param name="ProgrammesCompletedPercent">
/// Completed active programmes over all active programmes of active NGOs, rounded and clamped (DESIGN 4).
/// </param>
public sealed record HomePageData(
    IReadOnlyList<HomeCauseCard> FeaturedCauses,
    IReadOnlyList<HomeNgoCard> PartnerNgos,
    IReadOnlyList<HomeProgrammeTile> Programmes,
    IReadOnlyList<string> ProgrammeCategories,
    string? SelectedProgrammeCategory,
    IReadOnlyList<HomeTestimonialItem> Testimonials,
    IReadOnlyList<HomeGalleryPhoto> GalleryPhotos,
    IReadOnlyList<HomePartnerLogo> PartnerLogos,
    int FundingGoalReachedPercent,
    int ProgrammesCompletedPercent,
    HomeMedia Media);
