# Give-AID Project Rules

## 1. Purpose
These rules are mandatory for all developers and coding agents. PRD defines product requirements; ARCHITECTURE defines technical structure; TASKS and MEMORY define current work/state.

### 1.1 Source of Truth
- Visual source of truth: `DESIGN.md`.
- Business requirements: `PRD.md`.
- Data flow and query contracts: `ARCHITECTURE.md`.
- The latest explicit owner instruction overrides older examples.
- The standalone Statistics section is removed; NGO-card figures are unaffected.
- All decisions that were open before 8 October 2026 are approved and recorded in the PRD, ARCHITECTURE, and DESIGN. Anything not written there is not approved and must not be invented; record a question in `TASKS.md` instead.

## 2. Required Reading and Workflow
Before any change read, in order: `RULES.md`, `PRD.md`, `ARCHITECTURE.md`, `TASKS.md`, `MEMORY.md`, and `DESIGN.md` for UI work. **First inspect the current state of the project** (installed packages, `Program.cs`, `AppDbContext`, existing migrations, configuration and User Secrets) and report what already exists before changing anything; never recreate existing work. Then inspect the relevant code. Implement only approved task scope. Build, manually verify, then update TASKS/MEMORY.

## 3. Identity
- Product name: Give-AID.
- Folder: `E-project`.
- C# root namespace: `E_project`.
- Framework: .NET 10 ASP.NET Core MVC with Razor Views.
- Database: `GiveAID` on `localhost\SQLEXPRESS` for local development.

## 4. C# Rules
- Use file-scoped namespaces.
- Nullable reference types stay enabled.
- Classes/methods/properties: PascalCase; private fields: `_camelCase`; local variables: camelCase.
- Async methods end in `Async`; use async database/mail calls; never use `.Result` or `.Wait()` in web request code.
- Use clear names and comments only for non-obvious intent.
- The programme entity class is named `NgoProgram` so it never clashes with the application's `Program` class; related names keep the word Program (`ProgramCategory`, `ProgramInterest`, `ProgramService`, `ProgramController`).
- Do not swallow exceptions; log safe information with `ILogger<T>`.

## 5. MVC Rules
- Use Controllers → Services → AppDbContext → SQL Server.
- Controllers: requests, auth, ModelState, services, ViewModels, Views/redirects.
- Views: rendering only; never database/business logic.
- Use dedicated ViewModels for public forms; do not bind public posts directly to entity models.
- No Web API controllers, SPA frameworks, JWT, Razor Pages account flow, raw SQL, or repository/UoW pattern without approval.

## 6. EF Core Rules
- Code First migrations only.
- Use `AppDbContext : IdentityDbContext<ApplicationUser>`.
- Use meaningful `dotnet ef migrations add ...` names and review migrations.
- Do not use `EnsureCreated()`, delete migrations (except as allowed in Section 6.1), drop DB, or manually create application tables without approval.
- Use async EF calls, avoid N+1, use projection/Include appropriately.
- Store time in UTC; prefer `DateTimeOffset.UtcNow`; use `decimal` for money.

### 6.1 Team Migration Rules
Two developers work in parallel, so migrations need coordination:
- Run `git pull` (merge latest `main`) before `dotnet ef migrations add`.
- One focused migration per feature PR; do not bundle unrelated schema changes.
- Merge migration PRs promptly and one at a time; announce schema changes to the other developer.
- Never edit or delete a migration that is already merged to `main`.
- If two unmerged migrations conflict, the later PR removes only its own unmerged migration with `dotnet ef migrations remove`, merges the updated `main`, and recreates the migration on top of it. This is the only approved case of removing a migration.
- Never hand-merge `AppDbContextModelSnapshot.cs`; regenerate it by re-creating the migration.
- After merging, verify that the build succeeds and `dotnet ef database update` works on the current database.

