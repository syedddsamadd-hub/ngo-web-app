using E_project.Data;
using E_project.Helpers;
using E_project.Services.Invitations;
using Microsoft.EntityFrameworkCore;

namespace E_project.Services;

/// <summary>
/// The read-only Admin invitations list (DESIGN 8.14; TASKS P5-17). Every read lives here; the page
/// receives rows and never touches <c>AppDbContext</c>.
/// <para>
/// The list keeps only the four columns DESIGN 8.14 approves. The optional personal message is not listed
/// and never reaches the page, and the sender's account is read only for the name and email the column
/// shows.
/// </para>
/// </summary>
public sealed class AdminInvitationService : IAdminInvitationService
{
    private readonly AppDbContext _context;

    public AdminInvitationService(AppDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<AdminInvitationListing> GetListingAsync(
        AdminInvitationQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        var invitations = _context.FriendInvitations.AsNoTracking();

        var totalCount = await invitations.CountAsync(cancellationToken);

        var totalPages = totalCount == 0
            ? 0
            : (int)Math.Ceiling(totalCount / (double)IAdminInvitationService.PageSize);
        var page = totalPages == 0 ? 1 : Math.Clamp(query.Page, 1, totalPages);

        var rows = await invitations
            .OrderByDescending(invitation => invitation.CreatedAtUtc)
            .ThenByDescending(invitation => invitation.Id)
            .Skip((page - 1) * IAdminInvitationService.PageSize)
            .Take(IAdminInvitationService.PageSize)
            .Select(invitation => new AdminInvitationRow(
                invitation.Id,
                invitation.SenderUser.FullName,
                invitation.SenderUser.Email ?? string.Empty,
                invitation.RecipientEmail,
                invitation.CreatedAtUtc,
                invitation.Status))
            .ToListAsync(cancellationToken);

        return new AdminInvitationListing(
            new PagedResult<AdminInvitationRow>(rows, page, IAdminInvitationService.PageSize, totalCount),
            totalCount);
    }
}
