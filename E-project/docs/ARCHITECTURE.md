# Give-AID Architecture Document

## 1. Purpose
This document defines the approved technical architecture for Give-AID. Product scope is defined in `docs/PRD.md`; mandatory implementation behavior is defined in `docs/RULES.md`.

## 2. System Summary
Give-AID is a server-rendered ASP.NET Core MVC multi-NGO donation website. Guests browse public content and submit Contact Us queries. Registered users sign in with email/password or Google, make dummy donations, view their own history, invite friends by email, and submit interest in eligible upcoming programmes. A central Admin manages platform data.

No public API, SPA frontend, real payment processing, separate NGO dashboards, or NGO manager accounts are included initially.

## 3. Identity and Stack
| Item | Value |
|---|---|
| Product | Give-AID |
| Folder | `E-project` |
| Root C# namespace | `E_project` |
| Template | ASP.NET Core Web App (MVC) |
| Framework | .NET 10 |
| UI | Razor Views (`.cshtml`) |
| Database server | `localhost\SQLEXPRESS` |
| Database | `GiveAID` |
| Database strategy | EF Core Code First |
| Auth | ASP.NET Core Identity + Google OAuth |
| Email | MailKit + MimeKit |
| Payment | Dummy/test flow |
| Images | `wwwroot/uploads`, relative DB paths |
| Logging | Built-in `ILogger<T>` |
| Validation | Data Annotations + ModelState |
| Testing | Manual browser testing |

## 4. Layer Boundaries
```text
Browser → Controller → Service → AppDbContext → SQL Server
                             ↓
                         ViewModel
                             ↓
                      Razor View (.cshtml)
```

- **Controllers:** requests, auth, `ModelState`, service calls, ViewModels, views/redirects.
- **Services:** business logic, email, uploads, donation, programme interest, invitations.
- **Data:** `AppDbContext`, migrations, seed initializer, EF configuration.
- **Models:** entity/domain classes and `ApplicationUser`.
- **ViewModels:** input/output models for Views and forms.
- **Views:** rendering only; no database or business logic.
- **Admin Area:** Admin-only MVC controllers/views.

No generic repository or Unit of Work pattern. Services use `AppDbContext` directly through DI.

### 4.1 Home Page Responsibility Boundaries
Home page data flow:
```text
Persistence / Query Layer
        ↓
Existing Application Service
        ↓
HomeController
        ↓
Home ViewModel
        ↓
Razor View + Section JavaScript
```

- Razor views must not query the database.
- JavaScript must not calculate fundraising totals or eligibility.
- Reusable components follow existing project conventions (partials or ViewComponents). Check the repository before choosing; do not impose a new pattern.

## 5. Intended Structure
```text
E-project/
├── Areas/Admin/
│   ├── Controllers/
│   ├── ViewModels/
│   └── Views/
├── Controllers/
│   ├── HomeController.cs
│   ├── AccountController.cs
│   ├── DonateController.cs
│   ├── NgoController.cs
│   ├── ProgramController.cs
│   ├── NewsletterController.cs
│   ├── CauseController.cs
│   ├── AboutController.cs
│   ├── PartnerController.cs
│   ├── MyAccountController.cs
│   ├── HelpController.cs
│   ├── ContactController.cs
│   ├── InvitationController.cs
│   └── GalleryController.cs
├── Data/
│   ├── AppDbContext.cs
│   ├── DbInitializer.cs
│   └── Configurations/
├── Models/
│   ├── ApplicationUser.cs
│   ├── NGO.cs
│   ├── Cause.cs
│   ├── Donation.cs
│   ├── NgoProgram.cs
│   ├── Partner.cs
│   ├── GalleryItem.cs
│   ├── ContactQuery.cs
│   ├── ProgramInterest.cs
│   ├── FriendInvitation.cs
│   ├── ContentPage.cs
│   ├── FaqCategory.cs
│   └── Faq.cs
├── ViewModels/
│   ├── Account/
│   ├── Donation/
│   ├── Cause/
│   ├── Contact/
│   ├── Help/
│   ├── Invitation/
│   ├── MyAccount/
│   ├── NGO/
│   ├── Program/
│   └── Shared/
├── Services/
│   ├── IEmailService.cs
│   ├── EmailService.cs
│   ├── IFileService.cs
│   ├── FileService.cs
│   ├── IDonationService.cs
│   ├── DonationService.cs
│   ├── INgoService.cs
│   ├── NgoService.cs
│   ├── IProgramService.cs
│   ├── ProgramService.cs
│   ├── IContactQueryService.cs
│   ├── ContactQueryService.cs
│   ├── IProgramInterestService.cs
│   ├── ProgramInterestService.cs
│   ├── IFriendInvitationService.cs
│   ├── FriendInvitationService.cs
│   ├── IFaqService.cs
│   ├── FaqService.cs
│   ├── ICauseService.cs
│   ├── CauseService.cs
│   ├── IPartnerService.cs
│   ├── PartnerService.cs
│   ├── IContentService.cs
│   ├── ContentService.cs
│   ├── IGalleryService.cs
│   ├── GalleryService.cs
│   ├── IProfileService.cs
│   ├── ProfileService.cs
│   ├── INewsletterService.cs
│   └── NewsletterService.cs
├── Views/
│   ├── Account/
│   ├── Contact/
│   ├── Donate/
│   ├── About/
│   ├── Cause/
│   ├── Gallery/
│   ├── Help/
│   ├── Invitation/
│   ├── MyAccount/
│   ├── Partner/
│   ├── Home/
│   ├── NGO/
│   ├── Program/
│   └── Shared/
├── wwwroot/
│   ├── css/site.css
│   ├── js/site.js
│   ├── images/
│   └── uploads/ngos/
│       uploads/programs/
│       uploads/gallery/
│       uploads/partners/
├── Migrations/
└── docs/
```
Create items incrementally when their approved task begins; do not create speculative empty files.

