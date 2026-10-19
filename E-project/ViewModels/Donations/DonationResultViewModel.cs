using E_project.Helpers;
using E_project.Models;

namespace E_project.ViewModels.Donations;

/// <summary>
/// One donation result page (DESIGN 6.12; PRD Section 9): success, failed, or pending. The approved
/// heading, the receipt rows, and every destination are built here or by the controller, so the view
/// chooses nothing. The result belongs to the signed-in donor only (RULES Section 15).
/// </summary>
public sealed class DonationResultViewModel
{
    public required int DonationId { get; init; }

    public required DonationStatus Status { get; init; }

    /// <summary>The approved heading for the status; success greets the donor unless they gave anonymously.</summary>
    public required string Heading { get; init; }

    /// <summary>The document title text, kept in the "Page | Give-AID" format.</summary>
    public required string DocumentTitle { get; init; }

    /// <summary>The plain explanation shown under the heading for failed and pending results.</summary>
    public string? Message { get; init; }

    public required string Reference { get; init; }

    public required decimal Amount { get; init; }

    public required string CauseName { get; init; }

    public required string CauseUrl { get; init; }

    public required string NgoName { get; init; }

    public required string NgoUrl { get; init; }

    public required DateTimeOffset CreatedAtUtc { get; init; }

    /// <summary>DESIGN 6.12 shows the demo method as "Card (demo)".</summary>
    public string PaymentMethodLabel => "Card (demo)";

    public string StatusLabel => Status switch
    {
        DonationStatus.Success => "Success",
        DonationStatus.Pending => "Pending",
        _ => "Failed"
    };

    public string AmountLabel => Money.Format(Amount);

    /// <summary>"12 Oct 2026, 3:45 PM" in Pakistan time (ARCHITECTURE Section 29).</summary>
    public string CreatedAtLabel => PakistanTime.FormatDateTime(CreatedAtUtc);

    /// <summary>Shown on a successful result only (DESIGN 6.12).</summary>
    public string? ConfirmationEmail { get; init; }

    /// <summary>Success and pending: "View my donations"; failed: "Try again" keeps cause and amount.</summary>
    public required string PrimaryActionLabel { get; init; }

    public required string PrimaryActionUrl { get; init; }

    public string? SecondaryActionLabel { get; init; }

    public string? SecondaryActionUrl { get; init; }
}
