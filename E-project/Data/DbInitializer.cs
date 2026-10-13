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
        if (await userManager.FindByEmailAsync(AdminEmail) is not null)
        {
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