## 6. Database Architecture

### 6.1 Context and Migrations
`Data/AppDbContext.cs` inherits from `IdentityDbContext<ApplicationUser>`. EF Code First migrations are the only approved application schema mechanism.

```bash
dotnet ef migrations add MeaningfulMigrationName
dotnet ef database update
```

Do not use `EnsureCreated()`, delete migrations, drop the database, or manually create application tables without explicit approval. Team migration rules (parallel work, conflicts, snapshot handling) are in RULES Section 6.1.

### 6.2 Planned Entities
| Entity | Purpose |
|---|---|
| `ApplicationUser` | Identity user: Full Name, Phone Number, Address, Date of Birth, Profession |
| `NGO` | NGO listed on platform |
| `Cause` | Donation cause belonging to one NGO |
| `Donation` | Dummy donation by authenticated user for a Cause |
| `NgoProgram` | Programme/event belonging to one NGO |
| `Partner` | Partner/supporter record |
| `GalleryItem` | Programme/activity image |
| `ContactQuery` | Guest/user contact query |
| `ProgramInterest` | User interest submission for one upcoming programme |
| `FriendInvitation` | Invitation activity record when tracking is implemented |
| `ContentPage` | Editable public content |
| Approved additional entities | `CauseCategory`, `ProgramCategory`, `Testimonial`, `FaqCategory`, `Faq`, `TeamMember`, `JobPosition`, `Milestone`, `SiteContact`, `DonationSetting`, `NewsletterSubscriber`; full field lists are in Section 28 |

Entity fields/relationships must be finalized in the relevant approved task before coding.

### 6.3 Time and Money
Persist timestamps in UTC; prefer `DateTimeOffset.UtcNow`. Use `decimal` for money. Do not use `float`/`double` for amounts.

## 7. Authentication and User Data

### 7.1 Local Identity
ASP.NET Core Identity is primary. Use `UserManager<ApplicationUser>`, `SignInManager<ApplicationUser>`, and `RoleManager<IdentityRole>` where needed. Never manually hash/store/compare passwords.

Registration and profile information (owner decision):
```text
Registration form (account information):
- Full Name
- Email Address
- Password
- Confirm Password

Complete Profile, right after the first login:
- Phone Number
- Address
- Date of Birth
- Profession
```

The profile fields on `ApplicationUser` are nullable because they are collected after registration. Approved rules: Phone Number and Address are required on the Complete Profile page; Date of Birth and Profession are optional; the page cannot be skipped and is shown only until the profile is saved (`ProfileCompletedAtUtc`). Full Name, Email, Password, and Confirm Password are required at registration.

### 7.2 Google
Google OAuth creates or links an external login to the local Identity user. Linking to an existing local account happens only when Google confirms the email address. Secrets remain in User Secrets/environment configuration. Details are in Section 25.6.

### 7.3 Facebook
Facebook is not active in initial UI/configuration. The installed package may stay unused.

### 7.4 Roles
Roles: `Admin`, `User`.

`[Authorize]` protects authenticated features. `[Authorize(Roles = "Admin")]` protects all Admin Area functionality.

## 8. Seeded Admin
Seed roles `Admin` and `User`, and seed one Admin account idempotently.

| Field | Value |
|---|---|
| Display Name | Give-Aid |
| Email | Give-Aid@gmail.com |
| Role | Admin |
| Password source | `SeedAdmin:Password` through User Secrets in development; environment secrets in production |

Never write the actual password into source files, docs, commits, logs, or `appsettings.json`.

## 9. Admin Area
Use an MVC Area under `Areas/Admin/`. Admin routes and responsibilities:

| Route | Purpose | Notes |
|---|---|---|
| `/Admin/Dashboard` | Summary counts and recent activity | Read-only |
| `/Admin/NGOs` | NGO CRUD | Soft delete (deactivate); logo/cover upload through `IFileService` |
| `/Admin/Causes` | Cause CRUD | Soft delete; target and raised amounts as `decimal` |
| `/Admin/Categories` | Cause categories and programme categories (two tabs) | Soft delete (deactivate); never deleted |
| `/Admin/DonationSettings` | Preset amount buttons and minimum and maximum donation amount | Single `DonationSetting` record (Section 28) |
| `/Admin/Programs` | Programme CRUD | Soft delete |
| `/Admin/Partners` | Corporate partner CRUD | Permanent delete allowed (POST + anti-forgery) |
| `/Admin/Gallery` | Gallery upload/edit/remove | Permanent delete allowed; safe file removal |
| `/Admin/Queries` | View Contact Us queries, reply, change status | Reply sent through `IEmailService` |
| `/Admin/Users` | View registered users | Read-only; never show passwords or tokens |
| `/Admin/Donations` | View donation records and totals | Read-only; no raw card/CVV/bank data exists to show |
| `/Admin/Content` | Edit About Us sections and other public content | Uses `ContentPage` |
| `/Admin/Faqs` | Manage FAQ categories and FAQs (order, publish, Common Questions flag) | `FaqCategory` and `Faq` (Section 28); permanent delete allowed |
| `/Admin/Testimonials` | Manage testimonials | Permanent delete allowed |
| `/Admin/Newsletter` | View newsletter subscribers; deactivate or reactivate | Never deleted |
| `/Admin/ContactDetails` | Edit address, email, phone, office hours | Single `SiteContact` record |
| `/Admin/Team` | Manage team members | Permanent delete allowed |
| `/Admin/Positions` | Manage open positions | Permanent delete allowed |
| `/Admin/Milestones` | Manage achievement milestones | Permanent delete allowed |
| `/Admin/ProgramInterests` | Review programme-interest submissions | Interest is not approval or guaranteed participation |
| `/Admin/Invitations` | View invitation activity | Only if invitation tracking is implemented |

`/Admin/Testimonials` is not included until the Testimonial entity and its data source are approved. Each new Admin module still needs its own approved task before coding.

Admin controllers require:
```csharp
[Area("Admin")]
[Authorize(Roles = "Admin")]
```

Area routing must be mapped before default MVC routing.

## 10. Services
Use simple service interfaces/implementations with DI. Important service boundaries:
- `IEmailService` / `EmailService`
- `IFileService` / `FileService`
- `IDonationService` / `DonationService`
- `INgoService` / `NgoService`
- `IProgramService` / `ProgramService`
- `IContactQueryService` / `ContactQueryService`
- `IProgramInterestService` / `ProgramInterestService`
- `IFriendInvitationService` / `FriendInvitationService`
- `IFaqService` / `FaqService`
- `ICauseService` / `CauseService`
- `IPartnerService` / `PartnerService`
- `IContentService` / `ContentService`
- `IGalleryService` / `GalleryService`
- `IProfileService` / `ProfileService`
- `INewsletterService` / `NewsletterService`

Controllers must not perform SMTP, filesystem, complex payment, invitation, or programme-interest business logic directly.

## 11. Email and Invitations
Mail composition uses `MimeKit`; SMTP sending uses `MailKit.Net.Smtp.SmtpClient`. SMTP code lives only in `EmailService`.

Invitation flow:
```text
Authenticated User → InvitationController → IFriendInvitationService
→ IEmailService → SMTP
```

The invitation service validates recipient email, applies approved anti-spam rules, optionally records tracking activity, and sends safe public Give-AID/register links. Bulk campaigns and referral-reward systems are excluded.

## 12. Program Interest
Programme interest flow:
```text
Authenticated User → ProgramController → IProgramInterestService
→ AppDbContext → SQL Server
```

The service validates program existence, active/upcoming status, and duplicate interest for the same user/program. Admin users review submissions. Interest is not approval or automatic participation.

## 13. Files and Images
Files are stored in `wwwroot/uploads/` and the database stores relative paths such as `/uploads/gallery/file.jpg`.

Only Admin uploads management images. `FileService` validates size/type/extension, creates safe unique names, and never stores blobs/absolute paths in the initial project.

## 14. Dummy Donations
```text
Authenticated User → DonateController → IDonationService → AppDbContext
```

The service validates active Cause, amount, authenticated user ownership, and creates dummy transaction reference/status. Never store raw card/CVV/bank information. Historical donations must remain meaningful if related entities become inactive.

## 15. Validation and Anti-Forgery
Use Data Annotations + `ModelState` and dedicated ViewModels. All state-changing forms require anti-forgery protection. Recommended global setup:
```csharp
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
});
```

GET actions must not change state.