## 7. Deletion Rules
Mixed deletion policy:
- NGOs, Causes, and Programs use soft delete/deactivation (`IsActive = false` or approved equivalent).
- Gallery items and Partners may be permanently deleted by Admin through POST + anti-forgery protection.
- FAQs, Testimonials, Team members, Job positions, and Milestones may also be permanently deleted by Admin (POST + anti-forgery). An FAQ category can be deleted only when it has no FAQs; otherwise unpublish it.
- Cause categories, Programme categories, and Newsletter subscribers are never deleted; deactivate them. Donations, queries, and programme interests are never deleted by users or Admin.
- Never break donation history or cascade-delete donation records.
- Inactive/soft-deleted records must not be public.

## 8. Authentication and Registration
- Use ASP.NET Core Identity only for local accounts/passwords.
- Password reset uses Identity tokens and `IEmailService`; responses never reveal whether an email is registered; reset links are built from the configured public base URL, not the request Host header, and stay valid for 5 minutes; tokens and links are never logged.
- External (Google) login never assigns roles; new Google users receive the `User` role, and an existing local account is linked only when the provider confirms the email.
- Never manually hash/store/compare passwords.
- Local registration collects account information only:
```text
Full Name
Email Address
Password
Confirm Password
```
- Personal and professional profile details (Phone Number, Address, Date of Birth, Profession) are collected on a Complete Profile page right after the user's first login; their required/optional policy is set in that task.
- Full Name, Email, Password, Confirm Password must be server-side validated.
- Google is the only active external login provider initially.
- Facebook flow/button/configuration is prohibited initially.
- Logout is POST + anti-forgery.
- Use only local/safe return URLs.

## 9. Authorization
- Roles: `Admin`, `User`.
- `[Authorize]` for authenticated features.
- `[Authorize(Roles = "Admin")]` for Admin Area/controllers/actions.
- Guests can browse public content and submit Contact Us queries.
- Guests cannot donate.
- Users view only their own private donation records.
- Never rely on hidden links/buttons for security.

### 9.1 Contact and Help Centre Queries
- Guests and signed-in users may submit queries; submission is POST + anti-forgery with a dedicated ViewModel.
- Validate server-side (required fields, email format, length limits) and apply spam protection (honeypot and a submission limit).
- Never render submitted text as raw HTML; never log message bodies.
- Only Admin can read all queries and reply; users never see other users' queries.
- The 24-hour reply target shown to users is an owner-approved statement; keep it in one place so the text and any overdue indicator stay consistent.
- FAQ answers are plain text unless rich text is separately approved and sanitized.

### 9.2 My Account Area and Ownership
- Every My Account action requires `[Authorize]`.
- Each query for donations, programme interests, queries, invitations, and profile data filters by the current user's ID; an ID taken from the URL is never trusted on its own. A record that belongs to someone else behaves like a missing record (404).
- Admin lists of users, donations, and queries never expose passwords, tokens, or raw payment data.
- External URLs saved by the Admin (for example partner websites) must be absolute `http` or `https` links and are rendered with `rel="noopener noreferrer"`.

## 10. Security
- No secrets in code/docs/logs/screenshots/Git.
- Development secrets use .NET User Secrets; production uses environment/secret storage.
- All state-changing forms use anti-forgery protection; GET never changes state.
- Server-side validate all input.
- Do not expose raw errors/stack traces in production.
- Apply the security baseline in `ARCHITECTURE.md` Section 30 (cookie flags, HTTPS and HSTS, security headers, plain-text content rendering).
- Never store/log card numbers, CVV, bank data, passwords, OAuth secrets, SMTP credentials, tokens, or connection strings.

## 11. Email Rules
- All email goes through `IEmailService` / `EmailService`.
- Use MimeKit for messages and `MailKit.Net.Smtp.SmtpClient` for sending.
- Do not use `System.Net.Mail.SmtpClient`.
- Controllers never contain SMTP logic.
- SMTP config is external and never committed.
- The initial provider is Gmail SMTP (host `smtp.gmail.com`, port 587, STARTTLS) using an app password; the account name and app password are secrets (User Secrets or environment configuration), while host and port are normal configuration.

