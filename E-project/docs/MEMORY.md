# Give-AID Project Memory

**Last updated:** 16 October 2026
**Purpose:** a short, living notebook for developers and coding agents. It records what is true right now, what was decided, and what the last person did, so the next person can continue without guessing.

This file does not replace `RULES.md`, `PRD.md`, `ARCHITECTURE.md`, `DESIGN.md`, or `TASKS.md`. If this file disagrees with those documents, those documents win; fix this file.

---

## 1. Rules for Updating This File
1. **Never write secrets here.** No passwords, SMTP credentials, OAuth client secrets, tokens, connection strings with passwords, or real card numbers. Write the name of the secret key only (for example `SeedAdmin:Password`).
2. This file is **append-only for logs**: add dated entries under your own name (Section 8). Do not rewrite or delete a teammate's entries.
3. Sections 2 to 7 are shared facts. Change them only when a fact really changes, and mention the change in your log entry.
4. Keep entries short (one to five lines). Link to a task ID, document section, or pull request instead of copying text.
5. After each verified task, update `TASKS.md` first, then add a log entry here (RULES Section 20).

---

## Start of Every Session (agents and developers)
**Before you build anything, look at what already exists, and report it.** The project is not empty: the owner has already installed the important packages and built the database connection, but no migration exists yet. Do not recreate work that is already there.

1. Check the repository: the solution and project files (installed packages and versions), `Program.cs` (what is registered), the `Data` folder (`AppDbContext`, `ApplicationUser`), the `Services` folder, the `Migrations` folder (expected: empty), and `appsettings` plus the names of the User Secrets that are set (never print their values).
2. Run `dotnet build` and note any errors or warnings.
3. Compare what you found with this file (Section 4) and `TASKS.md`. If reality differs, correct Section 4 and tell the owner.
4. Only then start the task, and write what you found in your log entry (Section 9).

---

## 2. Project Snapshot
| Item | Value |
|---|---|
| Product | Give-AID, a multi-NGO donation and welfare website |
| Context | Aptech 3rd Semester Project |
| Folder | `E-project` |
| Root namespace | `E_project` |
| Framework | ASP.NET Core MVC (.NET 10), Razor Views |
| Database | SQL Server, database `GiveAID`, local instance `localhost\SQLEXPRESS` |
| ORM | EF Core Code First (migrations only) |
| Auth | ASP.NET Core Identity plus Google sign-in |
| Email | MailKit and MimeKit through `IEmailService` |
| Payment | Demo only; card data is validated and discarded, never stored |
| Roles | `Admin`, `User` |
| Seeded Admin email | `Give-Aid@gmail.com` (password comes from the secret `SeedAdmin:Password`) |
| Theme | Green `#1F6F5C`, orange accent `#F28C28` (Donate only), cream background; Poppins headings, Inter body; all values live in `wwwroot/css/tokens.css` |
| Original requirement | `NGO-website.doc` (covered task by task in `TASKS.md` Section 6) |

### Document map
| File | Holds |
|---|---|
| `RULES.md` | Mandatory constraints |
| `PRD.md` | What the product must do |
| `ARCHITECTURE.md` | How it is built, data model (Section 28), limits (Section 29), security baseline (Section 30) |
| `DESIGN.md` | Every page and component design, tokens, tracker |
| `TASKS.md` | The 79 tasks, owners, order |
| `MEMORY.md` | This notebook |
| `give-aid-sample-data.md` | Fictional sample NGOs, causes, programmes, partners, and content used for seeding and demos |

---

## 3. Team and Workflow
| Item | Value |
|---|---|
| Dev A (Admin, back-end, infrastructure) | [to fill: name] |
| Dev B (public site, accounts, donations, dashboard, Home) | [to fill: name] |
| Repository URL | [to fill] |
| Main branch | `main` (protected; changes arrive through reviewed pull requests) |
| Branch names | `feature/<task-id>-<short-name>`, `fix/<short-name>`, `docs/<short-name>` |
| Reviewer | The other developer reviews every pull request |
| Submission or demo date | [to fill] |

Migrations: only Dev A creates them during Phase 0; afterwards pull `main` first and keep one focused migration per pull request (RULES Section 6.1).

---

## 4. Current State
**Verified during P0-01 and updated after P0-02 to P0-07 (14 October 2026).** The owner's 10 October note ("important packages downloaded, database connection built, no migration yet") was checked against the repository. `dotnet build` succeeds, the app starts, and SQL Server is reachable, but several earlier statements were wrong; the corrections are listed below the table. Because the code can change faster than this file, always inspect the repository first (see "Start of Every Session").

