using E_project.Data;
using E_project.Helpers;
using E_project.Models;
using E_project.Options;
using E_project.Services.Contact;
using E_project.Services.Email;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace E_project.Services;

/// <summary>
/// The Admin side of the Raise a Query workflow (DESIGN 8.11; TASKS P5-13). Every Admin read and write of
/// <see cref="ContactQuery"/> lives here; My Queries reads the same rows through
/// <see cref="IContactQueryService"/>.
/// <para>
/// The overdue state follows the one owner-approved rule (ARCHITECTURE Section 24.5): a query is overdue
/// only while it is New and older than <see cref="SupportOptions.ReplyTargetHours"/>, counted continuously
/// from submission. The reply is stored before the email is sent, and a delivery failure is logged without
/// the address or the message and never undoes the stored reply.
/// </para>
/// </summary>
public sealed class AdminQueryService : IAdminQueryService
{
    /// <summary>The Admin list page size (ARCHITECTURE Section 29).</summary>
    private const int PageSize = 15;

    /// <summary>The stored reply length (ARCHITECTURE Section 28.4).</summary>
    private const int MaxReplyLength = 4000;

    private readonly AppDbContext _context;
    private readonly IEmailService _emailService;
    private readonly ISiteContactService _siteContactService;
    private readonly SupportOptions _supportOptions;
    private readonly ILogger<AdminQueryService> _logger;

