namespace E_project.Services.Causes;

/// <summary>
/// One category tile on the Causes page (DESIGN 6.10): the category, its icon key, and how many active
/// causes of active NGOs it holds. The count is of causes, never of donations.
/// </summary>
/// <param name="Id">The category key (used to resolve the selected tile).</param>
/// <param name="Name">The category name shown on the tile and used by the <c>category</c> query value.</param>
/// <param name="IconKey">The seeded icon key (for example <c>children-welfare</c>).</param>
/// <param name="ActiveCauseCount">Active causes of active NGOs in this category.</param>
public sealed record CauseCategorySummary(
    int Id,
    string Name,
    string IconKey,
    int ActiveCauseCount);

/// <summary>
/// One option of the NGO select in the filter bar (DESIGN 6.10). Only active NGOs that actually have
/// an active cause are listed, so a choice never leads to an avoidable empty page.
/// </summary>
/// <param name="Id">The NGO key, used by the <c>ngo</c> query value.</param>
/// <param name="Name">The NGO name.</param>
public sealed record NgoFilterOption(int Id, string Name);