| Area | Verified state (14 October 2026) |
|---|---|
| Documents | `docs/RULES.md`, `PRD.md`, `ARCHITECTURE.md`, `DESIGN.md`, `TASKS.md`, `MEMORY.md` and `AGENTS.md` exist and are now tracked (committed by the owner in `358b659`). `give-aid-sample-data.md` (Document map; required by P0-06) **does not exist**. |
| Solution / project | `E-project.slnx` → `E-project/E-project.csproj`; `net10.0`, nullable enabled, root namespace `E_project`. SDK 10.0.302. |
| Packages (csproj) | EF Core + Identity (`Microsoft.AspNetCore.Identity.EntityFrameworkCore` 10.0.0, `Microsoft.AspNetCore.Identity.UI` 10.0.0, `Microsoft.EntityFrameworkCore` 10.0.0, `.Design` 10.0.0, `.SqlServer` 10.0.0, `.Tools` 10.0.0) plus, new in P0-07, **`MailKit` 4.18.1**, which brings **`MimeKit` 4.18.1** transitively. Google authentication is still missing (P2-03); Facebook stays unused. |
| `Program.cs` | MVC template plus P0-02/P0-03: `AddControllersWithViews` with a global `AutoValidateAntiforgeryToken` filter; `AddDbContext<AppDbContext>` (SQL Server); `AddIdentity<ApplicationUser, IdentityRole>` with EF stores and default token providers; `AddAuthorization`; password policy and lockout; application cookie flags; five `Configure<T>` registrations; HTTPS redirection; HSTS + exception handler in production; status-code re-execution; security response headers; `UseAuthentication`/`UseAuthorization`; routing and static assets; two safe startup logs; and, just before `app.Run()`, the idempotent `DbInitializer.InitializeAsync(app.Services, app.Logger)` call (P0-06); and the P0-07 `AddScoped<IEmailService, EmailService>()` registration. **Still no external auth** (P2-03). |
| `Data` folder | `AppDbContext : IdentityDbContext<ApplicationUser>` with 21 domain `DbSet`s and an `OnModelCreating` that applies `Data/Configurations/*` (P0-03/P0-04). The 22 `IEntityTypeConfiguration` classes cover column lengths, unique and filter indexes, restricted deletes, and money precision. New in P0-06: `DbInitializer.cs` holds the idempotent base seed data, exposed as `DbInitializer.InitializeAsync` plus the public `AdminRole`/`UserRole`/`AdminEmail`/`AdminFullName` constants. |
| `Models` folder | `ApplicationUser : IdentityUser` plus all 21 approved domain entities from ARCH Section 28 (NGO, CauseCategory, Cause, Donation, DonationSetting, ProgramCategory, NgoProgram, ProgramInterest, FriendInvitation, Partner, GalleryItem, ContentPage, SiteContact, TeamMember, JobPosition, Milestone, Testimonial, FaqCategory, Faq, ContactQuery, NewsletterSubscriber) and the enums `PaymentMethod`, `DonationStatus`, `ProgramInterestStatus`, `InvitationStatus`, `ContactQueryStatus`. `ErrorViewModel.cs` is unchanged. |
| `Services` folder | Rewritten in P0-07. `IEmailService` is now an interface with one member, `Task<bool> SendAsync(EmailMessage, CancellationToken)`. `EmailService` is the only place SMTP exists: MailKit `SmtpClient`, `SecureSocketOptions.StartTls`, a 30-second client-side timeout, and a contract that a failed send is logged and returned as `false` instead of throwing. `Services/Email/` holds `EmailMessage`/`EmailAction` (the caller-supplied parts, no HTML), `EmailTemplates` (branded HTML + plain-text bodies; every caller value is HTML-encoded, with line breaks kept), and `EmailTheme` (layout and typography constants taken only from DESIGN 1.3/1.4 token values). New in P0-10: `IRateLimitService`/`RateLimitService` (in-memory fixed-window counters with per-window expiry) plus `Services/RateLimiting/` holding `RateLimitPolicy` (the approved ARCH 29 limits) and `RateLimitRequest`/`RateLimitResult`; registered with `AddMemoryCache()` and `AddSingleton`. New in P0-08: `IFileService` (one save and one delete method) and `FileService` (extension, declared-type, content-signature and size validation, generated names, relative paths, and a delete that refuses anything outside `/uploads/`), with `Services/Files/` holding `UploadFolder` and `FileUploadResult`/`FileUploadError`. The remaining services are still to come. New in P1-05 (16 Oct 2026): `ISiteContactService`/`SiteContactService` read the single Admin-editable `SiteContact` record that the public navbar and footer share. |
| `Helpers` folder | New in P0-09 (a structure addition: ARCH's tree does not list one). All six shared helpers live here: `PagedResult<T>` (items, page, page size, total count and pages, previous/next, first/last item numbers, `Empty`), `Money` (`Format`), `PakistanTime` (UTC+5 conversion, today in Pakistan, date and date-time formats), `Progress` (`Percent`, rounded and clamped 0-100), `PlainText` (HTML-encoded plain text, with a line-break variant) plus `PlainTextExtensions` for Razor, and `SafeReturnUrl` (`LocalOrFallback`). `Views/_ViewImports.cshtml` now has `@using E_project.Helpers`. |
| `Options` folder | New in P0-02: `AppOptions`, `SupportOptions`, `EmailOptions`, `SeedAdminOptions`, `GoogleOptions` (typed configuration; secret properties stay null when unset). |
| `Migrations` folder | Five migrations created and applied (P0-05): `M1_IdentityAndUserFields`, `M2_NgosCausesDonationsSettings`, `M3_ProgramsInterestsInvitations`, `M4_Content`, `M5_FaqsQueriesNewsletter`, plus `AppDbContextModelSnapshot.cs`. |
| Areas / ViewModels / assets | **No `Areas/` yet.** `ViewModels/Shared/` (P1-06) holds the models the shared partials take. Home and Privacy render inside the public `_Layout`; the shared navbar and footer use token-only stylesheets; rules for elements that a tag helper renders (anchors with `asp-*`, any `form`, `img` with `~/`) live in `site.css` Section 8 because a view-scoped stylesheet cannot reach them (see §7). `Views/Shared/` also holds the nine DESIGN 9 partials (page header, breadcrumb, pagination, filter bar, status badge, empty state, alert, toast, and confirmation modal) with token-only scoped styles, and the alert/toast/dialog behaviours are in `wwwroot/js/site.js`. The navbar and footer show the owner's `wwwroot/images/logo.png`, read contact details from `ViewData["SiteContact"]` (supplied by `_Layout` from `ISiteContactService`), and the footer posts newsletter signups to the planned P3-13 route. `wwwroot/css` contains the token-only base `site.css` and `tokens.css`; eight self-hosted Poppins/Inter WOFF2 files are under `wwwroot/fonts/`. `FileService` creates `wwwroot/uploads/<folder>/` on demand and `.gitignore` excludes runtime uploads. |
| Configuration | `appsettings.json` now also holds the non-secret keys (P0-02): `ConnectionStrings:DefaultConnection` (integrated security, no password), `App:PublicBaseUrl` = `https://localhost:7213`, `Support:ReplyTargetHours` = 24, `Email:SenderName` = Give-AID, `Email:SmtpHost` = smtp.gmail.com, `Email:SmtpPort` = 587. `appsettings.Development.json` still holds only `Logging`. **No secrets are present.** |
| User Secrets | `UserSecretsId` = `give-aid-e-project-secrets` added in P0-02; `dotnet user-secrets list` runs and reports no secrets. The owner must set the values (names: `SeedAdmin:Password`, `Email:SmtpUser`, `Email:SmtpPassword`, `Authentication:Google:ClientId`, `Authentication:Google:ClientSecret`). Until `SeedAdmin:Password` is set, `DbInitializer` logs a warning and leaves the seeded Admin uncreated (P0-06). |
| Database | `localhost\SQLEXPRESS` / `GiveAID` now has **29 tables** created from migrations only — 1 history table + 7 Identity + 21 domain (P0-05). All five migrations are applied and recorded in `__EFMigrationsHistory`. Seeded rows (P0-06): 2 roles, 8 cause categories, 6 programme categories, 1 `DonationSetting`, 1 `SiteContact`, 7 `ContentPage`s, and **0 users** (the seeded Admin is created only once `SeedAdmin:Password` is set). Note: ODBC Driver 18 still needs `TrustServerCertificate=True` (or `Encrypt=False`) for client tools. |
| `dotnet-ef` tool | Installed globally in P0-05 (version **10.0.12**). |
| Build | `dotnet build` **succeeds: 0 warnings, 0 errors** (~40 s). |
| App start | **Starts and serves pages in Development** (`http://localhost:5207` → Home and Privacy return HTTP 200). |
| Git | Branch `main` (per owner). Phase 0 is committed in `b09a2d8`; P1-01 to P1-04 and the initial P1-05 placeholder were committed in `dff59dc`. P1-05's completion (the footer, `ISiteContactService` + the `_Layout` wiring, the `site.css` Section 8 move, and the navbar logo) plus the documentation changes are in the working tree for the owner to commit. |
| Not started | Tasks beyond P1-05. Phase 0 and P1-01 to P1-05 are complete. |
| Next task | P1-07 (component partials: NGO Card, Cause Card, Programme tile and card, Story card, Testimonial Card, CTA Band, Query Form; Dev B). P1-08 follows; P1-09 (Admin layout, Dev A) follows P1-02. |
| Tasks done | 16 of 79 (P0-01 to P0-10; P1-01 to P1-06). |

**Corrections to the earlier notes (do not rely on the old text):**
1. **Packages:** the old note said Google, Facebook, and MailKit/MimeKit were installed. They were **not**. MailKit arrived with P0-07 (4.18.1, with MimeKit 4.18.1 transitively); Google auth is still needed by P2-03; Facebook is optional (RULES 21 forbids an active Facebook flow).
2. **Database connection:** the old note said the connection was built, but there was **no connection string anywhere** in code or configuration and no `UserSecretsId`. The `GiveAID` database itself existed and SQL Server is reachable. *(Resolved in P0-02: the non-secret connection string and `UserSecretsId` are now in place.)*
3. **"Code that may already exist":** `AppDbContext`, `ApplicationUser`, and `EmailService` existed only as empty placeholders and had to be rebuilt. *(Resolved: `AppDbContext` and `ApplicationUser` were completed in P0-03 and `EmailService` in P0-07.)*
4. `give-aid-sample-data.md` was missing but is required by P0-06. *(Resolved 13 Oct 2026: P0-06 skips Development sample-content seeding.)*
5. **Identity cascade deletes:** ARCH 28.5's "no cascade deletes" is satisfied for every application entity (verified from the built model). The six cascade FKs that remain belong to ASP.NET Core Identity's own framework tables (role claims, user claims/logins/roles/tokens), which are not part of the approved application model.

Update this table when something real changes (for example when a phase is merged).

---

## 5. Environment Setup Checklist
Do this once per machine. Never paste real values into this file.

1. Install the .NET 10 SDK, SQL Server Express (instance `SQLEXPRESS`), and the EF tool (`dotnet tool install --global dotnet-ef`).
2. Restore and build: `dotnet restore`, then `dotnet build`.
3. Set the User Secrets (names only; values stay on your machine):
   - `SeedAdmin:Password`
   - SMTP credentials for Gmail: the Gmail account name and an **app password** (create it in the Google account; it needs 2-Step Verification), and the sender address
   - Google sign-in client ID and client secret
4. Non-secret settings live in `appsettings` (see `ARCHITECTURE.md` Section 29): `Support:ReplyTargetHours` (24), `App:PublicBaseUrl`, the email sender name, and the SMTP host and port (`smtp.gmail.com`, 587 with STARTTLS).
5. Create the database from migrations: `dotnet ef database update`. The app seeds the base data itself at startup, so this step must come first.
6. Run the app: `DbInitializer` creates the roles, the categories, the settings records, and the `ContentPage` rows, and — once `SeedAdmin:Password` is set — the seeded Admin. Then sign in as the seeded Admin.
7. Email delivery needs the secrets `Email:SmtpUser` and `Email:SmtpPassword` (a Gmail **app password**, not the account password). Until they are set, `EmailService` logs a warning and skips sending, and every feature that sends mail keeps working (TASKS P0-07). Start the app with them set and the log line `Configuration loaded: ... SmtpCredentialsSet=True` confirms binding.

Useful commands:
```text
dotnet build
dotnet run
dotnet ef migrations add <MeaningfulName>
dotnet ef database update
dotnet user-secrets set "<Key>" "<value>"
```

---

## 6. Decisions Log (what was decided and where it is written)
| Date | Decision | Recorded in |
|---|---|---|
| 3 Oct 2026 | Multi-NGO platform with one central Admin; ASP.NET Core MVC, .NET 10, SQL Server, EF Core, Identity, MailKit; no public API; demo payments only | PRD 2, 22; ARCH 2 |
| 6 Oct 2026 | Navbar links follow the original document; "Donate" is only the Donate Now button | DESIGN 2.4; PRD 7 |
| 6 Oct 2026 | Orange is reserved for Donate actions; colors, fonts, sizes live only in `tokens.css` | DESIGN 1 |
| 7 Oct 2026 | Registration collects Full name, Email, Password, Confirm; phone, address, date of birth, and profession are collected after login (Complete Profile) | PRD 8.1; ARCH 7.1 |
| 7 Oct 2026 | Password reset is in scope; reset links valid for 5 minutes; show/hide password toggle | PRD 8.1; ARCH 25.5 |
| 8 Oct 2026 | All pending decisions approved: newsletter, testimonials, extended gallery, FAQs, My Queries replies, withdraw interest, donation settings, anonymous donations, invitation limits, categories, `IsFeatured` | RULES 21.1; ARCH 28 |
| 8 Oct 2026 | Password policy: 8+ characters with upper, lower, digit; 5 failed sign-ins lock for 5 minutes | ARCH 29 |
| 8 Oct 2026 | Complete Profile: phone and address required; date of birth and profession optional; no skip | PRD 8.1 |
| 8 Oct 2026 | Query reply target: 24 hours counted continuously; Admin sees an overdue badge; acknowledgment email is sent | PRD 12.3; ARCH 24.5 |
| 8 Oct 2026 | Demo cards: `4242 4242 4242 4242` succeeds, `4000 0000 0000 0002` fails, `4000 0000 0000 0010` stays pending | PRD 9; ARCH 29 |
| 8 Oct 2026 | Gallery, testimonials, FAQs, team, positions, and milestones are Admin-entered only (no outside API) | PRD 11; ARCH 28 |
| 10 Oct 2026 | Work split: Dev A builds the foundation and Admin side; Dev B builds the public site and user side | TASKS 1.2, 5 |
| 10 Oct 2026 | The programme entity class is named `NgoProgram` (other names keep "Program": `ProgramCategory`, `ProgramInterest`, `ProgramService`, `ProgramController`; foreign keys stay `ProgramId`) | ARCH 5, 28; RULES 4 |
| 10 Oct 2026 | Email uses Gmail SMTP (host `smtp.gmail.com`, port 587, STARTTLS) with an app password kept in User Secrets | ARCH 29; RULES 11 |
| 10 Oct 2026 | Every session starts by inspecting the current state of the project before any work | RULES 2; ARCH 19; TASKS 1.3 |
| 13 Oct 2026 | Packages are added with their own task (MailKit in P0-07, Google auth in P2-03; Facebook stays unused) | TASKS 4 |
| 13 Oct 2026 | The SQL Server connection string is non-secret and lives in `appsettings.json` (`localhost\SQLEXPRESS` / `GiveAID`, `TrustServerCertificate=True`) | TASKS 4; ARCH 29 |
| 13 Oct 2026 | P0-06 skips Development sample-content seeding; it seeds only roles, Admin, categories, `DonationSetting`, `SiteContact`, and `ContentPage` slugs (the `give-aid-sample-data.md` file is not used) | TASKS 4; ARCH 28.5 |
| 13 Oct 2026 | Workflow override for this session: no feature branches; work directly on `main` and the owner pushes the commits (overrides the branch/PR rule RULES 18.1 for this session) | RULES 1.1; TASKS 4 |
| 13 Oct 2026 | Config key naming (ASP.NET convention): `ConnectionStrings:DefaultConnection`; `Email:SenderName`, `Email:SmtpHost`, `Email:SmtpPort` (secret `Email:SmtpUser`, `Email:SmtpPassword`); `Authentication:Google:ClientId`, `Authentication:Google:ClientSecret`; `SeedAdmin:Password`; plus the documented `App:PublicBaseUrl` and `Support:ReplyTargetHours` | TASKS 4; ARCH 29 |
| 13 Oct 2026 | Typed options classes live in a new `Options/` folder (`Options/AppOptions.cs` and so on) | TASKS 4; ARCH 29 |
| 13 Oct 2026 | Production error handling is wired now: `UseExceptionHandler("/Home/Error")` + `UseStatusCodePagesWithReExecute("/Home/Error", "?statusCode={0}")`. The `/Home/Error` target is temporary until P1-08 builds the real system pages. | TASKS P0-03, P1-08; ARCH 27 |
| 13 Oct 2026 | EF configuration lives in `Data/Configurations/`, one `IEntityTypeConfiguration<T>` class per entity | ARCH 5, 28 |
| 13 Oct 2026 | `NewsletterSubscriber.UnsubscribeToken` max length is set to 64 (an implementation limit needed for the unique index; the documents do not give a length) | ARCH 28.4 |
| 13 Oct 2026 | The schema is split into five ordered migrations (M1-M5) as listed in TASKS P0-05. They were generated with a temporary model-staging block inside `AppDbContext`, which was removed after M5. | TASKS P0-05; RULES 6, 6.1 |
| 13 Oct 2026 | The `dotnet-ef` global tool (10.0.12) is installed on the development machine | MEMORY 5 |
| 13 Oct 2026 | P0-06 seed values chosen by the owner (the documents do not give them): `SiteContact` uses clear demo placeholders (address "Demo address, Karachi, Pakistan", email `Give-Aid@gmail.com`, phone `+92 300 0000000`, office hours "Mon to Sat, 9:00 AM to 5:00 PM"); a `ContentPage` is seeded with its slug and title only (Summary and Body stay empty, to be written in the Admin area); `CauseCategory.IconKey` is the name as a lower-case slug (for example `children-welfare`) because the documents do not set icon keys | TASKS 4; ARCH 28 |
| 13 Oct 2026 | The seeded Admin is created with only the ARCH 8 fields (Display Name "Give-Aid", email, role `Admin`, password from the secret), so `ProfileCompletedAtUtc` stays null and the Admin meets the Complete Profile step on first sign-in like any other account. Change this in `DbInitializer.SeedAdminAsync` if the owner prefers a ready profile. | TASKS P0-06; ARCH 8 |
| 13 Oct 2026 | `ContentPage` rows are seeded in every environment (TASKS P0-06 lists the slugs with the base seeds). ARCH 28.5's production list does not mention them; where the two disagree, TASKS P0-06 is treated as the specific instruction. | TASKS P0-06; ARCH 28.5 |
| 13 Oct 2026 | `DbInitializer` seeds data only; it does not call `Database.Migrate()`. The database is still created and updated with `dotnet ef database update` (RULES 6, TASKS P0-05). | RULES 6; TASKS P0-05 |
| 14 Oct 2026 | P0-07 ships the email **layout shell** only: `EmailMessage` carries the heading, paragraphs, an optional action link, and an optional note. Each task that sends mail supplies its own approved wording (P2-01, P2-04, P3-03, and later); no email copy was invented. | TASKS 4; PRD 14 |
| 14 Oct 2026 | Email markup is built in C# (`Services/Email/EmailTemplates.cs`), not in Razor email views, and uses inline styles only — no `<style>` block, no external CSS, font, or image — because email clients strip or block them. | TASKS 4; RULES 11 |
| 14 Oct 2026 | The email palette is **not** hard-coded: DESIGN 1.1 allows colors only in `tokens.css`, so the brand green is mirrored into `EmailTheme` after P1-01 creates that file. Until then the shell uses approved token values for layout and typography and no colors at all. | TASKS P0-07 (Section 4) |
| 14 Oct 2026 | `IEmailService.SendAsync` returns `bool` and never throws. A missing credential, an incomplete message, a cancelled request, and an SMTP failure are each logged and reported as `false`, because email must never break a registration, a query, or a donation. | RULES 10; ARCH 24.5, 25.3 |
| 14 Oct 2026 | Email logging masks every address (`g***@gmail.com`) and removes any configured SMTP credential from the detail string before it is written. | ARCH 30; RULES 10 |
| 14 Oct 2026 | The email shell uses the conventional 600px single column, because `--container-max` (1140px) is far too wide for email, and the SMTP client uses a 30-second timeout so a slow server cannot hold a request open. | TASKS P0-07 |
| 14 Oct 2026 | Upload destinations are the `UploadFolder` enum (ngos, programs, gallery, partners, testimonials, team), never a caller-supplied path string, so an upload cannot be pointed outside `wwwroot/uploads/`. | TASKS 4; RULES 14 |
| 14 Oct 2026 | An upload is accepted only when the extension is JPG/JPEG/PNG/WebP, a declared content type is an image type, the real content signature is an allowed image, and the signature agrees with the extension. A mismatch is refused (owner decision) rather than renamed to the detected type. | TASKS 4; RULES 14 |
| 14 Oct 2026 | "2 MB per image" is enforced as 2 MiB (2,097,152 bytes) against the real byte count read from the stream, not the client-reported length, so a large body is never buffered past the limit. | TASKS 4; RULES 14; ARCH 29 |
| 14 Oct 2026 | Stored upload names are generated (`Guid` + the canonical extension of the detected content, so a `.jpeg` upload is stored as `.jpg`); the original file name is never trusted and never stored, and the returned value is always a relative `/uploads/...` path. | RULES 14; ARCH 13 |
| 14 Oct 2026 | `DeleteImage` removes only paths under `/uploads/`; owner-supplied assets such as `/images/...` and any path that resolves outside the uploads folder are refused (logged) and left on disk. It returns `true` when the file is absent afterwards (removed, already gone, or nothing stored) and `false` when the path was refused or the delete failed. | RULES 14; ARCH 30 |
| 14 Oct 2026 | The six upload rejection messages in `FileService` are placeholders. The owner approved telling the user whether the type is wrong or the file is too big, but no document approves the wording; replace the constants when DESIGN specifies it. | TASKS 4; DESIGN 11.4 |
| 15 Oct 2026 | `tokens.css` is the single source of truth and is loaded by the layout **after `bootstrap.min.css` and before `site.css`**. It must load after Bootstrap because the mapping overrides Bootstrap's own `--bs-*` `:root` values (DESIGN 1.1, 1.7). | TASKS P1-01; DESIGN 1, 2.1 |
| 15 Oct 2026 | Poppins and Inter are self-hosted as WOFF2 under `wwwroot/fonts/` with `@font-face` + `font-display: swap`; the two `latin` and `latin-ext` subsets are shipped with their `unicode-range` (Inter v20 is served as one variable file for weights 400/500/600, so it is declared once per subset per weight, as Google does). No external font CDN is used. | DESIGN 1.3; TASKS P1-01 |
| 15 Oct 2026 | The stock template files `wwwroot/css/site.css` (`14px`, `16px`, `#258cfb`) and `Views/Shared/_Layout.cshtml.css` (hex colors) still hold literal values outside `tokens.css`; they are replaced by P1-02 (`site.css` base) and P1-03 (`_Layout`), which own those files. | DESIGN 1.1; TASKS P1-02, P1-03 |
| 14 Oct 2026 | Shared helpers live in one new `Helpers/` folder (owner decision). This is a structure addition; ARCHITECTURE's project tree still lists only `Services`, `Models`, `ViewModels`, `Data`, `Views`, `wwwroot`, `Migrations`. | TASKS P0-09 (Section 4) |
| 14 Oct 2026 | Money is formatted as whole rupees with thousands separators ("Rs. 1,250,000", "Rs. 0") and stored cents are rounded half away from zero, because every documented amount is a whole rupee. | TASKS P0-09 (Section 4); ARCH 29 |
| 14 Oct 2026 | Dates and times display in Pakistan time as "12 Oct 2026, 3:45 PM" and dates alone as "12 Oct 2026"; the offset is applied as a fixed five hours instead of through the time-zone database, because ARCH 29 specifies exactly UTC+5 with no daylight saving and this behaves identically on Windows and Linux. | TASKS P0-09 (Section 4); ARCH 29 |
| 14 Oct 2026 | Cause progress is a server-computed whole percentage, rounded half away from zero and clamped 0 to 100, returning 0 when the target is not positive. | ARCH 27, 29 |
| 14 Oct 2026 | Admin and user text is encoded by one helper: `PlainText.Encode` keeps line breaks as real newlines for containers styled `white-space: pre-line` (the documented site mechanism), and `PlainText.EncodeWithLineBreaks` emits `<br />` where no stylesheet applies (email bodies, headings, table cells). Each line is encoded separately, because the encoder would otherwise turn a newline into `&#xA;`. The email templates now call this shared helper instead of keeping a private copy. | ARCH 30; RULES 16 |
| 14 Oct 2026 | Return URLs go through `SafeReturnUrl.LocalOrFallback`, which keeps a value only when `Url.IsLocalUrl` accepts it and otherwise uses `/`. `Url.IsLocalUrl` already rejects absolute URLs, protocol-relative URLs (`//host`), and backslash-prefixed values (verified); `~/`-prefixed values are accepted because the framework treats them as local. | ARCH 30 |
| 14 Oct 2026 | Form rate limits are counted in memory (`IMemoryCache`) with a fixed window starting at the first attempt for that key, and expire with the cache entry. Nothing is written to the database, so no IP address or email address is stored and no migration is needed; restarting the app clears the counters. | TASKS P0-10 (Section 4); ARCH 29 |
| 14 Oct 2026 | The approved limits live once in `RateLimitPolicy`: query 5/hour per IP + 3/day per email, newsletter 5/hour per IP, password reset 3/hour per email + 10/hour per IP, invitations 5 per user per 24 hours. Sign-in lockout stays with Identity and honeypots stay with the forms. | ARCH 29; RULES 9 |
| 14 Oct 2026 | The invitation rule "the same recipient at most once every 7 days" is enforced by the invitation service (P3-13) against the recorded `FriendInvitation` rows, because those rows are the history the Admin sees and they survive a restart; `RateLimitPolicy.InvitationPerUser` covers only the 5-per-24-hours count. | TASKS P0-10 (Section 4); RULES 12 |
| 14 Oct 2026 | A refused attempt is not counted against any limit (counts taken before the refusal are undone), so repeated blocked attempts cannot extend a window. Keys are trimmed and case-folded so "User@Example.com" and "user@example.com " share one counter; a limit whose key is missing (no email, or an unreadable IP address) is skipped rather than applied to everyone. | ARCH 29 |
| 15 Oct 2026 | `site.css` is the token-only base sheet: it defines the utility classes the pages will reuse — `.ga-container` (`--container-max`/`--container-pad`), the `ga-btn` variants and the `--lg`/`--pill`/`--block` shapes, the form classes (`.ga-field`, `.ga-label`, `.ga-control`, `.ga-field-error`, `.ga-field-hint`, `.ga-error-summary`), `.ga-visually-hidden`, and the `:focus-visible` ring. It holds no hex colors and no raw font sizes. | TASKS P1-02; DESIGN 1.5, 6.4 |
| 15 Oct 2026 | The submit spinner needs a duration that no token provides: the `--transition-*` tokens include their easing ("600ms ease"), so they cannot be used inside the CSS `animation` shorthand. `site.css` uses a 0.75s placeholder, recorded as an open question in TASKS Section 4. | TASKS P1-02 (Section 4); DESIGN 1.5, 9.11 |
| 15 Oct 2026 | The button spinner and the `:focus-visible` ring were checked in a real browser: the spinner animation stops under `prefers-reduced-motion: reduce`, and a focused field shows the 3px `#1565C0` ring with a green border. | TASKS P1-02; DESIGN 1.1, 1.4 |
| 15 Oct 2026 | `_Layout.cshtml` follows the DESIGN 2.1 order exactly: skip link, `_Navbar`, `<main id="main">`, `_Footer`. The skip link's styles live in the layout's scoped stylesheet `_Layout.cshtml.css` (token-only) rather than in `site.css`. | TASKS P1-03; DESIGN 2.1, 2.4 |
| 15 Oct 2026 | The scoped-CSS bundle is named after the **assembly** (`E-project.styles.css`, from `E-project.csproj`), not the root namespace `E_project`. The template linked `E_project.styles.css`, which always returned 404, so no scoped CSS had ever loaded on any page. P1-03 corrected the link to `E-project.styles.css`. | TASKS P1-03; DESIGN 2.1 |
| 15 Oct 2026 | `_Navbar.cshtml` and `_Footer.cshtml` exist as empty placeholder partials so the P1-03 layout renders; P1-04 and P1-05 replace them with the real navbar and footer. `_ViewImports.cshtml` and `_ViewStart.cshtml` already met the task and were not changed. | TASKS P1-03, P1-04, P1-05 |
| 15 Oct 2026 | The navbar generates its links with tag helpers (`asp-controller`/`asp-action`, and `asp-route-page` for the About sub-pages), never with hand-written route strings, because DESIGN 2.4 says not to guess route names. About sub-pages use `/About?page=<slug>` with the seeded `ContentPage` slugs; the remaining targets are provisional and are confirmed when each page is built (TASKS Section 4). | TASKS P1-04; DESIGN 2.4, 6.13 |
| 15 Oct 2026 | The navbar's email and phone come from `ViewData["SiteContact"]` (a `SiteContact` record) and the block is omitted when it is absent, so nothing is hardcoded. P3-14 must set that ViewData value when it builds the SiteContact service. | TASKS P1-04, P3-14; DESIGN 2.4 |
| 15 Oct 2026 | The navbar is a partial with its own scoped stylesheet `Views/Shared/_Navbar.cshtml.css`; the sticky header uses `position: sticky` with `--z-header`, and desktop/mobile switch at the documented 992px breakpoint. | TASKS P1-04; DESIGN 2.4 |
| 15 Oct 2026 | The navbar JavaScript lives in `wwwroot/js/site.js` as an external file only, because the content security policy is `script-src 'self'`; inline scripts and inline event attributes are not allowed. | TASKS P1-04; ARCH 30 |
| 15 Oct 2026 | The owner resolved the conflicting newsletter statements in DESIGN 2.5: signup is approved, as confirmed by its dedicated approved subsection. P1-05 builds the form UI; P3-13 will implement submission handling and responses. | TASKS P1-05, P3-13; DESIGN 2.5 |

---

## 7. Gotchas and Conventions
- The SQL Server instance is written with a **single** backslash: `localhost\SQLEXPRESS`.
- Controllers call Services, Services call `AppDbContext`; Views contain no data access.
- Plain text only for Admin-entered content; never `Html.Raw`. Line breaks are shown with CSS.
- Money is `decimal`; time is stored in UTC and shown in Pakistan time; currency reads "Rs. 1,250,000".
- The raised amount of a cause is computed from successful donations; it is not a stored column.
- Uploaded files: JPG, PNG, WebP only, 2 MB maximum; the database stores relative paths.
- Facebook sign-in is not used (the package may stay installed).
- Sample content (NGOs, stories, FAQs, testimonials) is fictional. Do not publish text about events that did not happen.
- Demo data and test cards must be clearly labeled as demo wherever users see payments.
- The programme entity is `NgoProgram` (never `Program`), so it does not clash with the application's `Program` class.
- Gmail SMTP needs an app password, not the normal account password; keep it only in User Secrets.
- **CSS isolation cannot style what a tag helper renders.** An element that a tag helper acts on (`<a asp-action>`, `<img src="~/...">`) never receives the `b-...` scope attribute, and a `<form>` element never receives it either, so rules for it in a view-scoped stylesheet never match (dotnet/aspnetcore#41507). Put those rules in `wwwroot/css/site.css` (Section 8).

---

## 8. Open Items
| Date | Item | Status |
|---|---|---|
| 10 Oct 2026 | Names of Dev A and Dev B, repository URL, and submission or demo date (Section 3) | Waiting for the project owner |
| 10 Oct 2026 | Whether the Google sign-in keys (client ID and secret) are created yet | Waiting for the project owner |
| 13 Oct 2026 | Missing NuGet packages vs the docs: MailKit/MimeKit (P0-07) and Google auth (P2-03) are not installed (Facebook optional) | Resolved 13 Oct 2026: add each package with its own task |
| 13 Oct 2026 | `give-aid-sample-data.md` (Document map; required by P0-06) does not exist | Resolved 13 Oct 2026: skip Development sample-content seeding |
| 13 Oct 2026 | Where the SQL Server connection string should live (P0-02 does not list it; no `UserSecretsId` is set) | Resolved 13 Oct 2026: non-secret connection string in `appsettings.json` |
| 13 Oct 2026 | `obj/` artifacts were tracked in Git and `.gitignore` missed `obj/` (RULES 18) | Resolved 13 Oct 2026 (P0-02): `.gitignore` updated and `obj/` untracked |
| 13 Oct 2026 | `Data`/`Models`/`Services` stubs contradict ARCH 28 (`ApplicationDbContext` vs `AppDbContext`, etc.) | Default plan: rewrite them to match ARCH 28 in P0-03/P0-04/P0-07 |
| 13 Oct 2026 | `main` is protected (reviewed PR) but no PR/review path exists in this session — how should finished tasks be merged? | Resolved 13 Oct 2026: no feature branches; work directly on `main`; the owner pushes the commits |
| 13 Oct 2026 | P0-06 needs `SiteContact` values, `ContentPage` copy, cause-category icon keys, and the seeded Admin's profile fields, none of which the documents give | Resolved 13 Oct 2026: owner picked demo placeholders and slug+title-only pages; icon keys and the Admin profile follow the defaults above (§6) |
| 14 Oct 2026 | P0-07: the documents require "branded HTML and text templates" but give no markup, no colors, and no email wording | Resolved 14 Oct 2026: shell built in C# under `Services/Email/`, wording left to the sending tasks, colors deferred until `tokens.css` exists (see §6 and TASKS 4) |
| 14 Oct 2026 | P0-07: the email shell has layout and typography but **no brand colors** until P1-01 creates `tokens.css` (owner decision) | **Ready now**: `tokens.css` exists (P1-01, 15 Oct 2026), so copy the token palette into `EmailTheme` (one-file change) |
| 15 Oct 2026 | P1-01: the stock template files `wwwroot/css/site.css` and `Views/Shared/_Layout.cshtml.css` held literal values outside `tokens.css` | **Resolved**: P1-02 replaced `site.css` and P1-03 replaced `_Layout.cshtml.css` (both 15 Oct 2026); neither file now holds a hex color or raw font size |
| 15 Oct 2026 | P1-02: DESIGN requires a button spinner but specifies no spin duration, and no token supplies one | Open: `site.css` uses a 0.75s placeholder; owner answer requested in TASKS Section 4 |
| 15 Oct 2026 | P1-04: the public route names are not fully specified (DESIGN uses `/Causes` while ARCH names `CauseController`; no route is given for the About sub-pages, Our Partners, or Invite Friends) | Open: the navbar uses provisional tag-helper targets (`/About?page=<slug>`, `/Partner`, `/Cause`) that are confirmed when each page is built; question recorded in TASKS Section 4 |
| 15 Oct 2026 | P1-04: the navbar shows the email and phone from `ViewData["SiteContact"]`, which nothing sets yet | **Resolved 16 Oct 2026 (P1-05)**: `ISiteContactService`/`SiteContactService` plus the `_Layout` wiring now supply it for the navbar and footer; P3-14 keeps the Contact Us page |
| 15 Oct 2026 | P1-04: the logo is the wordmark because the owner has not supplied the logo file | **Resolved 16 Oct 2026**: the owner supplied `wwwroot/images/logo.png`; the navbar and footer now show it at `--size-logo-h` |
| 16 Oct 2026 | P1-04: the navbar menu, About Us panel, and mobile-panel link styles never apply (20px tall, underlined, `--color-primary`) because view-scoped CSS cannot reach tag-helper anchors | **Open**: move those rules to `site.css` Section 8 (the fix P1-05 received); P1-04 owns it |
| 14 Oct 2026 | P0-07: the "a test email is delivered" check needs the secrets `Email:SmtpUser` and `Email:SmtpPassword` (a Gmail app password) | **Waiting for the project owner**: set them and the delivery check can be run |
| 14 Oct 2026 | P0-08: the upload rejection messages are placeholders (no document approves upload-error wording) | Open: replace them in `FileService` when DESIGN specifies the copy |
| 14 Oct 2026 | P0-09: ARCHITECTURE's project tree does not include the new `Helpers/` folder | Open: add it to ARCH 5 when ARCHITECTURE is next revised (the folder and this note are recorded in §6) |
| 14 Oct 2026 | P0-10: in-memory limits reset when the app restarts, and they assume a single running instance | Accepted by the owner for this project (one instance, demo scope); a shared store would be needed only if the site is ever scaled out |
| 16 Oct 2026 | P1-06: DESIGN 9.4 gives no badge row for the invitation status "Sent" | Open: mapped to the Success row for now (`ViewModels/Shared/StatusBadgeModel.cs`); question recorded in TASKS Section 4 |
| 16 Oct 2026 | P1-06: DESIGN 9.8 fixes an auto-close duration only for a success toast (about 6 seconds) and says an error toast stays | Open: `ToastModel` takes an optional duration (success defaults to 6s; warning and info currently stay until closed); question recorded in TASKS Section 4 |
| 16 Oct 2026 | P1-06: DESIGN 9.1 gives the page-header subtitle "about 640px", which no token supplies | Open: implemented as `calc(var(--container-max) / 2)` (570px) to stay token-only; question recorded in TASKS Section 4 |

Resolved on 13 Oct 2026: package timing, sample-data seeding, connection-string location, and the branch/merge workflow (see rows above).

Resolved on 10 Oct 2026: the `Program` entity naming (now `NgoProgram`) and the SMTP provider (Gmail).

Add new questions here and in `TASKS.md` Section 4. Do not guess.

---

## 9. Developer Log

Add one entry per finished task or important event, newest at the bottom of your own section. Format:
`YYYY-MM-DD | Task ID | What changed (one to three lines) | Branch or pull request | Notes for the next person`

### 9.1 Dev A log
| Date | Task | What changed | Branch or PR | Notes |
|---|---|---|---|---|
| 13 Oct 2026 | P0-01 | Inspected the repository (packages, `Program.cs`, `Data`, `Services`, `Migrations`, `appsettings`, User Secrets), ran `dotnet build` (0 warnings/0 errors), confirmed SQL `localhost\SQLEXPRESS` is reachable and the `GiveAID` database is empty, and confirmed the app starts (HTTP 200). Rewrote Section 4, raised the conflicts, and recorded the owner's decisions (§6, §8). | `main` (no branch, per owner) | All P0-01 checks pass; changes are uncommitted for the owner to commit/push. |
| 13 Oct 2026 | P0-02 | Added `Options/` classes (App, Support, Email, SeedAdmin, Google); the non-secret keys in `appsettings.json` (connection string, `App:PublicBaseUrl`, `Support:ReplyTargetHours`, `Email:SenderName`/`SmtpHost`/`SmtpPort`); `UserSecretsId`; the `Configure<T>` registrations plus a safe startup config log in `Program.cs`; and untracked `obj/` with an updated `.gitignore`. Build 0/0; app starts with no secrets set (`SmtpCredentialsSet=False`) and serves HTTP 200. | `main` | No secrets in Git; the owner must set the User Secret values. |
| 13 Oct 2026 | P0-03 | Completed `ApplicationUser : IdentityUser` and `AppDbContext : IdentityDbContext<ApplicationUser>`; added the global anti-forgery filter, DbContext + Identity (EF stores, default token providers), password policy (8 / upper / lower / digit, no symbol), lockout (5 attempts / 5 min), unique email, cookie flags (HttpOnly, SameSite=Lax, Secure in production, sliding), `UseAuthentication`, status-code re-execution, and the security response headers including CSP. Build 0/0; headers present, POST without a token → 400, 404 → friendly error page, GET → 200. | `main` | The `/Home/Error` status-code target is temporary until P1-08; the anti-forgery 400 returns an empty body (not a system page). |
| 13 Oct 2026 | P0-04 | Added all 21 approved domain entities (ARCH Section 28) with their enums, 22 `IEntityTypeConfiguration` classes in `Data/Configurations/` (lengths, unique/filter indexes, `DeleteBehavior.Restrict`, `decimal(18,2)` money), the domain `DbSet`s, and `OnModelCreating` applying the configurations. Verified from a temporary model dump: 28 entity types, four `decimal(18,2)` columns, no cascade-delete FKs among application entities. Build 0/0; app starts and serves HTTP 200. | `main` | Identity's own tables keep the framework's cascade deletes; the temporary model dump was removed after verification. |
| 13 Oct 2026 | P0-05 | Installed the `dotnet-ef` tool (10.0.12) and created plus applied five migrations in order (M1 Identity + user fields; M2 NGOs/categories/causes/donations/settings; M3 programmes/interests/invitations; M4 content; M5 FAQs/queries/newsletter) using a temporary model-staging block that was then removed. `has-pending-model-changes` reports none; `database update` created 29 tables; all 14 application FKs are `NO_ACTION`, the four money columns are `decimal(18,2)`, and the 7 unique + 4 filter indexes exist; the app still serves HTTP 200. | `main` | The database now has tables; a fresh clone only needs `dotnet ef database update`. |
| 13 Oct 2026 | P0-06 | Added `Data/DbInitializer.cs` (idempotent roles `Admin`/`User`, the seeded Admin from `SeedAdmin:Password`, 8 cause categories, 6 programme categories, the single `DonationSetting` and `SiteContact`, and 7 `ContentPage` slugs) and wired it into `Program.cs` before `app.Run()`. First run: 2 roles, 8 + 6 categories, 1 + 1 settings rows, 7 pages, 12 INSERTs total; second run: **0 INSERT/UPDATE/DELETE** and identical counts. The Admin path was verified with a temporary environment password (`CheckPasswordAsync` = True, role `Admin`) and that throwaway account was then deleted, so 0 users remain. Build 0/0; app serves HTTP 200. | `main` | The seeded Admin appears the first time the app runs with `SeedAdmin:Password` set; the temporary password never touched a file. No sample content is seeded, per the owner's decision. |
| 14 Oct 2026 | P0-07 | Added `MailKit` 4.18.1 and rewrote `Services/IEmailService.cs` (now an interface) and `Services/EmailService.cs` (Gmail SMTP over STARTTLS, masked secret-free failure logging, never throws); new `Services/Email/` holds `EmailMessage`/`EmailAction`, `EmailTemplates` (branded HTML + plain text, every caller value encoded) and `EmailTheme` (DESIGN 1.3/1.4 values, no colors yet); registered `AddScoped<IEmailService, EmailService>()`. | `main` | Verified with a temporary harness that was then removed: 18 checks pass, including a strict XML parse of the generated HTML, a real STARTTLS handshake plus auth attempt against `smtp.gmail.com:587`, and both rendered bodies. The harness caught two real defects that were fixed: HTML-encoded newlines (`&#xA;`) instead of line breaks, and nested double quotes breaking `style` attributes. Live delivery still needs the app-password secret. |
| 14 Oct 2026 | P0-08 | Added `Services/IFileService.cs` and `Services/FileService.cs` (extension, declared-type, content-signature and 2 MiB validation; generated names; relative `/uploads/...` paths; a delete limited to the uploads folder) plus `Services/Files/` (`UploadFolder`, `FileUploadResult`/`FileUploadError`), registered `AddScoped<IFileService, FileService>()`, and ignored `wwwroot/uploads/` in `.gitignore`. | `main` | Verified with a temporary harness that was then removed: 28 checks pass (JPG/PNG/WebP saved with byte-for-byte content; SVG and executables rejected by extension and by content; oversize rejected; extension/content mismatch rejected; delete removes a stored upload and refuses non-upload and traversal paths). The two harness failures seen on the way were harness defects, not product defects: a scoped service resolved from the root provider, and `FormFile` truncating a stream to its declared length. |
| 14 Oct 2026 | P0-09 | Added the `Helpers/` folder with `PagedResult<T>`, `Money`, `PakistanTime`, `Progress`, `PlainText` (+ `PlainTextExtensions` for Razor), and `SafeReturnUrl`; added `@using E_project.Helpers` to `_ViewImports.cshtml`; and moved `EmailTemplates` onto the shared plain-text encoder instead of its private copy. | `main` | Verified with a temporary harness that was then removed: 54 checks pass (money formats, Pakistan-time offset and cross-midnight dates, progress rounding and clamping, paging arithmetic including the empty page, plain-text encoding for both line-break mechanisms, the two Razor wrappers, and the three email-body checks re-run after the refactor). The harness caught a real defect: encoding a whole block with `HtmlEncoder` turns newlines into `&#xA;`, so each line is encoded separately. |
| 14 Oct 2026 | P0-10 | Added `Services/IRateLimitService.cs`, `Services/RateLimitService.cs` (in-memory fixed-window counters over `IMemoryCache`, refused attempts rolled back, keys trimmed and case-folded) and `Services/RateLimiting/` (`RateLimitPolicy` with the six approved limits, `RateLimitRequest`, `RateLimitResult`); registered `AddMemoryCache()` and `AddSingleton<IRateLimitService, RateLimitService>()`. | `main` | Verified with a temporary harness that was then removed: 23 checks pass, covering each approved limit (query per IP and per email together, newsletter per IP, password reset per email and per IP, invitations per user), the rollback of counts on a refused attempt, missing keys, case/space key normalisation, window expiry after its own duration, and 20 concurrent attempts against one key allowing exactly 5. |

### 9.2 Dev B log
| Date | Task | What changed | Branch or PR | Notes |
|---|---|---|---|---|
| 15 Oct 2026 | P1-01 | Added `wwwroot/css/tokens.css` (the 94 DESIGN 1.7/1.8 token declarations plus 12 `@font-face` rules), self-hosted 8 WOFF2 files under `wwwroot/fonts/` (Poppins 500/600/700, Inter 400/500/600; latin + latin-ext), and linked `tokens.css` into `Views/Shared/_Layout.cshtml` after Bootstrap and before `site.css`. | `main` | Verified on the running app: the 94 declarations diff clean against DESIGN 1.7+1.8; all 8 fonts serve HTTP 200 as `font/woff2` (so the relative `../fonts/` paths resolve); the served HTML links bootstrap → `tokens.css` → `site.css`; and Bootstrap's reboot takes `body` from the mapped `--bs-body-font-family/-color/-bg`. Build 0/0. Open: the `site.css`/`_Layout.cshtml.css` literals belong to P1-02/P1-03. |
| 15 Oct 2026 | P1-02 | Rewrote `wwwroot/css/site.css` as the token-only base (DESIGN 1.5, 6.4): base typography, `.ga-container`, the `ga-btn` variants with hover/disabled/loading states, form fields with focus and invalid states, an error summary, `.ga-visually-hidden`, the `:focus-visible` ring, and reduced-motion handling. Removed the stock template's `14px`/`16px` and `#258cfb`. | `main` | Verified with headless Chrome against the served CSS and with static checks: buttons render `#1F6F5C`/white, `#F28C28`/`#1A1A1A`, and transparent/green with 44px min-height and 8px radius; a focused field shows a 3px `#1565C0` ring and a green border; `aria-invalid` gives the `#C62828` border; the spinner animates and stops under reduced motion; all 12 contrast pairs pass AA; `site.css` has no hex colors or raw font sizes and every `var()` is defined in `tokens.css`. Build 0/0. The browser test caught a real defect that was fixed: `--transition-slide` (`600ms ease`) is invalid inside the `animation` shorthand, so the spinner did not animate. |
| 15 Oct 2026 | P1-03 | Rebuilt `Views/Shared/_Layout.cshtml` to DESIGN 2.1 (skip link first, then `_Navbar`, `<main id="main">`, `_Footer`, then scripts), rewrote `Views/Shared/_Layout.cshtml.css` as the token-only skip-link stylesheet, added empty `_Navbar`/`_Footer` placeholder partials, and fixed the scoped-CSS link from `E_project.styles.css` (404) to `E-project.styles.css`. | `main` | Verified on the running app: Home and Privacy return HTTP 200; `lang="en"`, viewport meta and the `Page | Give-AID` title are present; the stylesheet order is bootstrap → tokens → site → scoped; the skip link is the first body child and first focusable element and moves from clipped (`inset(50%)`) to visible on focus; `<main id="main">` is present; only the two partials are referenced. Build 0/0. Fixed a real defect: no scoped CSS had ever loaded because the template linked the namespace name instead of the assembly name. |
| 15 Oct 2026 | P1-04 | Rebuilt `Views/Shared/_Navbar.cshtml` to DESIGN 2.4 (two-row sticky header on desktop, compact row with hamburger below 992px, About Us dropdown with the seven approved items, guest Login/Register, signed-in user menu, Donate Now, mobile panel with the About accordion and contact details), added its token-only `_Navbar.cshtml.css`, and wrote the navbar interactions in `wwwroot/js/site.js`. | `main` | Verified in a real browser over the DevTools protocol on the running page: menu is exactly Home | Help Centre | About Us | Our Partners | Register with the seven About Us items and Donate Now; About opens on click, closes on Esc (focus returns to the button) and on outside click; user menu, mobile panel and mobile accordion toggle with correct `aria-expanded`; a link tap closes the mobile panel; no horizontal overflow at 375/768/1280; hamburger is 44\u00d744; header sticky with z-index 100; `node --check` passes. Build 0/0. The browser test caught and fixed one real defect: Esc closed the About panel and the focus it then returned to the button immediately reopened it. |

| 15 Oct 2026 | P1-05 | Replaced the footer placeholder with a responsive newsletter band, four content columns, About Us and Explore navigation, Admin-editable contact details, and the demo trust line. Added token-only scoped styles for mobile, tablet, and desktop. | `main` | Build and rendered-page checks pass; P3-13 will add the newsletter POST handler and P3-14 will supply `ViewData["SiteContact"]`. |
| 16 Oct 2026 | P1-05 | Completed the public footer. Added `Services/ISiteContactService.cs` and `Services/SiteContactService.cs` (registered `AddScoped<ISiteContactService, SiteContactService>()`) and made `_Layout.cshtml` supply `ViewData["SiteContact"]` from the single seeded record; moved every navbar/footer rule that targets a tag-helper element into `wwwroot/css/site.css` Section 8; the navbar and footer now use the owner's `wwwroot/images/logo.png`. | `main` (owner commits) | Verified on the running app through the DevTools protocol at 375/768/1280: footer columns 1/2/4, the four contact lines from the seeded `SiteContact`, 44px link rows in `--color-on-dark-muted`, a 48px newsletter field and button (stacked below 992px, one row above), 48px logos, no horizontal scrolling. Build 0/0. This run found a real defect: a view-scoped stylesheet can never reach tag-helper elements (dotnet/aspnetcore#41507), so the footer links were 20px tall in unreadable `#1F6F5C` on dark green, the logos rendered at 293/343px, and the newsletter form was `display:block`. Open for P1-04: the navbar menu, About panel, and mobile-panel link styles are in the same dead position. |
| 16 Oct 2026 | P1-06 | Added the nine shared partials of DESIGN 9 (`_PageHeader`, `_Breadcrumb`, `_Pagination`, `_FilterBar`, `_StatusBadge`, `_EmptyState`, `_Alert`, `_Toast`, `_ConfirmModal`) with token-only scoped styles, the `ViewModels/Shared/` models they take (including the `StatusBadges` mapper for the stored statuses), and the shared behaviours in `site.js` (alert close, toast timers with hover/focus pause, and the confirmation dialog on a native `<dialog>`). | `main` (owner commits) | Verified with 27 checks on the running app at 375/768/1280px against the tokens themselves: page header band and typography, breadcrumb with `aria-current` and mobile truncation, the GET filter form with chips and a working Filters panel, all six badge tones, the empty state tile, `role="alert"`/`role="status"`, the 44px dismissing alert, toast timers (success 6s and warning 3s close, error stays), and the dialog focusing Cancel first, closing on Cancel and Esc, and returning focus to its trigger. Build 0/0. The temporary preview controller and view were removed, so `/DevPreview` is 404 again. New finding: a `<form>` never receives the scope attribute either, so the filter-bar and modal form rules live in `site.css` Section 8. |

### 9.3 Agent handoff notes
Write here when a coding agent stops mid-task so the next session can resume:
| Date | Task | Where it stopped | Next step |
|---|---|---|---|
| 13 Oct 2026 | P0-06 | `DbInitializer` is finished and verified; the temporary verification block was removed and the throwaway Admin deleted. Stopped before P0-07 pending approval. | On approval, start P0-07 (`EmailService` with MailKit/MimeKit: branded HTML and text templates, safe failure logging). Note the owner still has to set `SeedAdmin:Password` before the seeded Admin exists. |
| 14 Oct 2026 | P0-07 | `EmailService` and the email shell are finished and verified; the temporary harness was removed and the final source is clean. Live delivery is unverified because `Email:SmtpUser`/`Email:SmtpPassword` are unset, and the shell has no brand colors by owner decision. | Set the Gmail app password to run the delivery check, then start P0-08 (`FileService`; ARCH 13, 29; RULES 14). After P1-01 creates `tokens.css`, mirror its palette into `EmailTheme`. |
| 14 Oct 2026 | P0-08 | `FileService` is finished and verified (28 harness checks, harness then removed) and `wwwroot/uploads/` is git-ignored. Left open by decision: the six rejection messages are placeholders. | Start P0-09 (shared helpers: ARCH 29; DESIGN 9). The P0-07 live-delivery check still waits on the Gmail app password. |
| 14 Oct 2026 | P0-09 | The six helpers are finished and verified (54 checks, harness then removed); the email templates were moved onto the shared plain-text helper and re-checked. Open by decision: ARCH's tree does not list the new `Helpers/` folder. | Start P0-10 (rate limits: ARCH 29; the query, newsletter, password-reset, and invitation limits). The P0-07 live-delivery check still waits on the Gmail app password. |
| 14 Oct 2026 | P0-10 | The rate-limit service is finished and verified (23 checks, harness then removed). Phase 0 is complete. Open: the P0-07 live-delivery check and the P0-08 upload messages and P0-09 ARCH tree note. | Phase 0's gate is met, so start Phase 1 — P1-01 (tokens/fonts, Dev B) or P1-09 (Admin layout, Dev A). After P1-01, mirror `tokens.css` into `EmailTheme` (P0-07). | Two checks are still open: live delivery (`Email:SmtpUser`/`Email:SmtpPassword` unset) and the brand palette (deferred to P1-01 by owner decision). | Set the Gmail app password to run the delivery check, then start P0-08 (`FileService`: ARCH 13, 29; RULES 14). After P1-01 creates `tokens.css`, mirror its palette into `EmailTheme`. |
| 15 Oct 2026 | P1-01 | `tokens.css`, the 8 self-hosted fonts, and the `_Layout` stylesheet link are finished and verified on the running app. | Start P1-02 (`site.css` base: typography, container, buttons, form and validation styles, focus ring, reduced motion; DESIGN 1.5, 6.4) — it owns the remaining `site.css` literals. After P1-01, mirror the token palette into `EmailTheme` (the open P0-07 follow-up). |
| 15 Oct 2026 | P1-02 | The token-only `site.css` base is finished and verified; the stock template literals are gone from `site.css`. Open by decision: the spinner duration is a 0.75s placeholder (TASKS Section 4). | Start P1-03 (`_Layout.cshtml`: skip link, head, viewport, `<main id="main">`, scripts; `_ViewImports`, `_ViewStart`; DESIGN 2.1) — it owns the remaining template `_Layout.cshtml.css`. The P0-07 live-delivery check still waits on the Gmail app password. |
| 15 Oct 2026 | P1-03 | The `_Layout` shell, the skip-link scoped stylesheet, and the `_Navbar`/`_Footer` placeholders are finished and verified. `_ViewImports`/`_ViewStart` needed no change. | Start P1-04 (`_Navbar.cshtml`: two rows, sticky, About Us panel, guest and signed-in states, mobile panel, minimal `site.js`; DESIGN 2.4) and replace the `_Navbar` placeholder. The P0-07 live-delivery check still waits on the Gmail app password, and the spinner duration is still a placeholder (TASKS Section 4). |
| 15 Oct 2026 | P1-04 | The navbar, its scoped stylesheet, and the `site.js` interactions are finished and verified. Open by design: the public route names and the `ViewData["SiteContact"]` wiring (both recorded in TASKS Section 4 / MEMORY 8), and the logo is still the wordmark. | Start P1-05 (`_Footer.cshtml`: four columns, contact details, newsletter band, bottom bar; DESIGN 2.5) and replace the `_Footer` placeholder. The P0-07 live-delivery check still waits on the Gmail app password, and the spinner duration is still a placeholder (TASKS Section 4). |
| 15 Oct 2026 | P1-05 | Footer implementation is complete; no footer-specific follow-up remains. | Continue with P1-06 (shared partials and helpers; DESIGN 9). P3-13 will add the newsletter POST handler; P3-14 will supply `ViewData["SiteContact"]`. |
| 16 Oct 2026 | P1-05 | Finished the footer: the contact source (`ISiteContactService` + the `_Layout` wiring), the CSS-isolation fix for the navbar/footer tag-helper elements, and the owner's logo are done and verified. Nothing is committed; the working tree is the owner's to commit, and P1-06 has not started. | On approval, start P1-06 (shared partials and helpers; DESIGN 9). Two items are open outside P1-05: the P1-04 navbar menu/panel/mobile link styles need the same move to `site.css` Section 8, and the P0-07 live-delivery check still waits on `Email:SmtpUser`/`Email:SmtpPassword` (the spinner duration is still a placeholder, TASKS Section 4). Also open for P3-14: `SiteContactService` already exists, so only the Contact Us page and the three-place check remain. |
| 16 Oct 2026 | P1-06 | The nine shared partials of DESIGN 9, their `ViewModels/Shared/` models, and their `site.js` behaviours are finished and verified; no harness files remain and nothing is committed. | On approval, start P1-07 (component partials: NGO Card, Cause Card, Programme tile and card, Story card, Testimonial Card, CTA Band, Query Form; DESIGN 4, 5, 6; Dev B). Open outside P1-06: the P1-04 navbar link styles still need the `site.css` Section 8 move, and TASKS Section 4 now holds three small DESIGN questions raised by P1-06. |

---

## 10. Demo Guide (for the viva and testing)
- **Admin sign-in:** the seeded Admin email in Section 2 and the password from the secret `SeedAdmin:Password`.
- **Demo donation:** use `4242 4242 4242 4242` for success, `4000 0000 0000 0002` for a failed payment, and `4000 0000 0000 0010` for a pending payment; any future expiry and any 3-digit CVV.
- **Emails:** every message goes through `IEmailService`; the branded HTML and text shell is built by `Services/Email/EmailTemplates.cs`. Set the secrets `Email:SmtpUser` and `Email:SmtpPassword` (Gmail **app password**) to actually deliver mail; without them the log says the send was skipped and the page still works.
- **Sample content:** none is seeded (owner decision, 13 Oct 2026): `DbInitializer` creates only the roles, the Admin, the categories, the settings records, and the empty `ContentPage` rows. Any NGOs, causes, programmes, stories, and FAQs used in the demo are entered through the Admin area. The `give-aid-sample-data.md` file named in the Document map does not exist and is not used.
- **Flows to show:** register and complete profile; Google sign-in; forgot and reset password (5-minute link); choose a cause and donate; show programme interest and withdraw it; invite a friend; raise a query and see the Admin's reply under My Queries; newsletter signup and unsubscribe; Admin manages an NGO, a cause, a programme, a gallery story, an FAQ, and replies to a query.

---

## 11. Glossary
| Term | Meaning |
|---|---|
| NGO | An organization listed on Give-AID; one central Admin manages all NGOs |
| Cause | A donation target that belongs to one NGO and one cause category |
| Cause category | A theme such as Children Welfare or Education |
| Programme | An activity or event run by an NGO (class `NgoProgram` in code; other related names use "Program") |
| Programme interest | A user's non-binding request to take part in an upcoming programme |
| NGO Card, Cause Card, Story Card | Reusable cards defined in `DESIGN.md` |
| CTA Band | Reusable dark call-to-action band (Home, About Us, Help Centre, Contact Us) |
| Query | A message from a guest or user through the Query Form; the Admin replies by email |
| Demo payment | The payment flow that never moves real money and never stores card data |
| Token | A named design value in `tokens.css` (color, font size, spacing, and so on) |
