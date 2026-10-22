using System.Globalization;
using E_project.Data;
using E_project.Helpers;
using E_project.Models;
using E_project.Services.Donations;
using E_project.Services.Email;
using Microsoft.EntityFrameworkCore;

namespace E_project.Services;

/// <summary>
/// The dummy donation flow (ARCHITECTURE Section 14; PRD Section 9; RULES Section 15). Validation and the
/// demo card rules live here, not in the controller: the service checks the active cause, the amount
/// limits, the card number (digits and Luhn), the expiry, the CVV, and the payment method, then writes the
/// donation with a generated transaction reference and the status the demo rules give it.
/// <para>
/// Card values exist only as arguments of this call. Nothing is persisted, and no message written here
/// contains a card number, expiry, CVV, or name on the card (ARCHITECTURE Section 30).
/// </para>
/// </summary>
public sealed class DonationService : IDonationService
{
    /// <summary>The approved demo card that produces a Failed result (PRD Section 9).</summary>
    public const string FailedCardNumber = "4000000000000002";

    /// <summary>The approved demo card that produces a Pending result (PRD Section 9).</summary>
    public const string PendingCardNumber = "4000000000000010";

    /// <summary>The documented default limits and presets when no settings record exists (PRD Section 9).</summary>
    private static readonly decimal[] DefaultPresets = { 500m, 1000m, 2500m, 5000m };
    private const decimal DefaultMinAmount = 100m;
    private const decimal DefaultMaxAmount = 500000m;

    /// <summary>Card lengths a demo card may have; the Luhn check alone would accept shorter strings.</summary>
    private const int MinCardDigits = 13;
    private const int MaxCardDigits = 19;

    /// <summary>The approved My Donations page size (ARCHITECTURE Section 29).</summary>
    private const int HistoryPageSize = 10;

    private const string CauseMessage = "Choose an active cause.";
    private const string AmountMessage = "Enter a donation amount.";
    private const string CardNumberMessage = "Enter a valid card number.";
    private const string CardholderMessage = "Enter the name on the card.";
    private const string ExpiryMessage = "Enter a valid future expiry date.";
    private const string CvvMessage = "Enter a 3 or 4 digit CVV.";
    private const string PaymentMethodMessage = "Choose a payment method.";

    private readonly AppDbContext _context;
    private readonly IEmailService _emailService;
    private readonly ILogger<DonationService> _logger;

