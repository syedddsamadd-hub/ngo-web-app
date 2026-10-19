using E_project.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace E_project.Data;

/// <summary>
/// Application database context (ARCHITECTURE Section 6.1). The Identity tables come from
/// <see cref="IdentityDbContext{TUser}"/>; the domain entity sets are configured in
/// <c>Data/Configurations</c> (P0-04) and managed by the migrations in <c>Migrations/</c> (P0-05).
/// </summary>
public class AppDbContext : IdentityDbContext<ApplicationUser>
{

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<NGO> Ngos => Set<NGO>();

    public DbSet<CauseCategory> CauseCategories => Set<CauseCategory>();

    public DbSet<Cause> Causes => Set<Cause>();

    public DbSet<Donation> Donations => Set<Donation>();

    public DbSet<DonationSetting> DonationSettings => Set<DonationSetting>();

    public DbSet<ProgramCategory> ProgramCategories => Set<ProgramCategory>();

    public DbSet<NgoProgram> Programs => Set<NgoProgram>();

    public DbSet<ProgramInterest> ProgramInterests => Set<ProgramInterest>();

    public DbSet<FriendInvitation> FriendInvitations => Set<FriendInvitation>();

    public DbSet<Partner> Partners => Set<Partner>();

    public DbSet<GalleryItem> GalleryItems => Set<GalleryItem>();

    public DbSet<ContentPage> ContentPages => Set<ContentPage>();

    public DbSet<SiteContact> SiteContacts => Set<SiteContact>();

    public DbSet<TeamMember> TeamMembers => Set<TeamMember>();

    public DbSet<JobPosition> JobPositions => Set<JobPosition>();

    public DbSet<Milestone> Milestones => Set<Milestone>();

    public DbSet<Testimonial> Testimonials => Set<Testimonial>();

    public DbSet<FaqCategory> FaqCategories => Set<FaqCategory>();

    public DbSet<Faq> Faqs => Set<Faq>();

    public DbSet<ContactQuery> ContactQueries => Set<ContactQuery>();

    public DbSet<NewsletterSubscriber> NewsletterSubscribers => Set<NewsletterSubscriber>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
