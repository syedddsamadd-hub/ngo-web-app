using E_project.Services.Home;

namespace E_project.Services;

/// <summary>
/// The Home page's data (ARCHITECTURE Sections 21 and 22; TASKS P6-01). The Home controller asks for one
/// snapshot and maps it to the Home ViewModel; the Home views themselves query nothing.
/// <para>
/// Every rule the sections depend on lives in this service: the featured-first cause selection with its
/// percentage, the NGO figures and category chips, the programme category scope with its eight-tile cap,
/// the active testimonials in the Admin's order, the gallery and partner assets that really exist, and the
/// two Welcome progress percentages.
/// </para>
/// </summary>
public interface IHomeService
{
    /// <summary>
    /// Returns the whole Home page snapshot. <paramref name="programmeCategory"/> is the requested
    /// programme category name; it is resolved against the active categories, so an unknown or deactivated
    /// value means "all programmes" (ARCHITECTURE 22.3).
    /// </summary>
    Task<HomePageData> GetPageAsync(
        string? programmeCategory = null,
        CancellationToken cancellationToken = default);
}
