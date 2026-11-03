using E_project.Data;
using E_project.Models;
using E_project.Options;
using E_project.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container. Global anti-forgery validation applies to every
// state-changing request; GET requests never change state (ARCHITECTURE Section 15).
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
});

// Database and Identity (ARCHITECTURE Sections 6.1 and 7.1).
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

// Password reset links are valid for 5 minutes (PRD Section 8.1; ARCHITECTURE Section 25.5). The
// lifetime is set once, on the default token provider registered above.
builder.Services.Configure<DataProtectionTokenProviderOptions>(options =>
    options.TokenLifespan = TimeSpan.FromMinutes(5));

builder.Services.AddAuthorization();

// Google sign-in (ARCHITECTURE Section 25.6). The scheme is registered only when both secrets are
// present, so a missing key simply hides the button and divider (DESIGN 6.4) and no broken scheme can
// be challenged. The callback path is the ASP.NET Core default that the Google console redirect URI
// uses (https://localhost:7213/signin-google).
var googleOptions = builder.Configuration.GetSection(GoogleOptions.SectionName).Get<GoogleOptions>()
    ?? new GoogleOptions();
if (googleOptions.IsConfigured)
{
    builder.Services.AddAuthentication()
        .AddGoogle(options =>
        {
            options.ClientId = googleOptions.ClientId!;
            options.ClientSecret = googleOptions.ClientSecret!;
            options.CallbackPath = "/signin-google";
            options.SignInScheme = IdentityConstants.ExternalScheme;
            // Google's "email_verified" flag decides whether an existing local account may be linked
            // (ARCHITECTURE Section 25.6); the handler does not map it by default.
            options.ClaimActions.MapJsonKey("email_verified", "email_verified");
        });
}

// Password policy and lockout (PRD Section 8.1; ARCHITECTURE Section 29).
builder.Services.Configure<IdentityOptions>(options =>
{
    options.Password.RequiredLength = 8;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireDigit = true;
    options.Password.RequireNonAlphanumeric = false;

    options.Lockout.AllowedForNewUsers = true;
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);

    options.User.RequireUniqueEmail = true;
    options.SignIn.RequireConfirmedEmail = false;
});

// Cookie flags (ARCHITECTURE Section 30). There is no "Keep me signed in" option.
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = builder.Environment.IsProduction()
        ? CookieSecurePolicy.Always
        : CookieSecurePolicy.SameAsRequest;
    options.SlidingExpiration = true;

    // A signed-in user who is not an Admin must see the approved 403 page (DESIGN 6.15) instead of a
    // redirect to a page that does not exist. The guard itself is the Admin role on the area's
    // controllers (P5-01; RULES Section 9.1); this event answers 403, and the status-code pages added
    // in P1-08 re-execute /Home/Error for that empty response, so the refused user lands on the
    // friendly page with status 403.
    options.Events.OnRedirectToAccessDenied = context =>
    {
        context.Response.StatusCode = StatusCodes.Status403Forbidden;
        return Task.CompletedTask;
    };
});

// Strongly-typed configuration (ARCHITECTURE Section 29). Secrets are supplied through
// User Secrets or environment configuration; the app must start when they are missing.
builder.Services.Configure<AppOptions>(builder.Configuration.GetSection(AppOptions.SectionName));
builder.Services.Configure<SupportOptions>(builder.Configuration.GetSection(SupportOptions.SectionName));
builder.Services.Configure<EmailOptions>(builder.Configuration.GetSection(EmailOptions.SectionName));
builder.Services.Configure<SeedAdminOptions>(builder.Configuration.GetSection(SeedAdminOptions.SectionName));
builder.Services.Configure<GoogleOptions>(builder.Configuration.GetSection(GoogleOptions.SectionName));

// Application services (ARCHITECTURE Sections 10 and 11). All email goes through IEmailService;
// SMTP code exists only in EmailService.
builder.Services.AddScoped<IEmailService, EmailService>();

// Uploaded images live under wwwroot/uploads and are validated by FileService (RULES Section 14).
builder.Services.AddScoped<IFileService, FileService>();

