using E_project.Data;
using E_project.Models;
using Microsoft.EntityFrameworkCore;

namespace E_project.Services;

/// <summary>
/// Reads the single <see cref="SiteContact"/> record (ARCHITECTURE Section 28.4). The record is small and
/// rarely changes, so it is read without tracking wherever the public layout needs it.
/// </summary>
public sealed class SiteContactService : ISiteContactService
{
    private readonly AppDbContext _context;
    private readonly ILogger<SiteContactService> _logger;

    public SiteContactService(AppDbContext context, ILogger<SiteContactService> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<SiteContact?> GetAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await _context.SiteContacts
                .AsNoTracking()
                .OrderBy(contact => contact.Id)
                .FirstOrDefaultAsync(cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            // Contact details are decorative content: never fail a request over them. The partials hide
            // their columns when the record cannot be read, and the cause stays in the log.
            _logger.LogError(ex, "Could not read the site contact details.");
            return null;
        }
    }
}