    public DonationService(
        AppDbContext context,
        IEmailService emailService,
        ILogger<DonationService> logger)
    {
        _context = context;
        _emailService = emailService;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<DonationSettingsSnapshot> GetSettingsAsync(CancellationToken cancellationToken = default)
    {
        var setting = await _context.DonationSettings
            .AsNoTracking()
            .OrderBy(record => record.Id)
            .FirstOrDefaultAsync(cancellationToken);

        if (setting is null)
        {
            // The seeded defaults from PRD Section 9, so the form still works on a fresh database.
            return new DonationSettingsSnapshot(
                DefaultMinAmount,
                DefaultMaxAmount,
                DefaultPresets);
        }

        var presets = setting.PresetAmounts
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(value => decimal.TryParse(
                value,
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out var amount)
                ? amount
                : (decimal?)null)
            .Where(amount => amount is > 0m)
            .Select(amount => amount!.Value)
            .Distinct()
            .OrderBy(amount => amount)
            .ToList();

        var min = setting.MinAmount > 0m ? setting.MinAmount : DefaultMinAmount;
        var max = setting.MaxAmount >= min ? setting.MaxAmount : DefaultMaxAmount;

        return new DonationSettingsSnapshot(min, max, presets);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<DonationCauseOption>> GetCauseOptionsAsync(
        CancellationToken cancellationToken = default)
    {
        var causes = await _context.Causes
            .AsNoTracking()
            .Where(cause => cause.IsActive && cause.Ngo.IsActive)
            .OrderBy(cause => cause.CauseCategory.DisplayOrder)
            .ThenBy(cause => cause.CauseCategory.Name)
            .ThenBy(cause => cause.Name)
            .Select(cause => new DonationCauseOption(
                cause.Id,
                cause.CauseCategoryId,
                cause.CauseCategory.Name,
                cause.Name,
                cause.Ngo.Name,
                cause.ImagePath))
            .ToListAsync(cancellationToken);

        return causes;
    }

    /// <inheritdoc />
    public async Task<DonationAttemptResult> DonateAsync(
        DonationRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var errors = new Dictionary<string, string>(StringComparer.Ordinal);
        var settings = await GetSettingsAsync(cancellationToken);

        var user = await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(candidate => candidate.Id == request.UserId, cancellationToken);

        if (user is null)
        {
            errors[string.Empty] = "Your session has expired. Please sign in again.";
            return DonationAttemptResult.Rejected(errors);
        }

        // The cause must still be active and belong to an active NGO (RULES Section 15).
        var cause = request.CauseId is { } causeId
            ? await _context.Causes
                .AsNoTracking()
                .Where(candidate => candidate.Id == causeId && candidate.IsActive && candidate.Ngo.IsActive)
                .Select(candidate => new { candidate.Id, candidate.NgoId })
                .FirstOrDefaultAsync(cancellationToken)
            : null;

        if (cause is null)
        {
            errors["CauseId"] = CauseMessage;
        }

        if (request.Amount <= 0m)
        {
            errors["Amount"] = AmountMessage;
        }
        else if (request.Amount < settings.MinAmount || request.Amount > settings.MaxAmount)
        {
            errors["Amount"] =
                $"The amount must be between {Money.Format(settings.MinAmount)} and {Money.Format(settings.MaxAmount)}.";
        }

        if (!Enum.IsDefined(request.PaymentMethod))
        {
            errors["PaymentMethod"] = PaymentMethodMessage;
        }

        var cardDigits = NormalizeCardNumber(request.CardNumber);
        if (cardDigits is null || cardDigits.Length is < MinCardDigits or > MaxCardDigits || !PassesLuhn(cardDigits))
        {
            errors["CardNumber"] = CardNumberMessage;
        }

        var cardholder = request.CardholderName?.Trim() ?? string.Empty;
        if (cardholder.Length == 0 || cardholder.Length > 100)
        {
            errors["CardholderName"] = CardholderMessage;
        }

        if (!ExpiryIsCurrentOrFuture(request.Expiry))
        {
            errors["Expiry"] = ExpiryMessage;
        }

        var cvv = request.Cvv?.Trim() ?? string.Empty;
        if (cvv.Length is < 3 or > 4 || !cvv.All(char.IsAsciiDigit))
        {
            errors["Cvv"] = CvvMessage;
        }

        if (errors.Count > 0)
        {
            // Nothing is written for an invalid attempt, so a bad card cannot leave a Failed record.
            return DonationAttemptResult.Rejected(errors);
        }

        var status = DemoStatusFor(cardDigits!);

        var donation = new Donation
        {
            UserId = user.Id,
            CauseId = cause!.Id,
            Amount = request.Amount,
            PaymentMethod = request.PaymentMethod,
            TransactionReference = CreateReference(),
            Status = status,
            IsAnonymous = request.IsAnonymous,
            CreatedAtUtc = DateTimeOffset.UtcNow
        };

        _context.Donations.Add(donation);
        await _context.SaveChangesAsync(cancellationToken);

        if (status == DonationStatus.Success)
        {
            await SendConfirmationAsync(user, donation, cause.NgoId, cancellationToken);
        }

        return DonationAttemptResult.Created(donation.Id);
    }

    /// <inheritdoc />
    public async Task<DonationReceipt?> GetReceiptAsync(
        int donationId,
        string userId,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            return null;
        }

        // No active-record filters here: a receipt stays readable after the cause or NGO is deactivated
        // (ARCHITECTURE Section 14), but only its owner can open it.
        var receipt = await _context.Donations
            .AsNoTracking()
            .Where(donation => donation.Id == donationId && donation.UserId == userId)
            .Select(donation => new DonationReceipt(
                donation.Id,
                donation.TransactionReference,
                donation.Status,
                donation.Amount,
                donation.PaymentMethod,
                donation.IsAnonymous,
                donation.CreatedAtUtc,
                donation.CauseId,
                donation.Cause.Name,
                donation.Cause.NgoId,
                donation.Cause.Ngo.Name,
                donation.User.Email,
                donation.User.FullName))
            .FirstOrDefaultAsync(cancellationToken);

        return receipt;
    }

    /// <inheritdoc />
    public async Task<DonationHistoryPage> GetHistoryAsync(
        string userId,
        DonationHistoryQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        if (string.IsNullOrWhiteSpace(userId))
        {
            return new DonationHistoryPage(
                PagedResult<DonationHistoryItem>.Empty(HistoryPageSize),
                0m,
                0,
                0,
                Array.Empty<int>());
        }

        // One owner-scoped source feeds the rows, the summary, and the years, so no read can widen past
        // the signed-in user (RULES Section 9.2).
        var donations = _context.Donations
            .AsNoTracking()
            .Where(donation => donation.UserId == userId);

        // The summary figures never move with the filters, because DESIGN 7.3 shows them above the
        // filter row; they match My Profile's "Total donated" and "Donations made" (DESIGN 7.2).
        var totalDonated = await donations
            .Where(donation => donation.Status == DonationStatus.Success)
            .SumAsync(donation => (decimal?)donation.Amount, cancellationToken) ?? 0m;

        var donationsMade = await donations.CountAsync(cancellationToken);

        var causesSupported = await donations
            .Where(donation => donation.Status == DonationStatus.Success)
            .Select(donation => donation.CauseId)
            .Distinct()
            .CountAsync(cancellationToken);

        // The year filter is a Pakistan-time year (ARCHITECTURE Section 29). The stored values are read
        // once, so the offset never has to be translated into SQL, and a year without donations is
        // treated as "all years".
        var timestamps = await donations
            .Select(donation => donation.CreatedAtUtc)
            .ToListAsync(cancellationToken);

        var years = timestamps
            .Select(PakistanTime.ToPakistanDate)
            .Select(date => date.Year)
            .Distinct()
            .OrderByDescending(year => year)
            .ToList();

        var filtered = donations;

        if (query.Status is { } status)
        {
            filtered = filtered.Where(donation => donation.Status == status);
        }

        if (query.Year is { } requested && years.Contains(requested))
        {
            var startUtc = PakistanYearStartUtc(requested);
            var endUtc = PakistanYearStartUtc(requested + 1);
            filtered = filtered.Where(
                donation => donation.CreatedAtUtc >= startUtc && donation.CreatedAtUtc < endUtc);
        }

        var totalCount = await filtered.CountAsync(cancellationToken);
        var totalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)HistoryPageSize);
        var page = totalPages == 0 ? 1 : Math.Clamp(query.Page, 1, totalPages);