// One source for the public contact details shown by the navbar and the footer (DESIGN Sections 2.4
// and 2.5); the Admin edits the single SiteContact record (DESIGN Section 8.9).
builder.Services.AddScoped<ISiteContactService, SiteContactService>();

// Public cause queries for the Causes page (P3-01; ARCHITECTURE 27).
builder.Services.AddScoped<ICauseService, CauseService>();

// Public NGO listing (P3-04; DESIGN 6.6; ARCHITECTURE 27). Only active NGOs and computed figures.
builder.Services.AddScoped<INgoService, NgoService>();

// The public Programmes listing (TASKS P3-06; DESIGN 6.8; ARCHITECTURE 22.3 and 27).
builder.Services.AddScoped<IProgramService, ProgramService>();

// Programme participation interest (TASKS P3-07; RULES 13; ARCHITECTURE 27 and 28.3). The only place
// interest is read or written; the unique user/programme index is the final duplicate guard.
builder.Services.AddScoped<IProgramInterestService, ProgramInterestService>();

// The dummy donation flow (P3-03; ARCHITECTURE 14; RULES 15). The service owns the demo card rules and
// never stores card data.
builder.Services.AddScoped<IDonationService, DonationService>();

// The public Gallery (TASKS P3-08; DESIGN 6.5; ARCHITECTURE 27). Admin-entered content only: the
// flagged carousel, the paged story cards, and one story with its neighbours.
builder.Services.AddScoped<IGalleryService, GalleryService>();

// The About Us pages (TASKS P3-09; DESIGN 6.1 and 6.13; ARCHITECTURE 10). Page text is Admin-editable
// through ContentPage; team members, positions, milestones, and partners come from their own tables.
builder.Services.AddScoped<IContentService, ContentService>();

// The public Our Partners page (TASKS P3-10; DESIGN 6.14; ARCHITECTURE 27). Active partners only, with
// the type filter resolved against the types that exist.
builder.Services.AddScoped<IPartnerService, PartnerService>();

// The public Help Centre (TASKS P3-11; DESIGN 6.2; ARCHITECTURE 24.3 and 24.4). Published FAQs only,
// the Common Questions set, and the server-side FAQ search.
builder.Services.AddScoped<IFaqService, FaqService>();

// The query pipeline used by the Help Centre form and the Contact Us page (TASKS P3-12; DESIGN 6.2 and
// 6.3; ARCHITECTURE 24.5 and 24.6): validation, honeypot, per-IP and per-email limits, storage linked to
// the signed-in user, and the acknowledgment email.
builder.Services.AddScoped<IContactQueryService, ContactQueryService>();
builder.Services.AddScoped<INewsletterService, NewsletterService>();

// The visitor testimonial pipeline (Contact page): a submission is validated, stored hidden, and only
// appears on the site once an Admin shows it in the Admin Testimonials list.
builder.Services.AddScoped<ITestimonialSubmissionService, TestimonialSubmissionService>();

// The Home page snapshot (TASKS P6-01; ARCHITECTURE 21 and 22): the featured causes, the three NGO cards,
// the eight programme tiles with their category scope, the testimonials, the gallery and partner assets,
// and the two Welcome percentages. One call per request; nothing is cached or stored.
builder.Services.AddScoped<IHomeService, HomeService>();

// The Admin dashboard's six figures and its two recent panels (P5-01; DESIGN 8.15).
builder.Services.AddScoped<IAdminDashboardService, AdminDashboardService>();

// The Admin NGO module (TASKS P5-02; DESIGN 8.4): the list, the create/edit form with its two image
// fields, and the activate/deactivate actions. NGOs are never deleted (RULES Section 7).
builder.Services.AddScoped<INgoAdminService, NgoAdminService>();

// The Admin category pages (TASKS P5-03; DESIGN 8.5): cause categories and programme categories share one
// service because they share their rules. Categories are deactivated, never deleted (RULES Section 7).
builder.Services.AddScoped<ICategoryAdminService, CategoryAdminService>();

// The Admin Causes module (TASKS P5-04; DESIGN 8.5): the list with its raised/progress figures, the
// create/edit form with its image, and the activate/deactivate actions. Causes are never deleted.
builder.Services.AddScoped<IAdminCauseService, AdminCauseService>();

