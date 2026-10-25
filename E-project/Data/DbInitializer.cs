using E_project.Models;
using E_project.Options;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace E_project.Data;

/// <summary>
/// Idempotent seed data (ARCHITECTURE Sections 8 and 28.5): the roles, the seeded Admin,
/// the cause and programme categories, the single <see cref="DonationSetting"/> and
/// <see cref="SiteContact"/> records, and the <see cref="ContentPage"/> records.
/// Running it twice creates no duplicates. No sample NGO content is seeded.
/// </summary>
public static class DbInitializer
{
    public const string AdminRole = "Admin";

    public const string UserRole = "User";

    public const string AdminEmail = "Give-Aid@gmail.com";

    public const string AdminFullName = "Give-Aid";

    // The provisioned Admin is not a registered donor, so its profile is ready from the start and the
    // Complete Profile step never holds it up at sign-in (P2-06's gate). These are office details; the
    // Admin can change them on My Profile. Existing rows are backfilled with the same values.
    private const string AdminPhoneNumber = "+92 300 0000000";

    private const string AdminAddress = "Give-AID head office, Karachi, Pakistan";

    private const string AdminProfession = "Platform administrator";

    /// <summary>Cause categories, in display order (ARCHITECTURE Section 28.2 and PRD Section 7.5).</summary>
    private static readonly string[] CauseCategoryNames =
    {
        "Children Welfare",
        "Education",
        "Disabled Persons",
        "Women Empowerment",
        "Youth Development",
        "Elderly Care",
        "Health Care",
        "Specially Challenged Children"
    };

    /// <summary>Programme categories, in display order (ARCHITECTURE Section 28.3).</summary>
    private static readonly string[] ProgramCategoryNames =
    {
        "Education",
        "Health Care",
        "Specially Challenged Children",
        "Welfare",
        "Fundraising Events",
        "Other"
    };

    /// <summary>Editable About Us pages (DESIGN Sections 8.9 and 6.13). Summary and body stay empty.</summary>
    private static readonly (string Slug, string Title)[] ContentPages =
    {
        ("what-we-do", "What We Do"),
        ("our-mission", "Our Mission"),
        ("our-team", "Our Team"),
        ("career-with-us", "Career With Us"),
        ("our-achievements", "Our Achievements"),
        ("our-supporters", "Our Supporters"),
        ("read-about-us", "Read About Us")
    };

    public static async Task InitializeAsync(IServiceProvider services, ILogger logger)
    {
        using var scope = services.CreateScope();
        var provider = scope.ServiceProvider;

        var context = provider.GetRequiredService<AppDbContext>();
        var roleManager = provider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = provider.GetRequiredService<UserManager<ApplicationUser>>();
        var seedAdminOptions = provider.GetRequiredService<IOptions<SeedAdminOptions>>().Value;

        await SeedRolesAsync(roleManager, logger);
        await SeedAdminAsync(userManager, seedAdminOptions, logger);
        await SeedCauseCategoriesAsync(context);
        await SeedProgramCategoriesAsync(context);
        await SeedDonationSettingAsync(context);
        await SeedSiteContactAsync(context);
        await SeedContentPagesAsync(context);
    }

