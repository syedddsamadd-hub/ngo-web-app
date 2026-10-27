using E_project.Models;

namespace E_project.ViewModels.Shared;

/// <summary>The badge styles approved in DESIGN 9.4.</summary>
public enum StatusBadgeTone
{
    /// <summary>Success, Completed (donation), Replied, Active.</summary>
    Success,

    /// <summary>Pending, Warning, Overdue; carries a warning icon.</summary>
    Warning,

    /// <summary>Failed, Error, blocking Inactive; carries an error icon.</summary>
    Error,

    /// <summary>New, Info.</summary>
    Info,

    /// <summary>Upcoming programmes.</summary>
    Upcoming,

    /// <summary>Completed (programme), Closed, non-blocking Inactive.</summary>
    Neutral
}

/// <summary>A status pill: small, always carrying text, never colour alone (DESIGN 9.4).</summary>
public sealed record StatusBadgeModel(string Text, StatusBadgeTone Tone);

/// <summary>
/// Maps the stored statuses to the approved badge styles, so no page repeats the mapping
/// (DESIGN 9.4).
/// </summary>
public static class StatusBadges
{
    /// <summary>Donation status: Success / Pending / Failed.</summary>
    public static StatusBadgeModel ForDonation(DonationStatus status) => status switch
    {
        DonationStatus.Success => new StatusBadgeModel("Success", StatusBadgeTone.Success),
        DonationStatus.Pending => new StatusBadgeModel("Pending", StatusBadgeTone.Warning),
        _ => new StatusBadgeModel("Failed", StatusBadgeTone.Error)
    };

    /// <summary>Query status: New / Replied / Closed.</summary>
    public static StatusBadgeModel ForQuery(ContactQueryStatus status) => status switch
    {
        ContactQueryStatus.Replied => new StatusBadgeModel("Replied", StatusBadgeTone.Success),
        ContactQueryStatus.Closed => new StatusBadgeModel("Closed", StatusBadgeTone.Neutral),
        _ => new StatusBadgeModel("New", StatusBadgeTone.Info)
    };

    /// <summary>Programme interest status: Active / Withdrawn.</summary>
    public static StatusBadgeModel ForInterest(ProgramInterestStatus status) => status switch
    {
        ProgramInterestStatus.Active => new StatusBadgeModel("Active", StatusBadgeTone.Success),
        _ => new StatusBadgeModel("Withdrawn", StatusBadgeTone.Neutral)
    };

    /// <summary>
    /// A record that is shown on the public site or hidden from it: Active / Inactive. A deactivated
    /// record is a blocking state (RULES Section 7), so it takes the Error row, which DESIGN 9.4 lists.
    /// </summary>
    public static StatusBadgeModel ForActive(bool isActive) => isActive
        ? new StatusBadgeModel("Active", StatusBadgeTone.Success)
        : new StatusBadgeModel("Inactive", StatusBadgeTone.Error);

    /// <summary>
    /// A record the Help Centre shows or hides: Published / Unpublished (DESIGN 8.10). Published takes the
    /// success row and unpublished the blocking Inactive row, the same reading as Active / Inactive.
    /// </summary>
    public static StatusBadgeModel ForPublished(bool isPublished) => isPublished
        ? new StatusBadgeModel("Published", StatusBadgeTone.Success)
        : new StatusBadgeModel("Unpublished", StatusBadgeTone.Error);

    /// <summary>
    /// A newsletter subscriber's state (DESIGN 8.17): Active or Unsubscribed. Opting out is a deliberate
    /// choice rather than a blocking state, so Unsubscribed takes the non-blocking Neutral row of
    /// DESIGN 9.4 (the row that lists Inactive and Closed); the mapping is recorded in TASKS Section 4.
    /// </summary>
    public static StatusBadgeModel ForSubscriber(bool isActive) => isActive
        ? new StatusBadgeModel("Active", StatusBadgeTone.Success)
        : new StatusBadgeModel("Unsubscribed", StatusBadgeTone.Neutral);

    /// <summary>Invitation status: Sent / Failed.</summary>
    public static StatusBadgeModel ForInvitation(InvitationStatus status) => status switch
    {
        // DESIGN 9.4 lists no row for "Sent"; it is mapped to the Success row (Success, Completed,
        // Replied, Active), and the mapping is recorded as an open question in TASKS Section 4.
        InvitationStatus.Sent => new StatusBadgeModel("Sent", StatusBadgeTone.Success),
        _ => new StatusBadgeModel("Failed", StatusBadgeTone.Error)
    };
}
