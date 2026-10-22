using System.ComponentModel.DataAnnotations;
using E_project.Data;
using E_project.Helpers;
using E_project.Models;
using E_project.Options;
using E_project.Services.Email;
using E_project.Services.Invitations;
using E_project.Services.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace E_project.Services;

/// <summary>
/// Friend invitation emails (PRD Section 13; DESIGN 7.5; RULES Section 12).
/// <para>
/// The checks run in this order: the address is trimmed and validated, the 7-day rule is answered from the
/// recorded invitations, the 5-per-24-hour limit is counted in memory, and only then is the email sent and
/// the row written. A duplicate therefore never spends the daily quota, and a rejected attempt never mails
/// an address or writes a row.
/// </para>
/// <para>
/// The recipient address never reaches the log, and a delivery failure is recorded as Failed without
/// undoing the attempt (PRD 13; ARCHITECTURE Section 30).
/// </para>
/// </summary>
public sealed class FriendInvitationService : IFriendInvitationService
{
    /// <summary>Address length, matching the stored column (ARCHITECTURE Section 28.3).</summary>
    private const int MaxEmailLength = 254;

    /// <summary>The approved invitations page size (ARCHITECTURE Section 29).</summary>
    private const int PageSize = 10;

    /// <summary>The approved personal-message length (PRD Section 13; DESIGN 7.5).</summary>
    private const int MessageMaxLength = 300;

    /// <summary>How long one recipient stays unavailable to the same sender (RULES Section 12).</summary>
    private const int RecipientRepeatDays = 7;

    private const string InvalidEmailMessage = "Enter a valid email address.";
    private const string AlreadyInvitedMessage = "You already invited this friend in the last 7 days.";
    private const string LimitReachedMessage =
        "You can send up to 5 invitations per day. Please try again tomorrow.";

    private static readonly EmailAddressAttribute EmailValidator = new();

    private readonly AppDbContext _context;
    private readonly IRateLimitService _rateLimitService;
    private readonly IEmailService _emailService;
    private readonly AppOptions _appOptions;
    private readonly ILogger<FriendInvitationService> _logger;

    public FriendInvitationService(
        AppDbContext context,
        IRateLimitService rateLimitService,
        IEmailService emailService,
        IOptions<AppOptions> appOptions,
        ILogger<FriendInvitationService> logger)
    {
        _context = context;
        _rateLimitService = rateLimitService;
        _emailService = emailService;
        _appOptions = appOptions.Value;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<InvitationOutcome> SendAsync(
        InvitationRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var email = NormalizeEmail(request.RecipientEmail);

        if (!IsValidEmail(email))
        {
            return InvitationOutcome.Rejected(
                InvitationOutcomeKind.InvalidRecipient,
                email,
                InvalidEmailMessage);
        }

        // The same recipient at most once every 7 days (PRD 13; RULES 12). Only a successful send
        // counts, so a failed attempt can be retried without waiting a week.
        var recentCutoff = DateTimeOffset.UtcNow.AddDays(-RecipientRepeatDays);
        var alreadyInvited = await _context.FriendInvitations
            .AsNoTracking()
            .AnyAsync(
                invitation => invitation.SenderUserId == request.SenderUserId
                    && invitation.RecipientEmail == email
                    && invitation.Status == InvitationStatus.Sent
                    && invitation.CreatedAtUtc > recentCutoff,
                cancellationToken);

        if (alreadyInvited)
        {
            return InvitationOutcome.Rejected(
                InvitationOutcomeKind.AlreadyInvited,
                email,
                AlreadyInvitedMessage);
        }

        // At most 5 invitations per user per 24 hours (ARCHITECTURE Section 29). A refused attempt does
        // not spend the counter.
        var limit = _rateLimitService.TryConsume(RateLimitPolicy.InvitationPerUser, request.SenderUserId);
        if (!limit.Allowed)
        {
            _logger.LogInformation(
                "An invitation was not sent because the {Policy} limit was reached.",
                limit.PolicyName);

            return InvitationOutcome.Rejected(
                InvitationOutcomeKind.LimitReached,
                email,
                LimitReachedMessage);
        }

        var preview = BuildPreview(request.SenderFullName, request.PersonalMessage);
        var message = new EmailMessage
        {
            ToEmail = email,
            Subject = preview.Subject,
            Heading = preview.Heading,
            Paragraphs = preview.Paragraphs,
            Action = new EmailAction(preview.ActionLabel, preview.ActionUrl),
            Note = preview.Note
        };

        var sent = await _emailService.SendAsync(message, cancellationToken);

        // Every attempt is recorded with its status (PRD 13), and a failure never undoes the request.
        _context.FriendInvitations.Add(new FriendInvitation
        {
            SenderUserId = request.SenderUserId,
            RecipientEmail = email,
            Message = string.IsNullOrWhiteSpace(request.PersonalMessage)
                ? null
                : Trimmed(request.PersonalMessage),
            Status = sent ? InvitationStatus.Sent : InvitationStatus.Failed,
            CreatedAtUtc = DateTimeOffset.UtcNow
        });

        await _context.SaveChangesAsync(cancellationToken);

        if (!sent)
        {
            // No address in the log (ARCHITECTURE Section 30).
            _logger.LogWarning("An invitation email was not sent; the attempt is recorded as Failed.");
        }

        return InvitationOutcome.Sent(email);
    }

    /// <inheritdoc />
    public async Task<InvitationListing> GetHistoryAsync(
        string senderUserId,
        int page,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(senderUserId);

        var invitations = _context.FriendInvitations
            .AsNoTracking()
            .Where(invitation => invitation.SenderUserId == senderUserId);

        var totalCount = await invitations.CountAsync(cancellationToken);
        var totalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)PageSize);
        var currentPage = totalPages == 0 ? 1 : Math.Clamp(page, 1, totalPages);