// The Admin Programmes module (TASKS P5-06; DESIGN 8.6): the list with its interests figure, the
// create/edit form with its image, and the activate/deactivate actions. Programmes are never deleted.
builder.Services.AddScoped<IAdminProgramService, AdminProgramService>();

// The Admin Partners module (TASKS P5-07; DESIGN 8.7): the list, the create/edit form with its logo, and
// the permanent delete that design allows for a partner (RULES Section 7).
builder.Services.AddScoped<IAdminPartnerService, AdminPartnerService>();

// The Admin Gallery module (TASKS P5-08; DESIGN 8.8): the list with its carousel flag, the create/edit
// form with its image, and the permanent delete that design allows for a gallery story (RULES Section 7).
builder.Services.AddScoped<IAdminGalleryService, AdminGalleryService>();

// The Admin Content module (TASKS P5-09; DESIGN 8.9): the seven About pages and the single contact record
// the navbar, footer, and Contact Us page share.
builder.Services.AddScoped<IAdminContentService, AdminContentService>();
builder.Services.AddScoped<IAdminContentItemsService, AdminContentItemsService>();

// The Admin Testimonials module (TASKS P5-12; DESIGN 8.16): the moderation list of the testimonials
// visitors send from the Contact page, the show/hide actions, and the permanent delete.
builder.Services.AddScoped<IAdminTestimonialService, AdminTestimonialService>();

// The Admin FAQ module (TASKS P5-11; DESIGN 8.10): the question list with its filters, the FAQ and
// category forms, the publish actions, and the deletes RULES Section 7 allows (a category only when empty).
builder.Services.AddScoped<IAdminFaqService, AdminFaqService>();
builder.Services.AddScoped<IAdminQueryService, AdminQueryService>();

// The read-only Admin Users list (TASKS P5-14; DESIGN 8.12): the six approved columns, the search, and the
// registered date range. It only reads and never projects a password hash or sign-in token.
builder.Services.AddScoped<IAdminUserService, AdminUserService>();

// The read-only Admin donations list (TASKS P5-15; DESIGN 8.13): the status, NGO, cause, and date filters,
// the successful count and amount, and the paged history. Donations are never edited or deleted, and no
// card data exists to project.
builder.Services.AddScoped<IAdminDonationService, AdminDonationService>();

// The read-only Admin programme-interests list (TASKS P5-16; DESIGN 8.14): the programme filter, the
// programme summary count, and the paged list of active interests. There is no approval workflow.
builder.Services.AddScoped<IAdminProgramInterestService, AdminProgramInterestService>();

// The read-only Admin invitations list (TASKS P5-17; DESIGN 8.14): the sender, recipient, date, and status
// of every invitation email. Invitations are never edited, deleted, or resent from the Admin area.
builder.Services.AddScoped<IAdminInvitationService, AdminInvitationService>();

// The Admin newsletter subscribers list (TASKS P5-18; DESIGN 8.17): the email search, the status filter,
// the active-subscriber count, and the activate/deactivate action. Addresses are never edited or deleted.
builder.Services.AddScoped<IAdminNewsletterService, AdminNewsletterService>();

// The Admin Donation settings page (TASKS P5-05; DESIGN 8.5): the preset amount buttons and the two
// limits, read by the donation page and the cause details page from the same single record.
builder.Services.AddScoped<IAdminDonationSettingsService, AdminDonationSettingsService>();

// The signed-in user's own profile and overview figures (P4-02; DESIGN 7.2; ARCHITECTURE 26.2).
builder.Services.AddScoped<IProfileService, ProfileService>();

// Friend invitation emails (P4-06; PRD 13; DESIGN 7.5; RULES 12): recipient validation, the 7-day
// recipient rule against the recorded rows, the 5-per-24-hour limit, the email, and the Sent/Failed record.
builder.Services.AddScoped<IFriendInvitationService, FriendInvitationService>();