    private static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager, ILogger logger)
    {
        foreach (var role in new[] { AdminRole, UserRole })
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
                logger.LogInformation("Seed: created the {Role} role.", role);
            }
        }
    }

    private static async Task SeedAdminAsync(
        UserManager<ApplicationUser> userManager,
        SeedAdminOptions options,
        ILogger logger)
    {
        if (await userManager.FindByEmailAsync(AdminEmail) is ApplicationUser existing)
        {
            await CompleteAdminProfileAsync(userManager, existing, logger);
            return;
        }

        if (string.IsNullOrWhiteSpace(options.Password))
        {
            logger.LogWarning(
                "Seed: SeedAdmin:Password is not set, so the seeded Admin account was not created.");
            return;
        }

        var admin = new ApplicationUser
        {
            FullName = AdminFullName,
            UserName = AdminEmail,
            Email = AdminEmail,
            PhoneNumber = AdminPhoneNumber,
            Address = AdminAddress,
            Profession = AdminProfession,
            ProfileCompletedAtUtc = DateTimeOffset.UtcNow,
            CreatedAtUtc = DateTimeOffset.UtcNow
        };

        var result = await userManager.CreateAsync(admin, options.Password);
        if (!result.Succeeded)
        {
            logger.LogError(
                "Seed: the seeded Admin account could not be created ({Errors}).",
                string.Join(", ", result.Errors.Select(error => error.Code)));
            return;
        }

        await userManager.AddToRoleAsync(admin, AdminRole);
        logger.LogInformation("Seed: created the seeded Admin account {Email}.", AdminEmail);
    }

    /// <summary>
    /// Gives an already-existing seeded Admin a ready profile (idempotent). Only blanks are filled and the
    /// completion flag is only set once, so anything the Admin has saved on My Profile is kept. The
    /// Complete Profile page stays the required first step for every registered user (P2-06).
    /// </summary>
    private static async Task CompleteAdminProfileAsync(
        UserManager<ApplicationUser> userManager,
        ApplicationUser admin,
        ILogger logger)
    {
        var changed = false;

        if (string.IsNullOrWhiteSpace(admin.PhoneNumber))
        {
            admin.PhoneNumber = AdminPhoneNumber;
            changed = true;
        }

        if (string.IsNullOrWhiteSpace(admin.Address))
        {
            admin.Address = AdminAddress;
            changed = true;
        }

        if (string.IsNullOrWhiteSpace(admin.Profession))
        {
            admin.Profession = AdminProfession;
            changed = true;
        }

        if (admin.ProfileCompletedAtUtc is null)
        {
            admin.ProfileCompletedAtUtc = DateTimeOffset.UtcNow;
            changed = true;
        }

        if (!changed)
        {
            return;
        }

        var result = await userManager.UpdateAsync(admin);
        if (result.Succeeded)
        {
            logger.LogInformation(
                "Seed: the seeded Admin account {Email} has a ready profile.",
                AdminEmail);
            return;
        }

        logger.LogError(
            "Seed: the seeded Admin profile could not be completed ({Errors}).",
            string.Join(", ", result.Errors.Select(error => error.Code)));
    }

    private static async Task SeedCauseCategoriesAsync(AppDbContext context)
    {
        var existing = await context.CauseCategories.Select(category => category.Name).ToListAsync();

        for (var index = 0; index < CauseCategoryNames.Length; index++)
        {
            var name = CauseCategoryNames[index];
            if (existing.Contains(name))
            {
                continue;
            }

            context.CauseCategories.Add(new CauseCategory
            {
                Name = name,
                IconKey = ToIconKey(name),
                DisplayOrder = index + 1,
                IsActive = true
            });
        }

        await context.SaveChangesAsync();
    }

    private static async Task SeedProgramCategoriesAsync(AppDbContext context)
    {
        var existing = await context.ProgramCategories.Select(category => category.Name).ToListAsync();

        for (var index = 0; index < ProgramCategoryNames.Length; index++)
        {
            var name = ProgramCategoryNames[index];
            if (existing.Contains(name))
            {
                continue;
            }

            context.ProgramCategories.Add(new ProgramCategory
            {
                Name = name,
                DisplayOrder = index + 1,
                IsActive = true
            });
        }

        await context.SaveChangesAsync();
    }

    private static async Task SeedDonationSettingAsync(AppDbContext context)
    {
        if (await context.DonationSettings.AnyAsync())
        {
            return;
        }

        context.DonationSettings.Add(new DonationSetting
        {
            MinAmount = 100m,
            MaxAmount = 500000m,
            PresetAmounts = "500,1000,2500,5000",
            UpdatedAtUtc = DateTimeOffset.UtcNow
        });

        await context.SaveChangesAsync();
    }

    private static async Task SeedSiteContactAsync(AppDbContext context)
    {
        if (await context.SiteContacts.AnyAsync())
        {
            return;
        }

        // Demo placeholders; the Admin replaces them from Admin > Contact details (DESIGN Section 8.9).
        context.SiteContacts.Add(new SiteContact
        {
            Address = "Demo address, Karachi, Pakistan",
            Email = AdminEmail,
            Phone = "+92 300 0000000",
            OfficeHours = "Mon to Sat, 9:00 AM to 5:00 PM",
            UpdatedAtUtc = DateTimeOffset.UtcNow
        });

        await context.SaveChangesAsync();
    }

    private static async Task SeedContentPagesAsync(AppDbContext context)
    {
        var existing = await context.ContentPages.Select(page => page.Slug).ToListAsync();

        foreach (var (slug, title) in ContentPages)
        {
            if (existing.Contains(slug))
            {
                continue;
            }

            context.ContentPages.Add(new ContentPage
            {
                Slug = slug,
                Title = title,
                Summary = string.Empty,
                Body = string.Empty,
                UpdatedAtUtc = DateTimeOffset.UtcNow
            });
        }

        await context.SaveChangesAsync();
    }

    private static string ToIconKey(string name) =>
        name.ToLowerInvariant().Replace(" ", "-");
}
