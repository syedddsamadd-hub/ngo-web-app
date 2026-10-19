namespace E_project.Services.Causes;

/// <summary>
/// One active cause as the Causes page shows it (DESIGN 6.10; ARCHITECTURE Section 27). The raised
/// amount is the sum of successful donations and is computed by the query, never stored.
/// </summary>
/// <param name="Id">The cause key, used to build the details and donation destinations.</param>
/// <param name="Name">The cause title.</param>
/// <param name="Description">The cause description (the card clamps it visually).</param>
/// <param name="ImagePath">The stored relative image path, when one was uploaded.</param>
/// <param name="CategoryName">The name of the cause's category.</param>
/// <param name="NgoName">The name of the NGO that runs the cause.</param>
/// <param name="TargetAmount">The goal amount.</param>
/// <param name="RaisedAmount">The successful donations to this cause.</param>
/// <param name="CreatedAtUtc">When the cause was created (used by the newest order).</param>
public sealed record CauseListItem(
    int Id,
    string Name,
    string Description,
    string? ImagePath,
    string CategoryName,
    string NgoName,
    decimal TargetAmount,
    decimal RaisedAmount,
    DateTimeOffset CreatedAtUtc);