## 12. Friend Invitation Rules
Authenticated users can send individual Give-AID invitation emails.
- Require `[Authorize]`.
- Use a dedicated invitation ViewModel with recipient email and only approved message fields.
- Validate recipient email server-side.
- Use `IFriendInvitationService` → `IEmailService`; no SMTP in controller.
- Use POST + anti-forgery.
- Include only safe public Give-AID/register links.
- No bulk campaigns, referral rewards, or referral points.
- Limits: 5 invitations per user per 24 hours; the same recipient at most once every 7 days.
- The optional personal message is plain text, up to 300 characters, and is HTML-encoded in the email.
- Record each invitation (sender, recipient, date, status Sent or Failed).

## 13. Programme Interest Rules
Authenticated users can submit interest for eligible upcoming programmes.
- Require `[Authorize]`.
- Program must exist, be active, and upcoming.
- Prevent duplicate active interest by same user/program.
- Use `IProgramInterestService` / `ProgramInterestService`.
- Admin can review interest submissions.
- Interest is not automatic approval/registration/guaranteed participation.

## 14. File Upload Rules
- Store files under `wwwroot/uploads/...`; DB stores relative paths only.
- Only Admin manages content uploads.
- Use `IFileService` / `FileService`.
- Validate allowed type, extension, MIME/content, and maximum size.
- Generate safe unique names; never trust original file names.
- No executables, blobs in SQL Server, or absolute paths.
- Safely delete local files when allowed permanent Gallery/Partner delete happens.
- Allowed image types: JPG, JPEG, PNG, and WebP. SVG is not allowed. Maximum size is 2 MB per image. Check the real file content (signature) as well as the extension and MIME type.
- Upload folders: `wwwroot/uploads/ngos/`, `programs/`, `gallery/`, `partners/`, `testimonials/`, `team/`.

## 15. Dummy Donation Rules
- Only authenticated users donate.
- Use `DonateController` + `IDonationService`/`DonationService`.
- Validate active cause, user ownership, and amount.
- Service creates dummy transaction reference/status.
- Never trust client payment status.
- Never persist any raw card/CVV/bank data.
- Users see only own donation history.

## 16. UI Rules
- Bootstrap + custom CSS.
- Bootstrap for layout/responsive structure/forms/tables/modal behavior.
- Custom CSS for branding, colors, buttons, cards, typography, spacing, and page design.
- Do not use Bootstrap theme color classes as main theme (`btn-primary`, `bg-primary`, etc.). `text-danger`, `is-invalid`, and error feedback are allowed.
- Follow DESIGN.md when finalized.
- Use semantic HTML, labels, alt text, keyboard access, readable contrast, focus states, and responsive layouts.
- Reuse layouts/partials; do not copy navbar/footer repeatedly.

### 16.1 Design Implementation Constraints
- Use only approved tokens from `DESIGN.md`; no arbitrary colors or fonts.
- Dynamic causes, NGOs, programmes, and reviews must not be hardcoded.
- Use owner-supplied images; do not substitute stock assets without approval.
- Do not add a new package, entity, migration, route/API, or Admin workflow without approval.
- Valid links/buttons, visible focus, sufficient contrast, and reduced-motion support are mandatory.
- Testimonials must not use autoplay, looping, or card hover animation.
- Do not invent missing layouts or business decisions; follow `DESIGN.md` and record any missing detail as a question in `TASKS.md`.

## 17. Admin Area
- Admin work lives in `Areas/Admin/`.
- Admin controllers use `[Area("Admin")]` and `[Authorize(Roles = "Admin")]`.
- Delete actions are POST + anti-forgery.
- Do not expose passwords/tokens/secrets in Admin UI.

