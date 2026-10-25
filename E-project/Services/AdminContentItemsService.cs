using E_project.Data;
using E_project.Models;
using E_project.Services.Content;
using E_project.Services.Files;
using Microsoft.EntityFrameworkCore;

namespace E_project.Services;

/// <summary>
/// The structured items under the About pages (DESIGN 8.9; TASKS P5-10). Reads and writes stay here: the
/// pages receive the records from <c>Services/Content/AdminContentItemModels.cs</c> and never touch
/// <c>AppDbContext</c>.
/// <para>
/// Team members, open positions, and milestones are the three lists DESIGN 8.9 lets the Admin edit item by
/// item, and the only content types besides gallery stories and partners it may delete permanently. Team
/// photos go through <c>IFileService</c>; positions and milestones are text only. The public About pages
/// read only the active rows in display order, so one save changes the matching page on its next request.
/// </para>
/// </summary>
public sealed class AdminContentItemsService : IAdminContentItemsService
{
    private readonly AppDbContext _context;
    private readonly IFileService _fileService;

    public AdminContentItemsService(AppDbContext context, IFileService fileService)
    {
        _context = context;
        _fileService = fileService;
    }

    // ----- Team members ---------------------------------------------------------------------------

    /// <inheritdoc />
    public async Task<IReadOnlyList<AdminTeamMemberRow>> GetTeamAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.TeamMembers
            .AsNoTracking()
            .OrderBy(member => member.DisplayOrder)
            .ThenBy(member => member.Name)
            .Select(member => new AdminTeamMemberRow(
                member.Id,
                member.Name,
                member.Role,
                member.GroupName,
                member.PhotoPath,
                member.DisplayOrder,
                member.IsActive))
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<AdminTeamMemberEditor?> GetTeamMemberAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            return null;
        }

        return await _context.TeamMembers
            .AsNoTracking()
            .Where(member => member.Id == id)
            .Select(member => new AdminTeamMemberEditor(
                member.Id,
                member.Name,
                member.Role,
                member.Bio,
                member.GroupName,
                member.PhotoPath,
                member.DisplayOrder,
                member.IsActive))
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<AdminTeamSaveResult> CreateTeamMemberAsync(
        AdminTeamMemberInput input,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        var photo = await SavePhotoAsync(input.Photo, cancellationToken);
        if (photo.Error is not null)
        {
            return AdminTeamSaveResult.RefusedPhoto(photo.Error);
        }

        var member = new TeamMember
        {
            Name = input.Name.Trim(),
            Role = input.Role.Trim(),
            Bio = input.Bio.Trim(),
            GroupName = input.GroupName.Trim(),
            DisplayOrder = input.DisplayOrder,
            IsActive = input.IsActive,
            PhotoPath = !input.RemovePhoto && photo.Path is not null ? photo.Path : null
        };

        _context.TeamMembers.Add(member);
        await _context.SaveChangesAsync(cancellationToken);

        return AdminTeamSaveResult.Saved(member.Id);
    }

    /// <inheritdoc />
    public async Task<AdminTeamSaveResult> UpdateTeamMemberAsync(
        int id,
        AdminTeamMemberInput input,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        var member = id <= 0
            ? null
            : await _context.TeamMembers.FirstOrDefaultAsync(found => found.Id == id, cancellationToken);

        if (member is null)
        {
            return AdminTeamSaveResult.Missing();
        }

        var photo = await SavePhotoAsync(input.Photo, cancellationToken);
        if (photo.Error is not null)
        {
            return AdminTeamSaveResult.RefusedPhoto(photo.Error);
        }

        var oldPhoto = member.PhotoPath;

        member.Name = input.Name.Trim();
        member.Role = input.Role.Trim();
        member.Bio = input.Bio.Trim();
        member.GroupName = input.GroupName.Trim();
        member.DisplayOrder = input.DisplayOrder;
        member.IsActive = input.IsActive;

        // Remove beats replace, so an Admin who ticks Remove and also picks a file gets what they asked.
        if (input.RemovePhoto)
        {
            member.PhotoPath = null;
        }
        else if (photo.Path is not null)
        {
            member.PhotoPath = photo.Path;
        }

        await _context.SaveChangesAsync(cancellationToken);

        // The new path is stored first, so a failed write never leaves the record pointing at a deleted
        // file. Owner-supplied assets (/images/...) are refused by FileService and stay on disk.
        if (!string.Equals(oldPhoto, member.PhotoPath, StringComparison.Ordinal))
        {
            RemoveUpload(oldPhoto);
        }

        return AdminTeamSaveResult.Saved(member.Id);
    }

    /// <inheritdoc />
    public async Task<bool> DeleteTeamMemberAsync(int id, CancellationToken cancellationToken = default)
    {
        var member = id <= 0
            ? null
            : await _context.TeamMembers.FirstOrDefaultAsync(found => found.Id == id, cancellationToken);

        if (member is null)
        {
            return false;
        }

        var photo = member.PhotoPath;

        _context.TeamMembers.Remove(member);
        await _context.SaveChangesAsync(cancellationToken);

        // The row is gone first; a refused delete only leaves an unused file (RULES Section 14).
        RemoveUpload(photo);
        return true;
    }

    // ----- Open positions -------------------------------------------------------------------------

    /// <inheritdoc />
    public async Task<IReadOnlyList<AdminPositionRow>> GetPositionsAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.JobPositions
            .AsNoTracking()
            .OrderBy(position => position.DisplayOrder)
            .ThenBy(position => position.Title)
            .Select(position => new AdminPositionRow(
                position.Id,
                position.Title,
                position.EmploymentType,
                position.Location,
                position.DisplayOrder,
                position.IsActive))
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<AdminPositionEditor?> GetPositionAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            return null;
        }

        return await _context.JobPositions
            .AsNoTracking()
            .Where(position => position.Id == id)
            .Select(position => new AdminPositionEditor(
                position.Id,
                position.Title,
                position.EmploymentType,
                position.Location,
                position.Summary,
                position.DisplayOrder,
                position.IsActive))
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<int> CreatePositionAsync(
        AdminPositionInput input,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        var position = new JobPosition
        {
            Title = input.Title.Trim(),
            EmploymentType = input.EmploymentType.Trim(),
            Location = input.Location.Trim(),
            Summary = input.Summary.Trim(),
            DisplayOrder = input.DisplayOrder,
            IsActive = input.IsActive
        };

        _context.JobPositions.Add(position);
        await _context.SaveChangesAsync(cancellationToken);

        return position.Id;
    }

    /// <inheritdoc />
    public async Task<bool> UpdatePositionAsync(
        int id,
        AdminPositionInput input,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        var position = id <= 0
            ? null
            : await _context.JobPositions.FirstOrDefaultAsync(found => found.Id == id, cancellationToken);

        if (position is null)
        {
            return false;
        }

        position.Title = input.Title.Trim();
        position.EmploymentType = input.EmploymentType.Trim();
        position.Location = input.Location.Trim();
        position.Summary = input.Summary.Trim();
        position.DisplayOrder = input.DisplayOrder;
        position.IsActive = input.IsActive;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    /// <inheritdoc />
    public async Task<bool> DeletePositionAsync(int id, CancellationToken cancellationToken = default)
    {
        var position = id <= 0
            ? null
            : await _context.JobPositions.FirstOrDefaultAsync(found => found.Id == id, cancellationToken);

        if (position is null)
        {
            return false;
        }

        _context.JobPositions.Remove(position);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    // ----- Milestones -----------------------------------------------------------------------------

    /// <inheritdoc />
    public async Task<IReadOnlyList<AdminMilestoneRow>> GetMilestonesAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.Milestones
            .AsNoTracking()
            .OrderBy(milestone => milestone.DisplayOrder)
            .ThenByDescending(milestone => milestone.Year)
            .Select(milestone => new AdminMilestoneRow(
                milestone.Id,
                milestone.Year,
                milestone.Title,
                milestone.Description,
                milestone.DisplayOrder,
                milestone.IsActive))
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<AdminMilestoneEditor?> GetMilestoneAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            return null;
        }

        return await _context.Milestones
            .AsNoTracking()
            .Where(milestone => milestone.Id == id)
            .Select(milestone => new AdminMilestoneEditor(
                milestone.Id,
                milestone.Year,
                milestone.Title,
                milestone.Description,
                milestone.DisplayOrder,
                milestone.IsActive))
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<int> CreateMilestoneAsync(
        AdminMilestoneInput input,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        var milestone = new Milestone
        {
            Year = input.Year,
            Title = input.Title.Trim(),
            Description = input.Description.Trim(),
            DisplayOrder = input.DisplayOrder,
            IsActive = input.IsActive
        };

        _context.Milestones.Add(milestone);
        await _context.SaveChangesAsync(cancellationToken);

        return milestone.Id;
    }

    /// <inheritdoc />
    public async Task<bool> UpdateMilestoneAsync(
        int id,
        AdminMilestoneInput input,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        var milestone = id <= 0
            ? null
            : await _context.Milestones.FirstOrDefaultAsync(found => found.Id == id, cancellationToken);

        if (milestone is null)
        {
            return false;
        }

        milestone.Year = input.Year;
        milestone.Title = input.Title.Trim();
        milestone.Description = input.Description.Trim();
        milestone.DisplayOrder = input.DisplayOrder;
        milestone.IsActive = input.IsActive;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    /// <inheritdoc />
    public async Task<bool> DeleteMilestoneAsync(int id, CancellationToken cancellationToken = default)
    {
        var milestone = id <= 0
            ? null
            : await _context.Milestones.FirstOrDefaultAsync(found => found.Id == id, cancellationToken);

        if (milestone is null)
        {
            return false;
        }

        _context.Milestones.Remove(milestone);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    /// <summary>
    /// Stores one optional photo. A missing file is not an error; a rejected file returns the message
    /// <c>FileService</c> supplied, which the form shows under that field.
    /// </summary>
    private async Task<(string? Path, string? Error)> SavePhotoAsync(
        IFormFile? file,
        CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0)
        {
            return (null, null);
        }

        var result = await _fileService.SaveImageAsync(file, UploadFolder.Team, cancellationToken);

        return result.Succeeded
            ? (result.RelativePath, null)
            : (null, result.Message);
    }

    /// <summary>Removes a file this service stored; owner assets and other paths are refused.</summary>
    private void RemoveUpload(string? relativePath)
    {
        if (!string.IsNullOrWhiteSpace(relativePath))
        {
            _fileService.DeleteImage(relativePath);
        }
    }
}