        var items = await filtered
            .OrderByDescending(donation => donation.CreatedAtUtc)
            .ThenByDescending(donation => donation.Id)
            .Skip((page - 1) * HistoryPageSize)
            .Take(HistoryPageSize)
            .Select(donation => new DonationHistoryItem(
                donation.Id,
                donation.TransactionReference,
                donation.Status,
                donation.Amount,
                donation.PaymentMethod,
                donation.CreatedAtUtc,
                donation.CauseId,
                donation.Cause.Name,
                donation.Cause.NgoId,
                donation.Cause.Ngo.Name))
            .ToListAsync(cancellationToken);

        return new DonationHistoryPage(
            new PagedResult<DonationHistoryItem>(items, page, HistoryPageSize, totalCount),
            totalDonated,
            donationsMade,
            causesSupported,
            years);
    }

    /// <summary>The UTC instant a Pakistan-time year starts (01 January, 00:00 UTC+5).</summary>
    private static DateTimeOffset PakistanYearStartUtc(int year) =>
        new DateTimeOffset(year, 1, 1, 0, 0, 0, PakistanTime.Offset).ToUniversalTime();

    /// <summary>
    /// The approved demo outcome (PRD Section 9): the failing card fails, the pending card pends, and any
    /// other Luhn-valid number succeeds. The client never supplies the status.
    /// </summary>
    public static DonationStatus DemoStatusFor(string cardDigits) =>
        cardDigits == FailedCardNumber
            ? DonationStatus.Failed
            : cardDigits == PendingCardNumber
                ? DonationStatus.Pending
                : DonationStatus.Success;

    /// <summary>Digits only, or <c>null</c> when the value contains anything else.</summary>
    private static string? NormalizeCardNumber(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        var digits = new string(value.Where(character => character is not (' ' or '-')).ToArray());

        return digits.Length > 0 && digits.All(char.IsAsciiDigit) ? digits : null;
    }

    /// <summary>The standard Luhn checksum.</summary>
    public static bool PassesLuhn(string digits)
    {
        var sum = 0;
        var doubleDigit = false;

        for (var index = digits.Length - 1; index >= 0; index--)
        {
            var digit = digits[index] - '0';

            if (doubleDigit)
            {
                digit *= 2;

                if (digit > 9)
                {
                    digit -= 9;
                }
            }

            sum += digit;
            doubleDigit = !doubleDigit;
        }

        return digits.Length > 0 && sum % 10 == 0;
    }

    /// <summary>
    /// Reads <c>MM/YY</c> or <c>MM/YYYY</c> and accepts the current month or later, because a card is
    /// valid through the end of its expiry month. The month is compared in Pakistan time.
    /// </summary>
    private static bool ExpiryIsCurrentOrFuture(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        var parts = value.Trim().Split('/', StringSplitOptions.TrimEntries);
        if (parts.Length != 2
            || !int.TryParse(parts[0], NumberStyles.None, CultureInfo.InvariantCulture, out var month)
            || !int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out var yearPart)
            || month is < 1 or > 12)
        {
            return false;
        }

        var year = parts[1].Length switch
        {
            2 => 2000 + yearPart,
            4 => yearPart,
            _ => 0
        };

        if (year == 0)
        {
            return false;
        }

        var now = PakistanTime.ToPakistan(DateTimeOffset.UtcNow);

        return (year, month).CompareTo((now.Year, now.Month)) >= 0;
    }

    /// <summary>A short unique-looking demo reference; it is not a payment processor reference.</summary>
    private static string CreateReference() =>
        $"GA-{DateTimeOffset.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";

    /// <summary>
    /// The confirmation email for a successful donation (PRD Section 9). The wording is a placeholder
    /// until the owner approves email copy (TASKS Section 4); a send failure is logged and never breaks
    /// the flow, because <see cref="IEmailService"/> reports failure instead of throwing.
    /// </summary>
    private async Task SendConfirmationAsync(
        ApplicationUser user,
        Donation donation,
        int ngoId,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(user.Email))
        {
            return;
        }

        var ngoName = await _context.Ngos
            .AsNoTracking()
            .Where(ngo => ngo.Id == ngoId)
            .Select(ngo => ngo.Name)
            .FirstOrDefaultAsync(cancellationToken) ?? string.Empty;

        var causeName = await _context.Causes
            .AsNoTracking()
            .Where(cause => cause.Id == donation.CauseId)
            .Select(cause => cause.Name)
            .FirstOrDefaultAsync(cancellationToken) ?? string.Empty;

        var message = new EmailMessage
        {
            ToEmail = user.Email,
            ToName = user.FullName,
            Subject = "Your Give-AID donation receipt",
            Heading = "Thank you for your donation",
            Paragraphs = new[]
            {
                $"We received your donation of {Money.Format(donation.Amount)} to {causeName} ({ngoName}).",
                $"Reference: {donation.TransactionReference}",
                $"Date: {PakistanTime.FormatDateTime(donation.CreatedAtUtc)}"
            },
            Note = "This is a demo payment. No real money was charged and your card details were not stored."
        };

        if (!await _emailService.SendAsync(message, cancellationToken))
        {
            // No address, card value, or reference-to-a-person in the log (ARCHITECTURE Section 30).
            _logger.LogWarning("The donation confirmation email was not sent for donation {DonationId}.", donation.Id);
        }
    }
}