## 18. Logging and Git
- Use built-in `ILogger<T>` only; no Serilog without approval.
- Log useful safe context, never sensitive data.
- Use Git/GitHub; make focused meaningful commits.
- Do not commit `bin/`, `obj/`, `.vs/`, User Secrets, local secrets, runtime uploads, or sensitive config.
- Review staged files before commit.

### 18.1 Team Git Workflow
- `main` is protected: no direct pushes; all changes enter through a Pull Request (PR).
- One branch per feature or task, named `feature/<area>-<short-name>` (for example `feature/admin-ngo-crud`), `fix/<short-name>`, or `docs/<short-name>`.
- Merge the latest `main` into your branch before opening a PR and again before the final push.
- Keep PRs small and focused. The PR description lists changed files, how the change was verified, and any open questions.
- The other team member reviews a PR before it is merged. Do not merge your own PR without review unless the team agrees otherwise.
- Build the shared foundation (Identity, layout, base entities, design tokens) on `main` before parallel feature work starts.
- Each task in `TASKS.md` has an Owner. Do not edit files that belong to a teammate's in-progress task without telling them.
- Shared files (`Program.cs`, `AppDbContext.cs`, `_Layout.cshtml`, `site.css`, `DESIGN.md`) are changed in small PRs that are announced and merged quickly.
- `MEMORY.md` is append-only: add dated entries under your own name; do not rewrite a teammate's entries.
- Never force-push to a shared branch; never commit directly to a teammate's branch.
- Resolve merge conflicts by understanding both changes. Never accept one side blindly.

## 19. Manual Testing
After each feature verify build, happy path, invalid input, guest/user/admin authorization, and desktop/mobile behavior. Test CRUD create/read/edit/deactivate/delete as applicable. Test auth, invitation, programme interest, and donation ownership/security where relevant.

## 20. Documentation
After verified work update TASKS and MEMORY. Update PRD only for product changes, ARCHITECTURE only for technical-structure changes, DESIGN only for final design decisions.

## 21. Prohibited Without Approval
The features, entities, fields, routes, and limits written in `PRD.md` and `ARCHITECTURE.md` Sections 24 to 30 are approved (see Section 21.1) and are not covered by this prohibition.

Do not add API controllers, JWT, SPA frameworks, repositories/UoW, FluentValidation, Serilog, real gateway, Facebook auth, NGO dashboards, multi-tenancy, image blobs/cloud storage, automated test infrastructure, or unrelated NuGet packages. Do not delete migrations (except as allowed in Section 6.1)/drop database/disable nullable/disable anti-forgery/use GET for state changes/add secrets or broad unrelated refactors.

### 21.1 Owner-Approved Additions (8 October 2026)
Approved for implementation in their tasks: newsletter signup (store addresses, welcome email, unsubscribe); Testimonials (Admin-entered); extended Gallery items and Admin-only gallery content; FAQ categories and FAQs; password reset; Complete Profile after first login; My Profile editing and password change; My Queries with Admin replies; query acknowledgment emails; withdraw programme interest; invitation tracking, personal message, and limits; Donation settings (limits and preset amounts); anonymous donations; cause and programme categories; the `IsFeatured` flag; team members, job positions, and milestones; and the Admin modules in `DESIGN.md` Section 8. All of them still follow the normal rules (migrations, validation, anti-forgery, ownership checks, and no secrets).

## 22. Definition of Done
A task is done only when approved scope is implemented, boundaries/validation/auth/anti-forgery are correct, migrations exist where required, no secrets are exposed, build succeeds, manual verification is completed, and TASKS/MEMORY are updated.

### 22.1 Reporting
- Report the files actually changed.
- Report the actual build/test result.
- State any open questions clearly.
- Do not describe ready documentation as a completed implementation.
- Items listed as "Later" in `DESIGN.md` Section 11 are outside the current scope and must not be built.

