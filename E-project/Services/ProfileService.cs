using E_project.Data;
using E_project.Models;
using E_project.Services.Profiles;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace E_project.Services;

/// <summary>
/// The signed-in user's own profile (ARCHITECTURE Section 26.2; DESIGN 7.2; RULES 9.2). Every query is
/// filtered by the user's id, and the email is never written here.
/// </summary>
public sealed class ProfileService : IProfileService
{
    private readonly AppDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public ProfileService(AppDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    /// <inheritdoc />
    public async Task<ProfileOverview> GetAsync(ApplicationUser user, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(user);

        var donations = _context.Donations
            .AsNoTracking()
            .Where(donation => donation.UserId == user.Id);

        // Total donated is successful money only; the count is the history the My Donations page lists.
        var totalDonated = await donations
            .Where(donation => donation.Status == DonationStatus.Success)
            .SumAsync(donation => (decimal?)donation.Amount, cancellationToken) ?? 0m;

        var donationsMade = await donations.CountAsync(cancellationToken);

        var programsOfInterest = await _context.ProgramInterests
            .AsNoTracking()
            .CountAsync(
                interest => interest.UserId == user.Id && interest.Status == ProgramInterestStatus.Active,
                cancellationToken);

        return new ProfileOverview(
            user.FullName,
            user.Email ?? string.Empty,
            user.PhoneNumber,
            user.DateOfBirth,
            user.Address,
            user.Profession,
            IsComplete(user),
            totalDonated,
            donationsMade,
            programsOfInterest);
    }

    /// <inheritdoc />
    public async Task<ProfileUpdateResult> UpdateAsync(ApplicationUser user, ProfileUpdateRequest request)
    {
        ArgumentNullException.ThrowIfNull(user);
        ArgumentNullException.ThrowIfNull(request);

        user.FullName = request.FullName.Trim();
        user.PhoneNumber = request.PhoneNumber.Trim();
        user.DateOfBirth = request.DateOfBirth;
        user.Address = request.Address.Trim();
        user.Profession = string.IsNullOrWhiteSpace(request.Profession) ? null : request.Profession.Trim();

        // The edit form requires phone and address, so a successful save completes an incomplete profile
        // the same way Complete Profile does (PRD 8.1). An existing date is never overwritten.
        user.ProfileCompletedAtUtc ??= DateTimeOffset.UtcNow;

        var result = await _userManager.UpdateAsync(user);

        return new ProfileUpdateResult(
            result.Succeeded,
            result.Errors.Select(error => error.Code).ToArray());
    }

    /// <summary>
    /// DESIGN 7.2's incomplete-profile banner shows until the profile-completed flag is set and the two
    /// required fields are present, so a half-saved profile also asks for the missing details.
    /// </summary>
    private static bool IsComplete(ApplicationUser user) =>
        user.ProfileCompletedAtUtc is not null
        && !string.IsNullOrWhiteSpace(user.PhoneNumber)
        && !string.IsNullOrWhiteSpace(user.Address);
}
