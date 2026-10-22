namespace E_project.ViewModels.MyAccount;

/// <summary>One overview stat card on My Profile (DESIGN 7.2): a value and its label.</summary>
public sealed record ProfileStatModel(string Label, string Value);

/// <summary>One read-only label and value row in the profile card (DESIGN 7.2).</summary>
public sealed record ProfileDetailModel(string Label, string Value);

/// <summary>
/// The My Profile page (DESIGN 7.2). The same page serves the read-only card and the in-place edit form,
/// so the account navigation and header stay in one place.
/// </summary>
/// <param name="Navigation">The shared account navigation's user summary.</param>
/// <param name="Stats">Total donated, donations made, and programmes of interest.</param>
/// <param name="Details">The six read-only profile rows.</param>
/// <param name="IsProfileComplete">Whether the incomplete-profile banner is needed.</param>
/// <param name="IsEditing">True while the edit form is shown.</param>
/// <param name="Edit">The edit form values.</param>
/// <param name="CompleteProfileUrl">The Complete Profile destination for the banner.</param>
/// <param name="HasPassword">True for a local account; false for a Google-only account.</param>
/// <param name="ChangePassword">The Change password card's fields and errors.</param>
public sealed record MyProfileViewModel(
    AccountNavViewModel Navigation,
    IReadOnlyList<ProfileStatModel> Stats,
    IReadOnlyList<ProfileDetailModel> Details,
    bool IsProfileComplete,
    bool IsEditing,
    EditProfileViewModel Edit,
    string CompleteProfileUrl,
    bool HasPassword,
    ChangePasswordViewModel ChangePassword);