## 16. UI
Use Bootstrap layout/components and custom CSS. Do not use Bootstrap preset theme colors as the main design; validation/error styles such as `text-danger`/`is-invalid` are allowed. Final visual decisions belong in `docs/DESIGN.md`.

## 17. Logging, Secrets, and Errors
Use built-in `ILogger<T>`. Do not log secrets, passwords, tokens, raw payment data, or full connection strings. Use User Secrets in development and environment/secret configuration in production. Production must use safe error handling without stack traces to users.

## 18. Manual Testing
Initial testing is manual browser testing: build, happy path, invalid input, guest/auth/admin authorization, mobile/desktop layout, and feature-specific verification.

## 19. Agent Workflow
Before coding: read RULES, PRD, ARCHITECTURE, TASKS, MEMORY, and DESIGN for UI changes. **First inspect the current state of the project** (installed packages, `Program.cs`, `AppDbContext`, the Migrations folder, configuration and User Secrets) and report what already exists; never recreate what is already there. Then inspect the source files you will touch, make minimal approved changes, build, manually verify, then update TASKS and MEMORY.

## 20. Prohibited Changes
Without approval, do not add APIs, JWT, SPA frameworks, repositories/UoW, FluentValidation, Serilog, real payments, Facebook flow, NGO dashboards, multi-tenancy, image blobs, cloud storage, automated tests, or unapproved NuGet packages. The entities, fields, routes, limits, and features in Sections 21 to 30 are approved and are not covered by this restriction.

## 21. Home Page Data Contract (Approved)
This is the data contract for the Home ViewModel. Entities and fields are defined in Section 28.

| Section | Required data |
|---|---|
| Featured Causes | ID, title, category, short description, image/alt, raised, goal, percentage, details/donation destinations |
| Partner NGOs | ID, name, location, description, cover/logo, registration presence, categories, raised total, active cause/programme counts |
| Programmes | ID, name, category, date/status, image/alt, details destination |
| Testimonials | ID, quote, author, role/organization, avatar/alt |

## 22. Home Section Queries and Implementation Approach

### 22.1 Cause Selection and Calculation
- Include only active causes that belong to active NGOs.
- Select featured causes first, then fill remaining slots with the latest eligible causes (until the `IsFeatured` field is approved, use latest eligible causes only).
- Prevent duplicate causes in the selection.
- Handle a zero goal safely (no division by zero).
- Percentage is rounded and clamped to 0 to 100.

### 22.2 NGO Queries and Administration
- Reuse the existing Admin CRUD for NGOs.
- Raised totals come from successful donations; null totals are treated as zero.
- Active cause and programme counts include only active records.
- Category chips are the distinct categories of the NGO's active causes.

### 22.3 Programme Filtering (approved)
Category filtering applies to the complete eligible catalogue (active programmes of active NGOs) first; the Home section then takes the first eight (upcoming first by soonest start, then completed by newest). The Programmes listing page paginates the filtered results (8 per page).

### 22.4 Testimonial Data and Carousel
- Testimonials come from the Admin-entered `Testimonial` records: active only, ordered by `DisplayOrder`, at most six on Home.
- The carousel uses CSS scroll-snap and minimal JavaScript, with no autoplay or looping.
- Previous/Next move one card stride; buttons reflect start and end states.

### 22.5 Assets and Security
- Owner-supplied static section images live under `wwwroot/images/`; Admin-managed uploads follow Section 13 (`wwwroot/uploads/...`). Exact subdirectories are confirmed in the relevant task.
- The database stores only approved relative asset references.
- Upload safety follows RULES Section 14.
- Any login return destination (for example, from a Donate button for guests) must be a local, safe URL.

## 23. Reusable UI Components
| Component | Use |
|---|---|
| NGO Card | Home Partner NGOs + NGO listing |
| Cause Card | Home Featured Causes; listing reuse only when approved |
| Programme Tile | Home Programmes; listing reuse only when approved |
| Testimonial Card | Home testimonial carousel |
| Query Form | Help Centre page and Contact Us page (one shared partial) |

Exact color values, heading copy, visual padding, and detailed hover styling are defined in `docs/DESIGN.md`, not here.

## 24. Help Centre and Raise a Query

### 24.1 Flow
```text
Guest/User → HelpController (GET /Help[?q=term]) → IFaqService → AppDbContext
           → HelpCentreViewModel → Views/Help/Index

Guest/User → ContactController (POST) → IContactQueryService → AppDbContext
           → redirect to /Help#raise-query with a success message

Admin → /Admin/Queries → IContactQueryService → IEmailService (reply)
```
Route names are confirmed against implemented routes before coding.

