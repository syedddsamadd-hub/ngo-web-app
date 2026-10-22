namespace E_project.Services.Profiles;

/// <summary>
/// Everything the My Profile page shows (DESIGN 7.2): the profile card values, the completeness flag,
/// and the three overview figures. The email is read-only; the caller never updates it through this record.
/// </summary>
/// <param name="FullName">The account's full name.</param>
/// <param name="Email">The account email, always read-only.</param>
/// <param name="PhoneNumber">The saved phone number, or <c>null</c> while the profile is incomplete.</param>
/// <param name="DateOfBirth">The optional date of birth.</param>
/// <param name="Address">The saved address, or <c>null</c> while the profile is incomplete.</param>
/// <param name="Profession">The optional profession.</param>
/// <param name="IsComplete">True when the profile-completed flag is set and phone and address are present.</param>
/// <param name="TotalDonated">The sum of the user's successful donations.</param>
/// <param name="DonationsMade">How many donation rows the user has, matching the My Donations history.</param>
/// <param name="ProgramsOfInterest">How many Active programme interests the user has.</param>
public sealed record ProfileOverview(
    string FullName,
    string Email,
    string? PhoneNumber,
    DateOnly? DateOfBirth,
    string? Address,
    string? Profession,
    bool IsComplete,
    decimal TotalDonated,
    int DonationsMade,
    int ProgramsOfInterest);

/// <summary>The editable profile fields (DESIGN 7.2). Full name is editable; email never is.</summary>
public sealed record ProfileUpdateRequest(
    string FullName,
    string PhoneNumber,
    DateOnly? DateOfBirth,
    string Address,
    string? Profession);

/// <summary>
/// The result of saving the profile. The controller logs the error codes and never the field values,
/// so a failed save cannot leak the address or phone number (ARCHITECTURE Section 30).
/// </summary>
public sealed record ProfileUpdateResult(bool Succeeded, IReadOnlyList<string> ErrorCodes);