// Form submission limits (ARCHITECTURE Section 29). Counters are held in memory and expire with their
// window, so no IP address or email address is written to the database.
builder.Services.AddMemoryCache();
builder.Services.AddSingleton<IRateLimitService, RateLimitService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    // The exception handler re-executes the friendly system page for an unhandled error (DESIGN 6.15);
    // the Error action detects the exception feature and shows the 500 page.
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// Friendly status pages and no internal details in the response (ARCHITECTURE Section 27; DESIGN 6.15):
// 404, 403, and 503 are re-executed through the system page, and 500 through the exception handler above.
app.UseStatusCodePagesWithReExecute("/Home/Error", "?statusCode={0}");

// Security response headers (ARCHITECTURE Section 30).
app.Use(async (context, next) =>
{
    var headers = context.Response.Headers;
    headers["X-Content-Type-Options"] = "nosniff";
    headers["X-Frame-Options"] = "DENY";
    headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
    headers["Permissions-Policy"] = "camera=(), geolocation=(), microphone=()";
    headers["Content-Security-Policy"] =
        "default-src 'self'; base-uri 'self'; object-src 'none'; frame-ancestors 'none'; " +
        "img-src 'self' data:; style-src 'self'; script-src 'self'; font-src 'self'; " +
        "form-action 'self' https://accounts.google.com";
    await next();
});

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

// The Admin area is mapped before the default route (ARCHITECTURE Section 9), so /Admin/... resolves
// inside Areas/Admin and every other URL falls through to the controllers below. The area constraint
// keeps the first segment out of the default route.
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


// Log the resolved non-secret configuration once at startup so key binding can be verified.
// Secrets (SMTP credentials, seed Admin password, Google client secret) are never logged.
var appOptions = app.Services.GetRequiredService<IOptions<AppOptions>>().Value;
var supportOptions = app.Services.GetRequiredService<IOptions<SupportOptions>>().Value;
var emailOptions = app.Services.GetRequiredService<IOptions<EmailOptions>>().Value;

app.Logger.LogInformation(
    "Configuration loaded: PublicBaseUrl={PublicBaseUrl}; ReplyTargetHours={ReplyTargetHours}; SmtpHost={SmtpHost}; SmtpPort={SmtpPort}; SenderNameSet={SenderNameSet}; SmtpCredentialsSet={SmtpCredentialsSet}",
    appOptions.PublicBaseUrl,
    supportOptions.ReplyTargetHours,
    emailOptions.SmtpHost,
    emailOptions.SmtpPort,
    !string.IsNullOrWhiteSpace(emailOptions.SenderName),
    !string.IsNullOrWhiteSpace(emailOptions.SmtpUser) && !string.IsNullOrWhiteSpace(emailOptions.SmtpPassword));

// Log the resolved Identity policy (non-secret) so the configured policy can be verified.
var identityOptions = app.Services.GetRequiredService<IOptions<IdentityOptions>>().Value;
var tokenProviderOptions = app.Services.GetRequiredService<IOptions<DataProtectionTokenProviderOptions>>().Value;

app.Logger.LogInformation(
    "Identity policy: PasswordLength={PasswordLength}; RequireUppercase={RequireUppercase}; RequireLowercase={RequireLowercase}; RequireDigit={RequireDigit}; RequireNonAlphanumeric={RequireNonAlphanumeric}; LockoutMaxAttempts={LockoutMaxAttempts}; LockoutMinutes={LockoutMinutes}; ResetTokenMinutes={ResetTokenMinutes}",
    identityOptions.Password.RequiredLength,
    identityOptions.Password.RequireUppercase,
    identityOptions.Password.RequireLowercase,
    identityOptions.Password.RequireDigit,
    identityOptions.Password.RequireNonAlphanumeric,
    identityOptions.Lockout.MaxFailedAccessAttempts,
    identityOptions.Lockout.DefaultLockoutTimeSpan.TotalMinutes,
    tokenProviderOptions.TokenLifespan.TotalMinutes);

// Idempotent seed data (ARCHITECTURE Sections 8 and 28.5): roles, the seeded Admin, the cause and
// programme categories, the single DonationSetting and SiteContact records, and the ContentPage
// records. Running it twice creates no duplicates. No sample content is seeded (TASKS P0-06).
await DbInitializer.InitializeAsync(app.Services, app.Logger);


app.Run();