### 24.2 Help Centre ViewModel (approved contract)
| Part | Data |
|---|---|
| Category cards | Three FAQ categories plus the Raise a Query entry (title, short text, anchor) |
| Common Questions | ID, question, answer snippet, anchor to the full FAQ (published and flagged common, ordered, maximum three) |
| FAQ groups | Category (ID, name, order) and its published FAQs (ID, question, plain-text answer, order) |
| Search | Term, result count, results (ID, question, snippet, anchor) |
| Query form | Name, Email, Subject, Message (prefilled for signed-in users), validation state, success message |

Entities used are defined in Section 28.

### 24.3 FAQ module (approved)
- Entities `FaqCategory` and `Faq` are defined in Section 28 (question, plain-text answer, display order, published flag, and the Common Questions flag).
- Admin CRUD lives at `/Admin/Faqs`; FAQs and empty FAQ categories may be permanently deleted (RULES Section 7).
- Public queries return published records only.

### 24.4 Search
- Server-side `GET /Help?q=term`; no API controller and no JavaScript dependency.
- Trim the term, require 2 to 100 characters, search published FAQ question and answer text case-insensitively, return at most 20 results.
- Always HTML-encode the echoed term; with no results show an empty state that links to the Raise a Query form.

### 24.5 Raise a Query
- POST handled by `ContactController` using a `ContactQueryViewModel` (Name, Email, Subject, Message) and `IContactQueryService`; global anti-forgery applies.
- Indicative limits: Name 1 to 100, Email valid and at most 254, Subject 1 to 150, Message 10 to 2000 characters; values are trimmed and validated on the server.
- Spam protection: a hidden honeypot field, at most 5 queries per hour per IP address, and at most 3 queries per day per email address (Section 29).
- On success: save a `ContactQuery` with status New, a UTC timestamp, and the user ID when signed in; redirect (post/redirect/get) to `/Help#raise-query` with a success message stating the 24-hour reply. On validation errors, re-render the form with entered values and an error summary.
- Signed-in prefill uses the Identity user (full name and email).
- Reply: the Admin replies from `/Admin/Queries`; the reply email goes through `IEmailService`; the status changes to Replied.
- 24-hour target: stored in one non-secret configuration value (`Support:ReplyTargetHours`, default 24, Section 29) used by the page text and the Admin overdue indicator (New queries older than the target). The target is counted continuously from submission, every day.
- An acknowledgment email is sent to the submitter through `IEmailService` (a failure is logged safely and does not block the submission). Never log message bodies.

### 24.6 Contact Us page
- `ContactController` serves the Contact Us page (GET) and receives posts from both forms on it and from the Help Centre (POST), all through `IContactQueryService`.
- Each form carries a hidden form identifier restricted to a fixed whitelist (for example contact, cta, help). The redirect after a successful post uses it to return to the matching anchor, and only that form shows the success message. Never redirect to a client-supplied URL.
- Contact details (address, email, phone, office hours) come from the Admin-editable contact content (`ContentPage`) and are shared with the navbar and footer through the ViewModel; views do not hardcode them.
- The message form's Subject may be a select with fixed options; the chosen text is stored in the existing Subject value. A Phone value is not stored unless the `ContactQuery` entity change is approved.
- Field ids and honeypot names are unique per form on the page.

## 25. Account Pages (Login, Register, Password Reset, Google)

### 25.1 Controller and routes
`AccountController` (MVC, no Razor Pages account flow) provides: Login (GET, POST), Register (GET, POST), ForgotPassword (GET, POST), ResetPassword (GET, POST), ExternalLogin (POST), ExternalLoginCallback (GET), CompleteProfile (GET, POST), and Logout (POST). Final route names are confirmed against the implementation.

### 25.2 ViewModels (`ViewModels/Account/`)
`LoginViewModel`, `RegisterViewModel` (Full Name, Email, Password, Confirm Password), `ForgotPasswordViewModel`, `ResetPasswordViewModel`, and `CompleteProfileViewModel` (Phone Number, Address, Date of Birth, Profession). Required and optional rules are set in the registration task (PRD Section 8.1). Public forms never bind entities directly.

### 25.3 Registration
`UserManager<ApplicationUser>.CreateAsync` creates the user, adds the `User` role, signs the user in through `SignInManager`, and sends the welcome email through `IEmailService`; an email failure is logged safely and does not block registration. Because the profile is empty, the user is redirected to Complete Profile; afterwards the redirect uses a return URL only if `Url.IsLocalUrl` is true, otherwise Home. The same check (profile incomplete after a successful login, local or Google) sends any user to Complete Profile once.

### 25.4 Login
Password sign-in with lockout on failure enabled; failures show one generic message. Lockout: 5 failed attempts lock the account for 5 minutes. Password policy: at least 8 characters with an uppercase letter, a lowercase letter, and a number (no symbol required). Return URLs must be local.

