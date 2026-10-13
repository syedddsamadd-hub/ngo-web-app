namespace E_project.Models;

/// <summary>Dummy payment method chosen on the demo donation form.</summary>
public enum PaymentMethod
{
    Credit = 1,
    Debit = 2
}

/// <summary>Result of the dummy payment validation.</summary>
public enum DonationStatus
{
    Success = 1,
    Pending = 2,
    Failed = 3
}

/// <summary>
/// A dummy donation by an authenticated user for one cause
/// (ARCHITECTURE Sections 6.2, 14, and 28.2). Donations are never deleted and never
/// cascade-delete; no card, CVV, or bank data is stored.
/// </summary>
public class Donation
{
    public int Id { get; set; }

    public string UserId { get; set; } = string.Empty;

    public int CauseId { get; set; }

    public decimal Amount { get; set; }

    public PaymentMethod PaymentMethod { get; set; }

    public string TransactionReference { get; set; } = string.Empty;

    public DonationStatus Status { get; set; }

    public bool IsAnonymous { get; set; }

    public DateTimeOffset CreatedAtUtc { get; set; }

    public ApplicationUser User { get; set; } = null!;

    public Cause Cause { get; set; } = null!;
}