        var items = await invitations
            .OrderByDescending(invitation => invitation.CreatedAtUtc)
            .ThenByDescending(invitation => invitation.Id)
            .Skip((currentPage - 1) * PageSize)
            .Take(PageSize)
            .Select(invitation => new InvitationListItem(
                invitation.Id,
                invitation.RecipientEmail,
                invitation.CreatedAtUtc,
                invitation.Status))
            .ToListAsync(cancellationToken);

        return new InvitationListing(
            new PagedResult<InvitationListItem>(items, currentPage, PageSize, totalCount));
    }

    /// <inheritdoc />
    public InvitationPreview BuildPreview(string senderFullName, string? personalMessage)
    {
        var senderName = string.IsNullOrWhiteSpace(senderFullName)
            ? "A Give-AID supporter"
            : senderFullName.Trim();

        var paragraphs = new List<string>
        {
            "Hello,",
            $"{senderName} invited you to join Give-AID, where partner NGOs share their causes, "
                + "programmes, and stories in one place."
        };

        if (!string.IsNullOrWhiteSpace(personalMessage))
        {
            paragraphs.Add($"{senderName} wrote:\n{Trimmed(personalMessage)}");
        }

        paragraphs.Add(
            "If you would like to help, you can create an account and support a cause or follow a programme.");

        return new InvitationPreview(
            "You're invited to Give-AID",
            "Your friend invited you to Give-AID",
            paragraphs,
            "Create an account",
            RegisterUrl(),
            "If you were not expecting this invitation, you can ignore this email.");
    }

    /// <summary>
    /// The public register link, built from the configured base URL and never from the request host
    /// (ARCHITECTURE Section 30). When the setting is empty the link stays relative, so no hostile host
    /// can be injected into an email.
    /// </summary>
    private string RegisterUrl()
    {
        var baseUrl = _appOptions.PublicBaseUrl?.TrimEnd('/') ?? string.Empty;

        return baseUrl.Length == 0
            ? "/Account/Register"
            : $"{baseUrl}/Account/Register";
    }

    /// <summary>Trimmed and lower-cased, so the 7-day rule compares one stored form.</summary>
    private static string NormalizeEmail(string? value) =>
        (value ?? string.Empty).Trim().ToLowerInvariant();

    private static bool IsValidEmail(string email) =>
        email.Length is > 0 and <= MaxEmailLength && EmailValidator.IsValid(email);

    /// <summary>The personal message trimmed and cut to the approved length, whatever the form allowed.</summary>
    private static string Trimmed(string value)
    {
        var trimmed = value.Trim();

        return trimmed.Length <= MessageMaxLength ? trimmed : trimmed[..MessageMaxLength];
    }
}