### 25.5 Password reset
- Forgot Password generates a reset token with the default Identity token provider (the token lifetime is 5 minutes, configured once through `DataProtectionTokenProviderOptions.TokenLifespan`), encodes it for URLs, and emails the link through `IEmailService`.
- The link is built from a configured public base URL (not the request Host header).
- The response is identical whether or not the email belongs to an account; apply a per-IP and per-email request limit.
- Reset Password validates the token and sets the new password with `UserManager`; Identity's security stamp invalidates old sessions and tokens. On success redirect to Login with a success message.
- Never log tokens, links, or passwords.

### 25.6 Google sign-in
- `ExternalLogin` is a POST with anti-forgery that issues the Google challenge with a safe local return URL.
- Callback: existing external login signs in; otherwise, if Google confirms the email and a local account with that email exists, link it; otherwise create a new user with the `User` role. A Google user whose profile is incomplete is sent to Complete Profile. External login never assigns roles.
- Client ID and secret live in User Secrets or environment configuration. If they are missing, the Google button and divider are not rendered.

### 25.7 Cross-cutting
All state-changing posts use anti-forgery; input is validated server-side; no raw errors are shown to users; passwords, tokens, and reset links are never logged.

## 26. User Account Area (My Account)

### 26.1 Controller and routes
`MyAccountController` (all actions `[Authorize]`): `/My/Profile` (GET, POST edit), `/My/Password` (GET, POST; local accounts only), `/My/Donations` and `/My/Donations/{id}` (receipt), `/My/Programs`, `/My/Queries` and `/My/Queries/{id}`. Invite Friends stays in `InvitationController`. Final route names are confirmed against the implementation.

### 26.2 Rules
- Every query filters by the current user's ID; foreign IDs return 404 (RULES Section 9.2).
- Lists are paged (10 per page) with server-side filters passed in the query string.
- ViewModels: `MyProfileViewModel`, `EditProfileViewModel`, `ChangePasswordViewModel`, `MyDonationsViewModel` (summary plus page), `DonationReceiptViewModel`, `MyProgramsViewModel`, `MyQueriesViewModel`, `QueryThreadViewModel`.
- Services: `IProfileService` (read, update, completeness), `IDonationService` (history, receipt), `IProgramInterestService` (own list; withdraw if approved), `IContactQueryService` (own list and thread). Email is read-only on the profile; passwords change through `UserManager.ChangePasswordAsync`; accounts without a local password hide the change-password page.

### 26.3 Data changes (approved)
- `ContactQuery`: nullable `UserId`, optional phone, status values, a single reply (text, timestamp, replying admin) so My Queries and the Admin reply workflow work.
- `ProgramInterest`: a status (Active or Withdrawn) with a withdrawn timestamp.
- Profile fields on `ApplicationUser` stay nullable (collected after registration).

## 27. Public Listing, Detail, and Donation Page Logic

All listings are GET requests with filter and sort values in the query string, server-side filtering and paging, active records only, and ViewModels (no entities in views).

| Page | Parameters and rules |
|---|---|
| NGO listing | `q`, `category`, `city`, `sort` (name, newest, raised), `page`; 12 per page; raised = sum of successful donations to the NGO's active causes |
| NGO details | Aggregates (raised, active causes, programmes, photos); inactive or missing NGO returns 404 |
| Programmes listing | `status` (upcoming default, completed, all), `category`, `ngo`, `q`, `sort` (soonest, newest), `page`; 8 per page; "upcoming" means the start date is today or later in the site's local date; counts per area |
| Programme details | Interest card state computed on the server (guest, eligible, already sent, ended); `ShowInterest` is a POST that validates existence, active and upcoming status, and duplicates |
| Causes listing | `category`, `ngo`, `q`, `sort` (closest to goal, newest, raised, target), `page`; 9 per page; progress rounded and clamped 0 to 100 |
| Cause details | Cause, NGO, progress, related causes; preset amounts from the Donation settings |
| Donation page | `[Authorize]`; amount validated against the Donation settings; card number (Luhn and length), expiry (future month), CVV (3 or 4 digits), and name validated on the server and then discarded (never stored or logged); `DonationService` creates the dummy reference and status; the result page is reached with post/redirect/get and is owned by the user; a confirmation email goes through `IEmailService` on success; an anonymous flag is stored only if approved |
| About sub-pages | `AboutController` renders `ContentPage` content; structured items (team, positions, milestones) need approved models |
| Our Partners | `PartnerController` lists active partners; filter by type; website URLs are validated when saved |
| Gallery | `GalleryController`: carousel items (flagged, up to six), paged card list (9 per page), and detail by ID with previous and next story and more from the same NGO |
| Newsletter | `NewsletterController`: `Subscribe` (POST, anti-forgery, honeypot, limit) and `Unsubscribe` (GET with token, shows the confirmation page); the welcome email goes through `IEmailService` and uses `App:PublicBaseUrl` |
| System pages | `UseExceptionHandler` and `UseStatusCodePagesWithReExecute` in production; no stack traces or internal details are shown |

