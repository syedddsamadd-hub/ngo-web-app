namespace E_project.ViewModels.MyAccount;

/// <summary>
/// The signed-in user's summary shown at the top of the account navigation (DESIGN 7.1): avatar initial,
/// full name, email, and the "Member since {month year}" line. The navigation partial works out the
/// current item from the route, so no page has to pass it.
/// </summary>
/// <param name="FullName">The user's full name.</param>
/// <param name="Email">The account email, truncated in the card when it is long.</param>
/// <param name="MemberSince">The creation month and year, already formatted ("October 2026").</param>
public sealed record AccountNavViewModel(string FullName, string Email, string MemberSince)
{
    /// <summary>The single uppercase letter in the avatar circle; a dash when the name is empty.</summary>
    public string Initial
    {
        get
        {
            var trimmed = FullName.Trim();
            return trimmed.Length == 0 ? "-" : trimmed[..1].ToUpperInvariant();
        }
    }
}
