namespace E_project.Services.Causes;

/// <summary>
/// One active cause as the Cause Details page shows it (DESIGN 6.11; ARCHITECTURE Section 27). The raised
/// amount and the donation count come from successful donations only and are computed, never stored.
/// </summary>
/// <param name="Id">The cause key, used to build the donation and related-cause destinations.</param>
/// <param name="Name">The cause title (the page <c>h1</c>).</param>
/// <param name="Description">The full description ("About this cause").</param>
/// <param name="HowItHelps">The Admin-entered "How your donation helps" points, one per line; empty when none are set.</param>
/// <param name="ImagePath">The stored relative image path, when one was uploaded.</param>
/// <param name="CategoryName">The name of the cause's category (the title-block chip).</param>
/// <param name="NgoId">The NGO that runs the cause, used for the NGO card's link.</param>
/// <param name="NgoName">The NGO name.</param>
/// <param name="NgoCity">The NGO city, shown beside its name when set.</param>
/// <param name="NgoLogoPath">The stored NGO logo path, or <c>null</c> for the initials placeholder.</param>
/// <param name="TargetAmount">The goal amount.</param>
/// <param name="RaisedAmount">The successful donations to this cause.</param>
/// <param name="DonationCount">How many successful donations the cause has received.</param>
/// <param name="PresetAmounts">
/// The Admin donation-settings preset buttons, ascending; empty when the settings record is missing, so no
/// amount is ever invented (DESIGN 6.11: "Preset amounts come from the Admin donation settings").
/// </param>
/// <param name="RelatedCauses">Up to three active causes for "More causes you may like" (DESIGN 6.11).</param>
public sealed record CauseDetails(
    int Id,
    string Name,
    string Description,
    IReadOnlyList<string> HowItHelps,
    string? ImagePath,
    string CategoryName,
    int NgoId,
    string NgoName,
    string? NgoCity,
    string? NgoLogoPath,
    decimal TargetAmount,
    decimal RaisedAmount,
    int DonationCount,
    IReadOnlyList<decimal> PresetAmounts,
    IReadOnlyList<CauseListItem> RelatedCauses);