## 28. Approved Data Model

Naming note: the programme entity class is `NgoProgram` (not `Program`) so it does not clash with the application's `Program` class. Related names keep the word Program (`ProgramCategory`, `ProgramInterest`, `ProgramService`, `ProgramController`), and foreign keys stay `ProgramId`.

All entities use an integer identity key `Id`. Timestamps are `DateTimeOffset` in UTC; dates without a time use `DateOnly`; money uses `decimal(18,2)`; text is plain text (no HTML). Foreign keys use restricted delete (no cascade deletes); soft-deleted records are filtered out of public queries. Maximum lengths below are the column lengths and the validation limits.

### 28.1 Identity and people
| Entity | Fields |
|---|---|
| `ApplicationUser` (extends `IdentityUser`) | FullName (100, required), PhoneNumber (Identity field, max 20), Address (250, null), DateOfBirth (`DateOnly`, null), Profession (100, null), ProfileCompletedAtUtc (null), CreatedAtUtc |

### 28.2 Organizations, causes, donations
| Entity | Fields |
|---|---|
| `NGO` | Name (150), Description (4000), LogoPath (260, null), CoverImagePath (260, null), ContactEmail (254), ContactPhone (20), Address (250), City (100), Province (100), RegistrationNumber (60, null), WebsiteUrl (260, null; http or https only), IsActive, CreatedAtUtc |
| `CauseCategory` | Name (80, unique), IconKey (40), DisplayOrder, IsActive |
| `Cause` | NgoId, CauseCategoryId, Name (150), Description (4000), HowItHelps (2000, null; one point per line), TargetAmount, ImagePath (260, null), IsFeatured, IsActive, CreatedAtUtc. The raised amount is computed (sum of Success donations), not stored |
| `Donation` | UserId, CauseId, Amount, PaymentMethod (Credit or Debit), TransactionReference (40, unique), Status (Success, Pending, Failed), IsAnonymous, CreatedAtUtc. No card data is stored |
| `DonationSetting` (single record) | MinAmount, MaxAmount, PresetAmounts (comma-separated positive amounts, validated), UpdatedAtUtc. Seed defaults: 100, 500000, "500,1000,2500,5000" |

### 28.3 Programmes and participation
| Entity | Fields |
|---|---|
| `ProgramCategory` | Name (80, unique), DisplayOrder, IsActive (seed: Education, Health Care, Specially Challenged Children, Welfare, Fundraising Events, Other) |
| `NgoProgram` | NgoId, ProgramCategoryId, Name (150), Overview (4000), Goals (2000; one per line), WhoItHelps (1000), Activities (2000; one per line), StartDate, EndDate (null), Location (200), ImagePath (260, null), IsActive, CreatedAtUtc |
| `ProgramInterest` | UserId, ProgramId, Status (Active or Withdrawn), CreatedAtUtc, WithdrawnAtUtc (null). Unique index on (UserId, ProgramId); showing interest again after withdrawing sets the status back to Active |
| `FriendInvitation` | SenderUserId, RecipientEmail (254), Message (300, null), Status (Sent or Failed), CreatedAtUtc |

### 28.4 Content and support
| Entity | Fields |
|---|---|
| `Partner` | Name (150), LogoPath (260), WebsiteUrl (260, null), Description (500), PartnershipType (60), IsActive, CreatedAtUtc |
| `GalleryItem` | Title (150), ShortDescription (200), DetailedDescription (4000), NgoId, ProgramId (null), EventDate (`DateOnly`; shown as month and year), Location (200), ImagePath (260), ShowInCarousel, CreatedAtUtc |
| `ContentPage` | Slug (60, unique; for example what-we-do, our-mission, our-supporters, read-about-us), Title (150), Summary (300), Body (8000), UpdatedAtUtc |
| `SiteContact` (single record) | Address (250), Email (254), Phone (30), OfficeHours (120), UpdatedAtUtc |
| `TeamMember` | Name (100), Role (100), Bio (300), PhotoPath (260, null), GroupName (60), DisplayOrder, IsActive |
| `JobPosition` | Title (120), EmploymentType (40), Location (100), Summary (500), DisplayOrder, IsActive |
| `Milestone` | Year, Title (120), Description (300), DisplayOrder, IsActive |
| `Testimonial` | AuthorName (100), RoleOrOrganization (120), Quote (240), AvatarPath (260, null), DisplayOrder, IsActive, CreatedAtUtc |
| `FaqCategory` | Name (100), DisplayOrder, IsPublished |
| `Faq` | FaqCategoryId, Question (200), Answer (2000), DisplayOrder, IsPublished, IsCommon |
| `ContactQuery` | UserId (null), Name (100), Email (254), Phone (20, null), Subject (150), Message (2000), Status (New, Replied, Closed), ReplyText (4000, null), RepliedAtUtc (null), RepliedByUserId (null), CreatedAtUtc |
| `NewsletterSubscriber` | Email (254, unique, stored lowercase), IsActive, SubscribedAtUtc, UnsubscribedAtUtc (null), UnsubscribeToken (random, unique) |