    public AdminQueryService(
        AppDbContext context,
        IEmailService emailService,
        ISiteContactService siteContactService,
        IOptions<SupportOptions> supportOptions,
        ILogger<AdminQueryService> logger)
    {
        _context = context;
        _emailService = emailService;
        _siteContactService = siteContactService;
        _supportOptions = supportOptions.Value;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<AdminQueryListing> GetInboxAsync(
        AdminQueryQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        var search = string.IsNullOrWhiteSpace(query.Search) ? null : query.Search.Trim();
        var cutoff = OverdueCutoff();

        var queries = _context.ContactQueries.AsNoTracking();

        if (search is not null)
        {
            // One box searches what the list shows, so a sender can be found by subject, name, or address.
            queries = queries.Where(item =>
                item.Subject.Contains(search)
                || item.Name.Contains(search)
                || item.Email.Contains(search));
        }

        queries = query.Filter switch
        {
            AdminQueryFilter.New => queries.Where(item => item.Status == ContactQueryStatus.New),
            AdminQueryFilter.Replied => queries.Where(item => item.Status == ContactQueryStatus.Replied),
            _ => queries
        };

        var totalCount = await queries.CountAsync(cancellationToken);
        var totalQueryCount = await _context.ContactQueries
            .AsNoTracking()
            .CountAsync(cancellationToken);

        var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)PageSize));
        var page = Math.Clamp(query.Page, 1, totalPages);

        var rows = await queries
            .OrderByDescending(item => item.CreatedAtUtc)
            .ThenByDescending(item => item.Id)
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .Select(item => new AdminQueryRow(
                item.Id,
                item.Subject,
                item.Name,
                item.Email,
                item.CreatedAtUtc,
                item.Status,
                item.Status == ContactQueryStatus.New && item.CreatedAtUtc < cutoff))
            .ToListAsync(cancellationToken);

        return new AdminQueryListing(
            new PagedResult<AdminQueryRow>(rows, page, PageSize, totalCount),
            search,
            query.Filter,
            totalQueryCount);
    }

    /// <inheritdoc />
    public async Task<AdminQueryDetails?> GetDetailsAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            return null;
        }

        var cutoff = OverdueCutoff();

        return await _context.ContactQueries
            .AsNoTracking()
            .Where(item => item.Id == id)
            .Select(item => new AdminQueryDetails(
                item.Id,
                item.Subject,
                item.Name,
                item.Email,
                item.Phone,
                item.Message,
                item.CreatedAtUtc,
                item.Status,
                item.Status == ContactQueryStatus.New && item.CreatedAtUtc < cutoff,
                item.ReplyText,
                item.RepliedAtUtc))
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<AdminQueryReplyOutcome> ReplyAsync(
        int id,
        string replyText,
        string adminUserId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(adminUserId);

        var query = id <= 0
            ? null
            : await _context.ContactQueries.FirstOrDefaultAsync(item => item.Id == id, cancellationToken);

        if (query is null)
        {
            return AdminQueryReplyOutcome.NotFound();
        }

        if (query.Status == ContactQueryStatus.Closed)
        {
            return AdminQueryReplyOutcome.Closed();
        }

        // One reply is stored (ARCHITECTURE Section 28.4), so an earlier answer is never replaced silently.
        if (!string.IsNullOrWhiteSpace(query.ReplyText))
        {
            return AdminQueryReplyOutcome.AlreadyReplied();
        }

        var reply = (replyText ?? string.Empty).Trim();

        if (reply.Length == 0)
        {
            return AdminQueryReplyOutcome.Invalid("Enter your reply.");
        }

        if (reply.Length > MaxReplyLength)
        {
            return AdminQueryReplyOutcome.Invalid(
                $"Please keep the reply to {MaxReplyLength} characters or fewer.");
        }

        query.ReplyText = reply;
        query.RepliedAtUtc = DateTimeOffset.UtcNow;
        query.RepliedByUserId = adminUserId;
        query.Status = ContactQueryStatus.Replied;

        await _context.SaveChangesAsync(cancellationToken);

        var emailSent = await SendReplyEmailAsync(query, reply, cancellationToken);

        return AdminQueryReplyOutcome.Sent(emailSent);
    }

    /// <inheritdoc />
    public async Task<AdminQueryCloseStatus> CloseAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var query = id <= 0
            ? null
            : await _context.ContactQueries.FirstOrDefaultAsync(item => item.Id == id, cancellationToken);

        if (query is null)
        {
            return AdminQueryCloseStatus.NotFound;
        }

        if (query.Status == ContactQueryStatus.Closed)
        {
            return AdminQueryCloseStatus.AlreadyClosed;
        }

        query.Status = ContactQueryStatus.Closed;
        await _context.SaveChangesAsync(cancellationToken);

        return AdminQueryCloseStatus.Closed;
    }

    /// <inheritdoc />
    public Task<int> GetNewCountAsync(CancellationToken cancellationToken = default) =>
        _context.ContactQueries
            .AsNoTracking()
            .CountAsync(item => item.Status == ContactQueryStatus.New, cancellationToken);

    /// <summary>The instant before which a New query is overdue.</summary>
    private DateTimeOffset OverdueCutoff() =>
        DateTimeOffset.UtcNow.AddHours(-Math.Max(1, _supportOptions.ReplyTargetHours));

    /// <summary>
    /// Emails one stored reply to the sender. The public contact address is the Reply-To, so the sender
    /// answers the support mailbox while the message still goes through the configured sender account. A
    /// failure is logged without the address or the reply (ARCHITECTURE Section 30).
    /// </summary>
    private async Task<bool> SendReplyEmailAsync(
        ContactQuery query,
        string reply,
        CancellationToken cancellationToken)
    {
        var paragraphs = new List<string>
        {
            $"Hello {query.Name},",
            $"Thank you for contacting Give-AID. Our team has replied to your query \"{query.Subject}\":",
            reply
        };

        if (!string.IsNullOrWhiteSpace(query.UserId))
        {
            paragraphs.Add(
                "You can also read this reply under My Queries when you are signed in to the account that raised the query.");
        }

        paragraphs.Add(
            "If you have more questions, reply to this email or raise a new query through the Contact Us page.");
        paragraphs.Add("Kind regards,\nThe Give-AID Team");

        var contact = await _siteContactService.GetAsync(cancellationToken);

        var message = new EmailMessage
        {
            ToEmail = query.Email,
            ToName = query.Name,
            Subject = $"Re: {query.Subject}",
            Heading = "Give-AID replied to your query",
            Paragraphs = paragraphs,
            ReplyToEmail = string.IsNullOrWhiteSpace(contact?.Email) ? null : contact.Email
        };

        if (await _emailService.SendAsync(message, cancellationToken))
        {
            return true;
        }

        _logger.LogWarning("The query reply email was not sent.");
        return false;
    }
}