### 28.5 Relationships and indexes
- NGO 1:N Cause, NgoProgram, GalleryItem; CauseCategory 1:N Cause; ProgramCategory 1:N NgoProgram; Cause 1:N Donation; ApplicationUser 1:N Donation, ProgramInterest, FriendInvitation, ContactQuery; NgoProgram 1:N ProgramInterest and optional GalleryItem; FaqCategory 1:N Faq.
- Unique indexes: `ProgramInterest(UserId, ProgramId)`, `Donation.TransactionReference`, `NewsletterSubscriber.Email`, `NewsletterSubscriber.UnsubscribeToken`, `CauseCategory.Name`, `ProgramCategory.Name`, `ContentPage.Slug`.
- Add indexes for common filters: `Cause(IsActive, CauseCategoryId)`, `NgoProgram(IsActive, StartDate)`, `Donation(UserId, CreatedAtUtc)`, `ContactQuery(Status, CreatedAtUtc)`.
- Money is never `float` or `double`. Uploaded file paths are relative paths only.
- Seed data (Development only): roles, the Admin account, categories, the sample NGOs, causes, programmes, partners, gallery items, FAQs, and settings from the project sample data. Production seeds only roles, the Admin account, the categories, and the single `DonationSetting` and `SiteContact` records.

## 29. Limits, Rates, and Configuration

| Area | Value |
|---|---|
| Image uploads | JPG, JPEG, PNG, WebP; maximum 2 MB; content signature checked; SVG not allowed |
| Query form | 5 per hour per IP address; 3 per day per email address; honeypot field |
| Newsletter signup | 5 attempts per hour per IP address; honeypot field |
| Password reset requests | 3 per hour per email address; 10 per hour per IP address; link valid 5 minutes |
| Friend invitations | 5 per user per 24 hours; the same recipient once every 7 days |
| Sign-in lockout | 5 failed attempts, 5 minutes |
| Password policy | At least 8 characters; uppercase, lowercase, and a digit required; symbol not required |
| Search terms | 2 to 100 characters |
| Page sizes | NGOs 12; Programmes 8; Causes 9; Gallery cards 9; My Donations, My Queries, My Programs, and invitations 10; Admin lists 15 |
| Demo payment results | Luhn-invalid numbers are rejected; 4000 0000 0000 0002 gives Failed; 4000 0000 0000 0010 gives Pending; any other valid number gives Success |
| Time | Stored in UTC; displayed and compared (for "upcoming") in Pakistan time (UTC+5, no daylight saving) |
| Currency format | "Rs. 1,250,000" |

Non-secret configuration keys (in `appsettings`): `Support:ReplyTargetHours` (24), `App:PublicBaseUrl` (used to build reset, unsubscribe, and invitation links), the Identity password and lockout options above, the email sender name, and the SMTP host and port (initial provider: Gmail, host `smtp.gmail.com`, port 587 with STARTTLS). Secrets (the Gmail account name and its app password, the OAuth client secret, the seed Admin password) stay in User Secrets or environment configuration.

## 30. Security Baseline

- **Cookies:** HttpOnly, Secure (in production), SameSite=Lax; sliding expiry for sessions; no "Keep me signed in" option.
- **Transport:** HTTPS redirection and HSTS in production.
- **Response headers:** `X-Content-Type-Options: nosniff`, `X-Frame-Options: DENY`, `Referrer-Policy: strict-origin-when-cross-origin`, a restrictive `Permissions-Policy`, and a Content Security Policy that allows only the site's own scripts, styles, fonts, and images (plus `data:` images and the Google sign-in redirect). Avoid inline scripts.
- **Content rendering:** all user and Admin text is plain text and HTML-encoded (never `Html.Raw`); line breaks are shown with CSS (`white-space: pre-line`).
- **External URLs:** saved only if absolute `http` or `https`; rendered with `rel="noopener noreferrer"`.
- **Open redirects:** every return URL must pass `Url.IsLocalUrl`; form identifiers used for redirects come from a fixed whitelist.
- **Account safety:** generic login and reset responses (no account enumeration); reset, unsubscribe, and invitation links use `App:PublicBaseUrl`, not the request Host header; tokens and links are never logged.
- **Logging:** use `ILogger<T>` with safe context only; never log passwords, tokens, card data, message bodies, or full email addresses (mask them).
- **Authorization:** `[Authorize]` on My Account and donation actions; `[Authorize(Roles = "Admin")]` on the Admin area; ownership checks on every user-scoped query (RULES Section 9.2).
