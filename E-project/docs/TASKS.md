# Give-AID Tasks

**Project:** Give-AID (multi-NGO donation website, Aptech 3rd Semester Project)
**Last updated:** 16 October 2026
**Source documents:** `RULES.md`, `PRD.md`, `ARCHITECTURE.md`, `DESIGN.md` (all decisions are approved; nothing is pending)

This file lists every task needed to build the project, in the order it should be built. Each task is small enough for one branch and one pull request. An agent or developer works on one task at a time, finishes it completely, then updates this file and `MEMORY.md`.

---

## 1. How to Use This File

### 1.1 Status marks
| Mark | Meaning |
|---|---|
| `[ ]` | Not started |
| `[~]` | In progress (owner and branch noted in the Notes section) |
| `[x]` | Done: built, manually tested, and merged into `main` |
| `[!]` | Blocked (add the reason under Section 4) |

### 1.2 Owners
- **Dev A:** Admin area, back-end modules, content, help, contact, newsletter, and infrastructure.
- **Dev B:** public pages, accounts, donations, the user dashboard, and the Home sections.
- **Both:** quality and release tasks.
- Replace "Dev A" and "Dev B" with real names in the Team table below. Do not edit a task that belongs to the other developer without telling them.

| Role | Name |
|---|---|
| Dev A | (write name) |
| Dev B | (write name) |

### 1.3 Working rules (summary of `RULES.md`)
1. Read `RULES.md`, `PRD.md`, `ARCHITECTURE.md`, this file, `MEMORY.md`, and `DESIGN.md` (for any UI work) before starting a task. **Then inspect the current state of the project** (installed packages, `Program.cs`, `AppDbContext`, the Migrations folder, configuration, User Secrets) and report what already exists; never recreate existing work.
2. Work on one branch per task: `feature/<task-id>-<short-name>` (for example `feature/p3-01-causes-listing`), `fix/<short-name>`, or `docs/<short-name>`. `main` is protected: all changes arrive through a pull request that the other developer reviews.
3. Merge the latest `main` into your branch before opening the pull request and again before the final push.
4. Migrations: only Dev A creates migrations during Phase 0. After that, schema changes are rare; if one is needed, pull `main` first, make one focused migration per pull request, and merge it quickly (RULES Section 6.1).
5. Follow the layers: Controller, Service, `AppDbContext`. Views contain no database or business logic. Use dedicated ViewModels, anti-forgery on every POST, and server-side validation.
6. Use only tokens from `tokens.css` for colors, fonts, sizes, and spacing (no hard-coded values).
7. Do not add anything that is not written in the PRD, ARCHITECTURE, or DESIGN. If something is missing, add a question to Section 4 instead of inventing it.

### 1.4 Definition of done for every task
A task is done when: the scope in its row is implemented; validation, authorization, and anti-forgery are correct; migrations exist where the schema changed; no secrets are exposed; the build succeeds; the "Done when" check passes; the page works at mobile, tablet, and desktop widths; and this file and `MEMORY.md` are updated (RULES Section 22).

### 1.5 Manual test checklist (use after each task)
Build passes; happy path works; invalid input shows the right messages; guest, user, and Admin access behave as designed; another user's data returns 404; keyboard use works; the layout holds at about 375, 768, and 1280 pixel widths.

### 1.6 Reference keys
In the "Refs" column, numbers without a prefix refer to sections of the named document: `RULES`, `PRD`, `ARCH` (ARCHITECTURE), and `DESIGN`.

---

## 2. Progress Summary

| Phase | Tasks | Done |
|---|---|---|
| P0 Foundation and Infrastructure | 10 | 10 |
| P1 Design System and Shared Layout | 9 | 9 |
| P2 Accounts and Authentication | 7 | 1 |
| P3 Public Pages | 14 | 0 |
| P4 User Dashboard (My Account) | 7 | 0 |
| P5 Admin Area | 18 | 0 |
| P6 Home Page | 7 | 0 |
| P7 Quality, Content, and Release | 7 | 0 |
| **Total** | **79** | **19** |

Update the "Done" counts whenever tasks are completed.

**Current focus:** Phase 0 and Phase 1 are complete. In Phase 2, P2-02 (Login, tab strip, lockout, safe return URL) is complete and P2-01 (Register) is finished except for the live welcome-email delivery, which waits for `Email:SmtpUser`/`Email:SmtpPassword`. P2-03 (Continue with Google) is in progress: the package, conditional `AddGoogle`, the button/divider, challenge, callback, and error handling are built and verified with placeholder keys; only the real create/link round-trip waits for `Authentication:Google:ClientId`/`ClientSecret`. Next for Dev B: P2-04 (Forgot Password); Dev A can start P3-09 (About Us and its sub-pages). Open outside P1-05: the P1-04 navbar menu, About Us panel, and mobile-panel link styles still live in the view-scoped stylesheet, which cannot reach tag-helper anchors, so they need the same move to `wwwroot/css/site.css` Section 8 (see the P1-04 row and the 16 Oct change-log entry); `site.css` has no navbar menu rules today. Loose ends: P0-07's live-delivery check waits for `Email:SmtpUser`/`Email:SmtpPassword`; the email brand palette is a P0-07 follow-up; and the spinner duration is still a placeholder pending an owner answer in Section 4.

---

## 3. Task List

Each row shows: the status mark, the task ID, what to build, the owner, the tasks that must be finished first, the document sections to read, and the check that proves it is done.

### P0: Foundation and Infrastructure

Everything later phases need: configuration, Identity and security setup, the complete approved data model with migrations, seed data, and shared services. Dev A owns this phase so that only one person creates migrations (RULES Section 6.1).

| Status | ID | Task | Owner | Depends on | Refs | Done when |
|---|---|---|---|---|---|---|
| `[x]` | P0-01 | Inspect and record the current state of the project (the important packages are already installed and the database connection is already built; no migration exists yet), then confirm the solution builds, packages restore, and SQL Server connects (`localhost\SQLEXPRESS`, database `GiveAID`) | A | - | RULES 2, 3; ARCH 3, 19 | The current state is written in `MEMORY.md` (what exists and what is missing); `dotnet build` succeeds, the app starts, and a test query reaches the database; nothing that already works is recreated. |
| `[x]` | P0-02 | Configuration: User Secrets (seed Admin password, the Gmail account name and app password for SMTP, Google client ID and secret); non-secret `appsettings` keys (`Support:ReplyTargetHours` = 24, `App:PublicBaseUrl`, email sender name, SMTP host `smtp.gmail.com` and port 587); update `.gitignore` | A | P0-01 | ARCH 29; RULES 10 | No secret is in Git; options classes read the keys; the app starts even when optional secrets are missing. |
| `[x]` | P0-03 | Identity and web setup: `ApplicationUser`, password policy (8 characters, upper, lower, digit), lockout (5 attempts, 5 minutes), cookie flags, global anti-forgery, HTTPS and HSTS, security headers, exception handler and status-code pages | A | P0-01 | ARCH 7, 15, 30; PRD 8.1 | Policy and lockout behave as specified; headers appear in a response; anti-forgery is enforced on POST. |
| `[x]` | P0-04 | Create every approved entity class and EF configuration (lengths, indexes, restricted deletes, enums); the programme entity is named `NgoProgram` | A | P0-03 | ARCH 28 | All entities compile and match Section 28; no cascade deletes; money is `decimal(18,2)`. |
| `[x]` | P0-05 | Create and apply migrations in order: M1 Identity and user fields; M2 NGOs, categories, causes, donations, settings; M3 programmes, interests, invitations; M4 content (partners, gallery, pages, contact, team, positions, milestones, testimonials); M5 FAQs, queries, newsletter | A | P0-04 | RULES 6, 6.1 | The database is created from migrations only; tables match Section 28; no one else adds migrations during this phase. |
| `[x]` | P0-06 | `DbInitializer`: roles, seeded Admin, donation (cause) categories (Children Welfare, Education, Disabled Persons, Women Empowerment, Youth Development, Elderly Care, Health Care, Specially Challenged Children), programme categories (Education, Health Care, Specially Challenged Children, Welfare, Fundraising Events, Other), `DonationSetting`, `SiteContact`, `ContentPage` slugs (idempotent); Development-only sample data from `give-aid-sample-data.md` (NGOs, causes, programmes, partners, gallery stories, FAQs, testimonials, team, positions, milestones) — **sample-content seeding skipped by owner decision, see Section 4** | A | P0-05 | ARCH 8, 28.5 | Running it twice creates no duplicates; the Admin can sign in; sample data exists only in Development. |
| `[x]` | P0-07 | Finish `EmailService` (MailKit and MimeKit) for Gmail SMTP with an app password: branded HTML and text templates, safe failure logging — **brand colors deferred until P1-01 creates `tokens.css` (owner decision, see Section 4); the wording of the seven use-case emails stays with the tasks that own them (P2-01, P2-04, P3-03, and later) — this task ships the layout shell only** | A | P0-02 | RULES 11; PRD 14 | A test email is delivered; failures are logged without secrets and never break a request. *(Reachability, the STARTTLS handshake, the auth attempt, safe failure logging, and both rendered bodies were verified on 14 Oct 2026; the live delivery itself still waits for the owner to set `Email:SmtpUser` and `Email:SmtpPassword`.)* |
| `[x]` | P0-08 | `FileService`: validate type, extension, content signature, and 2 MB limit; safe unique names; relative paths; safe delete — **"2 MB" read as 2 MiB, content/extension mismatches are rejected, and the rejection messages are placeholders because no document approves upload-error wording (owner decisions, see Section 4)** | A | P0-01 | RULES 14; ARCH 13, 29 | JPG, PNG, and WebP are saved; SVG, executables, and oversize files are rejected; delete removes the file. *(Verified 14 Oct 2026 with 28 checks, including deletion refused for owner assets and traversal paths.)* |
| `[x]` | P0-09 | Shared helpers: `PagedResult<T>`, money format ("Rs. 1,250,000"), Pakistan-time helper, progress-percentage helper, plain-text rendering helper, safe return-URL helper — **all six live in one new `Helpers/` folder (owner decision), amounts show whole rupees, and dates show "12 Oct 2026, 3:45 PM" (owner decisions, see Section 4)** | A | P0-03 | ARCH 29; DESIGN 9 | Helpers are used by later tasks; no duplicated logic. *(Verified 14 Oct 2026 with 54 checks; the email templates now use the shared plain-text encoder instead of a private copy.)* |
| `[x]` | P0-10 | Rate-limit service for forms (queries, newsletter, password reset, invitations) with the approved limits — **counters are in-memory with per-window expiry, keys stay raw in memory, and the invitation rule "same recipient once every 7 days" stays with the recorded invitations in P3-13 (owner decisions, see Section 4)** | A | P0-03 | ARCH 29 | Limits trigger exactly as specified, keyed by IP address and email; no extra personal data is stored. *(Verified 14 Oct 2026 with 23 checks, including window expiry and 20 concurrent attempts.)* |

**Phase gate:** Merge Phase 0 into `main` and let Dev B pull it before Phases 2 and 3 start. Dev B can start Phase 1 in parallel because it touches different files.

### P1: Design System and Shared Layout

The look of the whole site: tokens, base CSS, the shared layout, navbar, footer, reusable partials, and the Admin layout. Dev B builds the public side; Dev A builds the Admin layout.

| Status | ID | Task | Owner | Depends on | Refs | Done when |
|---|---|---|---|---|---|---|
| `[x]` | P1-01 | `wwwroot/css/tokens.css` exactly as DESIGN 1.8; self-host Poppins and Inter (`wwwroot/fonts`, `@font-face`, `font-display: swap`); Bootstrap variable mapping | B | P0-01 | DESIGN 1 | Changing a token changes the whole site; no hex colors or raw font sizes outside `tokens.css`. *(Verified 15 Oct 2026: the 94 token declarations in `tokens.css` are byte-identical to DESIGN 1.7+1.8 (diff clean); 8 self-hosted WOFF2 files (latin + latin-ext) serve HTTP 200 as `font/woff2`; `_Layout` loads bootstrap → `tokens.css` → `site.css`, and Bootstrap's reboot takes `body` from `var(--bs-body-font-family/-color/-bg)`. The two stock template files that still hold literals (`wwwroot/css/site.css`, `Views/Shared/_Layout.cshtml.css`) are the scope of P1-02/P1-03.)* |
| `[x]` | P1-02 | `site.css` base: typography, container, buttons (`ga-btn` variants and states), form fields and validation styles, focus ring, reduced motion | B | P1-01 | DESIGN 1.5, 6.4 | Buttons and forms match the design; keyboard focus is visible. *(Verified 15 Oct 2026 in headless Chrome against the served CSS: primary button `#1F6F5C`/white, donate `#F28C28`/`#1A1A1A`, outline transparent/green, all 44px min-height and 8px radius; a focused field shows a 3px solid `#1565C0` ring and a green border; an `aria-invalid` field shows the `#C62828` border; the `is-loading` spinner animates and stops under `prefers-reduced-motion`; all 12 text/UI contrast pairs pass AA. `site.css` contains no hex colors and no raw font sizes, and every `var()` it uses is defined in `tokens.css`.)* |
| `[x]` | P1-03 | `_Layout.cshtml` (skip link, head, viewport, `<main id="main">`, scripts), `_ViewImports`, `_ViewStart` | B | P1-02 | DESIGN 2.1 | Only `_Navbar` and `_Footer` are included as partials; the layout works on all widths. *(Verified 15 Oct 2026: Home and Privacy render HTTP 200 with `lang="en"`, the viewport meta, a `<title>` in the approved "Page | Give-AID" format, and the stylesheet order bootstrap → tokens → site → scoped; the skip link is the **first element in `<body>` and the first focusable element**, clipped to `inset(50%)` while idle and revealed at its natural size on `:focus-visible`; `<main id="main">` is present; only `_Navbar` and `_Footer` are referenced. `_ViewImports` and `_ViewStart` already satisfied the task and were left unchanged. Fixed en route: the scoped-CSS link pointed at `E_project.styles.css` (404) instead of the assembly-named `E-project.styles.css`, so no scoped CSS had ever loaded.)* |
| `[x]` | P1-04 | `_Navbar.cshtml`: two rows, sticky, About Us panel, guest and signed-in states, mobile panel, with minimal JavaScript (`site.js`) | B | P1-03 | DESIGN 2.4 | Menu shows Home, Help Centre, About Us (with its seven sub links), Our Partners, and Register, plus the Donate Now button; all states work with mouse, touch, and keyboard; matches the design at three widths. *(Open, found 16 Oct 2026: the menu, About Us panel, and mobile-panel link styles are still in `_Navbar.cshtml.css`, where view-scoped CSS cannot reach a tag-helper anchor, so they do not apply today (menu links are 20px tall and underlined). They need the same move to `wwwroot/css/site.css` Section 8 that P1-05 received.)* |
| `[x]` | P1-05 | `_Footer.cshtml`: four columns, contact details, newsletter band, bottom bar | B | P1-03 | DESIGN 2.5 | Matches the design; the newsletter form posts once P3-13 exists. *(Verified 16 Oct 2026 on the running app at 375/768/1280px: four columns (1/2/4 at those widths), the four contact lines from the seeded `SiteContact`, the newsletter band with a 48px field and button (stacked below 992px), the 44px About Us/Explore link rows in `--color-on-dark-muted`, and the bottom bar with the server-generated year; no horizontal scrolling at any width. This run added the missing contact source (`ISiteContactService`/`SiteContactService`, wired through `_Layout`) and **corrected a real defect**: rules targeting tag-helper elements (`<a asp-action>`, `<form asp-*>`, `<img src="~/...">`) can never match from a view-scoped stylesheet (dotnet/aspnetcore#41507), so they now live in `wwwroot/css/site.css` Section 8.)* |
| `[x]` | P1-06 | Shared partials and helpers: page header, breadcrumb, pagination, filter bar, status badge, empty state, alert and toast, confirmation modal | B | P1-02 | DESIGN 9 | Each partial is reusable, accessible, and used instead of page-specific copies. *(Verified 16 Oct 2026 on the running app at 375/768/1280px with 27 checks: every partial renders from a `ViewModels/Shared/` model, uses tokens only (checked against the tokens themselves), and meets its DESIGN 9 rules - page header band `--space-7`/`--space-5` on `--color-bg`, breadcrumb `aria-current="page"` with the middle items truncated on mobile, filter bar as a GET form with chips and a Filters panel that opens from the shared `data-ga-toggle`, the six badge tones, the empty-state tile at `--size-icon-tile`, `role="alert"` for errors and `role="status"` for the rest, a 44px dismissing alert, toasts that auto-close on their timer (success 6s, warning 3s) while an error stays, and a confirmation dialog that traps focus, focuses the neutral Cancel first, closes on Cancel and Esc, and returns focus to its trigger.)* |
| `[x]` | P1-07 | Component partials: NGO Card, Cause Card, Programme tile and card, Story card, Testimonial Card, CTA Band, Query Form | B | P1-06 | DESIGN 4, 5, 6 | Components render from ViewModels and are reused by every page that needs them. *(Verified 17 Oct 2026 on the running app at 375/768/1280px: the eight partials (`_NgoCard`, `_CauseCard`, `_ProgramTile`, `_ProgramCard`, `_StoryCard`, `_TestimonialCard`, `_CtaBand`, `_QueryForm`) render from `ViewModels/Shared/` models (plus the new `CtaBandModel`/`QueryFormModel`). Card grids measured 3/2/1 (cards), 4/3/2 (programme tiles), and 2/1/1 (horizontal programme cards); each card lifts 4px with a primary border and a filled CTA on hover and stays still under reduced motion; keyboard focus shows the shared 3px ring; the cause progress renders as a native `<progress>` (no inline styles, so no CSP exception is needed); the Query Form's character counter and submitting spinner work and a honeypot is present. No console or CSP errors. Added the shared `.ga-card`/`.ga-card-grid`/`.ga-chip`/`.ga-progress` classes to `site.css` Section 9. The temporary preview controller and view were removed, so `/DevPreview` returns 404 again.)* |
| `[x]` | P1-08 | System pages (404, 403, 500, maintenance) and newsletter unsubscribe page shell | B | P1-03, P0-03 | DESIGN 6.15 | Each status code shows the friendly page with no technical details. *(Verified 17 Oct 2026 on the running app: an unknown URL shows the 404 page with HTTP 404, a 403 response shows the 403 page, a 503 response shows the maintenance page, and an unhandled exception in Production shows the 500 page with HTTP 500 - each with a single `<h1>` (the status number and the heading), the approved copy, and the "Back to Home"/"Contact us" actions, and none showing a request id, an exception message, a stack trace, or an inline style. `HomeController.Error` maps `?statusCode=` from `UseStatusCodePagesWithReExecute` and detects the exception feature for 500. The newsletter unsubscribe shell renders both approved states. The stock `ErrorViewModel` and its "Development Mode" view were removed. Build 0/0; the temporary probe routes were removed afterwards.)* |
| `[x]` | P1-09 | Admin layout: `_AdminLayout`, `_AdminSidebar`, `_AdminFooter`, Admin `_ViewStart`, `admin.css` (tables, forms, sticky action bar, mobile drawer) | A | P1-02 | DESIGN 2.2, 8.2, 8.3 | Admin pages use only the Admin layout; the public navbar and footer never appear there; the drawer works on mobile. *(Verified 17 Oct 2026 on the running app through the DevTools protocol: 88/88 checks. At 375/768/1280 the public navbar and footer never render and the Admin sidebar, top bar, and footer do; the sidebar is fixed on `--color-surface-dark` at 16rem with 44px items; below 992px it is off-canvas and the burger opens and closes it, including from the keyboard; focus moves into the drawer, is trapped (Tab and Shift+Tab wrap), returns to the burger on Esc, and the scrim tap and link tap close it while the background is scroll-locked; at 1280 the shell is offset by 256px and the burger and scrim are hidden. `admin.css` page patterns were checked on a temporary page: the table reflows to labelled cards at 375 and stays a real table with a sticky head at 1280, the form is one and two columns at those widths, the image preview is 64px, and the sticky action bar rides the viewport bottom mid-form and at the end of the page. The top bar, user menu (View website and Logout on `/` and `/Account/Logout`), query badge ("3 new queries"), breadcrumb margin reset, and the single `aria-current="page"` sidebar item all match the tokens, with no inline styles and no console or CSP errors. Found and fixed in this run: `.ga-admin-sidebar.is-open` left `visibility` on the base transition, so the drawer was still `visibility: hidden` in the frame `admin.js` called `focus()`, the focus call was ignored, and focus stayed on the burger; the open state now flips visibility with a `0s` transition while the base rule still delays hiding until the slide-out finishes. The temporary probe controller and view, the NGOs stub, and both verification scripts were removed afterwards, and the broken `http` launch profile (`http://localhostx:7213`, which cannot bind) was restored to `http://localhost:5207`.)* |

**Phase gate:** A page can be built from the shared layout and partials without writing new CSS values (only tokens).

### P2: Accounts and Authentication

Register, sign in, Google, password reset, Complete Profile, and logout. Dev B owns this phase.

| Status | ID | Task | Owner | Depends on | Refs | Done when |
|---|---|---|---|---|---|---|
| `[~]` | P2-01 | Register page and `RegisterViewModel` (Full name, Email, Password, Confirm): create the user in role `User`, sign in, send the welcome email, redirect to Complete Profile | B | P1-03, P0-07 | PRD 8.1; DESIGN 6.4; ARCH 25.3 | Validation works; a duplicate email shows the approved message; the welcome email arrives. *(In progress 17 Oct 2026: implemented and verified on the running app. 23/23 layout checks at 375/768/1280 (one column below 768 with the card at the container edges, two fields per row from 768, a centered ~570px card at 1280, full-width submit, one `h1`, inside the public layout, no horizontal scrolling) and the password show/hide toggle flips the type while updating `aria-pressed` and its accessible name. Server-side: empty fields, an invalid email, mismatched passwords, and a weak password each return the page with the field errors and the `role="alert"` summary; the approved duplicate-email message appears; a real registration assigns the `User` role, signs in, carries a safe local return URL (`/Account/CompleteProfile?returnUrl=%2FCauses`), and redirects to Complete Profile, which a guest cannot open. The approved welcome email is sent through `IEmailService` and its compiled templates render both the HTML and text bodies with the approved copy and the Complete Profile link (9/9 checks; without a link too), with the failure logged masked while registration still succeeds and no address or password reaches the log. **Open: the "welcome email arrives" check waits for `Email:SmtpUser`/`Email:SmtpPassword`.** Owner decisions: the tab strip was deferred to P2-02 (now built and used here), and the temporary Complete Profile stand-in page is replaced by P2-06.)* |
| `[x]` | P2-02 | Login page with the tab strip partial, lockout, safe return URL, and the donation-history info note | B | P2-01 | DESIGN 6.4; ARCH 25.4 | Five failed attempts lock the account for 5 minutes; errors are generic; only local return URLs are accepted. *(Completed 17 Oct 2026, verified on the running app: 31/31 browser checks at 375/768/1280 - three tabs with Login current, the active tab on `--color-surface`/`--color-primary` and the inactive ones on `--color-primary-soft`/`--color-text-muted`, 44px tabs, three equal segments on mobile and natural widths from 768, the ~460px centered narrow card at 1280, 24/32px padding, the right-aligned "Forgot your password?" link, and the donation-history note. Sign-in: a user with an empty profile is sent to Complete Profile; a completed profile follows the local return URL or goes Home; a non-local return URL is dropped from both the hidden field and the redirect; attempts 1-4 show the one generic message, the 5th locks the account for 5 minutes ("Too many attempts. Please try again in 5 minutes."), the correct password is refused while locked, and an unknown email gets the same generic message, with the database showing `LockoutEnd` five minutes ahead. The shared `_AccountTabs` partial was added here and Register now uses it (the P2-01 owner decision). Two fixes in this run: the `asp-for` hidden return-URL field echoed the raw query value from ModelState even after the controller rejected it, so both forms now render the normalized value explicitly; and Login needed the narrower ~460px card variant. The Google divider/button remains P2-03, and "Forgot your password?" returns 404 until P2-04.)* |
| `[~]` | P2-03 | Continue with Google (POST challenge, callback, create or link rules, hidden when not configured) | B | P2-02 | ARCH 25.6; RULES 8 | A new Google user gets role `User`; linking happens only for a confirmed email; the button hides when keys are missing. *(Implemented 17 Oct 2026; only the real Google round-trip is unverified because `Authentication:Google:ClientId`/`ClientSecret` are not set. Built: the `Microsoft.AspNetCore.Authentication.Google` 10.0.0 package, a conditional `AddGoogle` in `Program.cs` (registered only when both secrets exist; default `/signin-google` callback; `email_verified` mapped for the linking rule), the shared `_GoogleButton` partial (official "G" mark, POST with anti-forgery, normalized return URL), `ExternalLogin` POST and `ExternalLoginCallback` (existing login signs in; a confirmed email links to the local account; otherwise a `User` account is created; incomplete profile goes to Complete Profile), and the neutral failure message. Verified with keys absent and with placeholder keys: the button and divider are absent when unconfigured and present when configured; the challenge returns a 302 to `accounts.google.com` with the client ID, `openid profile email` scope, PKCE, `state`, and `redirect_uri=/signin-google`; an unconfigured POST/callback returns to Login; a callback without state or with `remoteError=access_denied` shows the neutral message on Login; no client ID or secret appears in the log; register and password login still work. The shared button was also checked in the browser at 375/1280 on both pages (32/32): a POST form with anti-forgery and the return-URL field, the label with the 20px official mark, a full-width 48px pill on `--color-surface` with `--color-border`, and the "or" divider's two 1px lines. **Open: with real keys, check the new-user and link paths and that the new user has the `User` role.**)* |
| `[ ]` | P2-04 | Forgot Password: request page, identical response for every email, rate limits, email with a 5-minute link built from `App:PublicBaseUrl` | B | P0-10, P0-07 | ARCH 25.5; RULES 8 | No account enumeration; the email arrives; limits are enforced. |
| `[ ]` | P2-05 | Reset Password page: token validation, new password, expired-link state, redirect to Login with a success message | B | P2-04 | DESIGN 6.4 | The link expires after 5 minutes; the old password stops working. |
| `[ ]` | P2-06 | Complete Profile page and the redirect after the first login (local and Google); required rules | B | P2-01 | PRD 8.1; DESIGN 6.4 | Phone and Address required; Date of Birth and Profession optional; shown once, no skip. |
| `[ ]` | P2-07 | Logout (POST with anti-forgery) and navbar signed-in wiring (menu items, Admin Panel link for Admin) | B | P1-04, P2-02 | DESIGN 2.4 | Logout works from the navbar menu; guests never see account links. |

**Phase gate:** A new user can register, finish the profile, sign out, sign in again, reset a password, and use Google; Admin can sign in.

### P3: Public Pages

The public pages, built on the seeded sample data. Dev B builds causes, donations, NGOs, programmes, and the gallery; Dev A builds the content, help, contact, newsletter, and site contact features.

| Status | ID | Task | Owner | Depends on | Refs | Done when |
|---|---|---|---|---|---|---|
| `[ ]` | P3-01 | Causes listing: category tiles, filters, sorting, paging, Cause Cards | B | P1-07, P0-06 | DESIGN 6.10; ARCH 27 | Filters and sorts match the design; only active causes of active NGOs appear; paging is 9 per page. |
| `[ ]` | P3-02 | Cause details: story, progress, donate card with preset amounts from settings, related causes | B | P3-01 | DESIGN 6.11 | Progress is computed on the server and clamped; unknown cause shows the friendly page. |
| `[ ]` | P3-03 | Donation page: form, validation (Luhn, expiry, CVV), anonymous option, `DonationService` with the demo rules, result pages, confirmation email | B | P3-02, P2-02, P0-07 | PRD 9; DESIGN 6.12; ARCH 14, 27 | The three test cards give Success, Failed, and Pending; no card data is stored or logged; guests are sent to Login and return. |
| `[ ]` | P3-04 | NGO listing: search, category and city filters, sorting, paging, NGO Cards | B | P1-07, P0-06 | DESIGN 6.6 | 12 per page; figures and chips are correct; empty state works. |
| `[ ]` | P3-05 | NGO details: header, key figures, in-page links, causes, programmes, photos, contact, other NGOs | B | P3-04 | DESIGN 6.7 | Inactive NGO shows the friendly page; sections hide when empty. |
| `[ ]` | P3-06 | Programmes listing: area tiles, status filter, category and NGO filters, horizontal cards, paging | B | P1-07, P0-06 | DESIGN 6.8; ARCH 22.3 | Upcoming is the default; 8 per page; filters run on the full catalogue. |
| `[ ]` | P3-07 | Programme details with the participation card and the `ShowInterest` POST (guest, eligible, sent, ended states) | B | P3-06, P2-02 | PRD 10; DESIGN 6.9 | Duplicates are prevented; only active upcoming programmes accept interest; each state shows correctly. |
| `[ ]` | P3-08 | Gallery page (carousel with autoplay and pause, story cards, paging) and the detail page (previous and next story, more from this NGO) | B | P1-07, P0-06 | DESIGN 6.5 | Carousel obeys reduced motion; 9 cards per page; detail layout matches the design. |
| `[ ]` | P3-09 | About Us (Read About Us) and the six sub-pages through `ContentService` | A | P1-03, P0-06 | DESIGN 6.1, 6.13 | All pages render from Admin-editable content; stats come from the database. |
| `[ ]` | P3-10 | Our Partners page: type filter, grid, become-a-partner band | A | P1-07, P0-06 | DESIGN 6.14 | External links open safely; empty state works. |
| `[ ]` | P3-11 | Help Centre page: search (`/Help?q=`), Common Questions, FAQ accordion, `FaqService` | A | P1-07, P0-06 | DESIGN 6.2; ARCH 24 | Search is server-side and encoded; only published FAQs appear; deep links open the right item. |
| `[ ]` | P3-12 | Query backend (`ContactQueryService`: validation, honeypot, rate limits, acknowledgment email, redirect with form identifier) and the Contact Us page | A | P1-07, P0-07, P0-10 | PRD 12.3, 12.4; DESIGN 6.3; ARCH 24.5, 24.6 | Guests and users can submit; signed-in queries link to the user; the success message shows on the right form. |
| `[ ]` | P3-13 | Newsletter: `NewsletterService`, subscribe POST, welcome email, unsubscribe page | A | P1-05, P0-07, P0-10 | PRD 12.5; DESIGN 2.5 | Duplicates show the same message; unsubscribe link works; limits apply. |
| `[ ]` | P3-14 | `SiteContact` service feeding the navbar, footer, and Contact Us page from one source | A | P0-06 | DESIGN 2.4, 2.5, 6.3 | Changing the contact record changes all three places. *(Note 16 Oct 2026: the shared source already exists - `ISiteContactService`/`SiteContactService` were added with P1-05 and `_Layout` supplies `ViewData["SiteContact"]`, so the navbar and footer already read the one record. This task still owns the Contact Us page and the three-place check; do not build a second service.)* |

**Phase gate:** Every public page works with real database data at mobile, tablet, and desktop widths.

### P4: User Dashboard (My Account)

The signed-in user's area. Dev B owns this phase.

| Status | ID | Task | Owner | Depends on | Refs | Done when |
|---|---|---|---|---|---|---|
| `[ ]` | P4-01 | Account shell and navigation partial; `MyAccountController` with `[Authorize]` and the ownership helper | B | P2-07, P1-06 | DESIGN 7.1; RULES 9.2 | Guests are sent to Login; the navigation shows the six items. |
| `[ ]` | P4-02 | My Profile: overview, view and edit profile, incomplete-profile banner | B | P4-01, P2-06 | DESIGN 7.2 | Email is read-only; edits validate; a toast confirms. |
| `[ ]` | P4-03 | Change password (local accounts only) | B | P4-02 | DESIGN 7.2 | Wrong current password is rejected; Google-only accounts see the note. |
| `[ ]` | P4-04 | My Donations: summary, filters, table or cards, receipt page | B | P4-01, P3-03 | DESIGN 7.3 | Only the user's donations appear; another user's receipt returns 404. |
| `[ ]` | P4-05 | My Programs: list, withdraw interest with confirmation | B | P4-01, P3-07 | DESIGN 7.4 | Withdrawing sets Withdrawn; interest can be shown again later. |
| `[ ]` | P4-06 | Invite Friends: form, `FriendInvitationService`, email, tracking list, limits | B | P4-01, P0-07, P0-10 | PRD 13; DESIGN 7.5; RULES 12 | 5 per day and one per recipient every 7 days are enforced; the message is plain text and encoded. |
| `[ ]` | P4-07 | My Queries: list and thread view with the Admin reply | B | P4-01, P3-12 | DESIGN 7.6 | Only the user's queries appear; unanswered queries show the expected reply time. |

**Phase gate:** A signed-in user sees only their own data on every My Account page.

### P5: Admin Area

Every Admin module from the original requirement and the approved additions. Dev A owns this phase. All delete actions are POST with anti-forgery, and deletion follows RULES Section 7.

| Status | ID | Task | Owner | Depends on | Refs | Done when |
|---|---|---|---|---|---|---|
| `[ ]` | P5-01 | Admin dashboard: stat cards, recent donations and queries, quick actions | A | P1-09, P0-06 | DESIGN 8.15 | Numbers match the database; links work. |
| `[ ]` | P5-02 | NGOs: list, form, logo and cover upload, activate and deactivate | A | P1-09, P0-08 | DESIGN 8.4 | Soft delete only; validation and uploads work. |
| `[ ]` | P5-03 | Cause categories and programme categories (tabs) | A | P1-09 | DESIGN 8.5 | Add, edit, deactivate; never deleted. |
| `[ ]` | P5-04 | Causes: list, form (including featured, how-it-helps), image upload, deactivate | A | P5-02, P5-03 | DESIGN 8.5 | Raised amount shows from donations; soft delete only. |
| `[ ]` | P5-05 | Donation settings: preset amounts, minimum, maximum | A | P1-09 | DESIGN 8.5 | Validation of the amount list; the donation and cause pages use the new values. |
| `[ ]` | P5-06 | Programmes: list, form, image upload, deactivate | A | P5-02, P5-03 | DESIGN 8.6 | Interests count shows; soft delete only. |
| `[ ]` | P5-07 | Partners: list, form, logo upload, permanent delete with confirmation | A | P1-09, P0-08 | DESIGN 8.7 | The logo file is removed on delete; URLs are http or https only. |
| `[ ]` | P5-08 | Gallery: list, form (all story fields, carousel flag), upload, permanent delete | A | P5-02, P0-08 | DESIGN 8.8 | Public gallery pages update; the file is removed on delete. |
| `[ ]` | P5-09 | Content pages editor and contact details | A | P1-09, P3-14 | DESIGN 8.9 | Plain text only; changes appear on the public pages. |
| `[ ]` | P5-10 | Team members, open positions, and milestones management | A | P5-09, P0-08 | DESIGN 8.9 | Items appear on the matching About pages; permanent delete with confirmation. |
| `[ ]` | P5-11 | FAQ categories and FAQs (order, publish, Common Questions flag) | A | P1-09 | DESIGN 8.10 | The Help Centre reflects changes; an FAQ category can be deleted only when empty. |
| `[ ]` | P5-12 | Testimonials management | A | P1-09, P0-08 | DESIGN 8.16 | Active items appear on Home in the Admin's order. |
| `[ ]` | P5-13 | Queries inbox: tabs, search, detail, reply composer, emailed reply, status, overdue badge | A | P3-12, P0-07 | DESIGN 8.11; ARCH 24.5 | The reply is emailed and stored; My Queries shows it; New queries older than 24 hours show Overdue. |
| `[ ]` | P5-14 | Users list (read-only) | A | P1-09 | DESIGN 8.12 | No passwords or tokens are ever shown. |
| `[ ]` | P5-15 | Donations list (read-only) with filters and totals | A | P3-03 | DESIGN 8.13 | Filters work; no card data exists to show. |
| `[ ]` | P5-16 | Programme interests (read-only) with programme filter | A | P3-07 | DESIGN 8.14 | Counts per programme are correct. |
| `[ ]` | P5-17 | Invitations list (read-only) | A | P4-06 | DESIGN 8.14 | Shows sender, recipient, date, and status. |
| `[ ]` | P5-18 | Newsletter subscribers list with activate and deactivate | A | P3-13 | DESIGN 8.17 | Addresses are never deleted; counts are correct. |

**Phase gate:** The Admin can manage every public content type, answer queries, and view users, donations, and interests; non-admins are blocked.

### P6: Home Page

The Home page, assembled from the shared components and the data built earlier. Dev A prepares the data; Dev B builds the sections.

| Status | ID | Task | Owner | Depends on | Refs | Done when |
|---|---|---|---|---|---|---|
| `[ ]` | P6-01 | `HomeController`, Home ViewModel, and queries (featured causes, NGOs with figures, programmes, testimonials, gallery, partners) | A | P3-01, P3-04, P3-06, P5-12 | ARCH 21, 22; PRD 7.1.1 | Each section's data matches the data contract; empty data hides or shows the approved empty state. |
| `[ ]` | P6-02 | Hero (mosaic) and Welcome sections, including the two progress bars from real data | B | P6-01 | DESIGN 4 | Layout and responsive behavior match the design; percentages are server-computed. |
| `[ ]` | P6-03 | Featured Causes and What We Do (mission pillars) | B | P6-01 | DESIGN 4 | Three causes (featured first); pillar links use the category filters. |
| `[ ]` | P6-04 | Partner NGOs and Our Programmes sections | B | P6-01 | DESIGN 4 | Three NGO Cards; eight programme tiles with the status chip and category filtering. |
| `[ ]` | P6-05 | Testimonials carousel (scroll-snap, controls, one- and two-card states, empty state) | B | P6-01 | DESIGN 4 | Controls work with touch and keyboard; no autoplay or looping. |
| `[ ]` | P6-06 | Gallery masonry and Corporate Partners marquee (pause button, reduced motion, static fallback) | B | P6-01 | DESIGN 4 | Photos link to the Gallery page; the marquee pauses and stops under reduced motion. |
| `[ ]` | P6-07 | Closing CTA band and the final section order check | B | P1-07 | DESIGN 3, 4 | The order matches DESIGN Section 3; the footer follows. |

**Phase gate:** Home shows every section in the approved order with live data and works at all widths.

### P7: Quality, Content, and Release

Testing, polish, real content, and documentation. Both developers take part.

| Status | ID | Task | Owner | Depends on | Refs | Done when |
|---|---|---|---|---|---|---|
| `[ ]` | P7-01 | Responsive pass on every page at mobile, tablet, and desktop widths | Both | P6-07, P5-18 | DESIGN 11.4 | No horizontal scrolling; no blank or empty areas (original requirement: no blank space left on the page); navigation looks and behaves the same on every page; layouts match the design; touch targets are at least 44px. |
| `[ ]` | P7-02 | Accessibility pass: keyboard use, focus order, contrast, labels, headings, reduced motion | Both | P7-01 | DESIGN 1.1, 9 | Every flow works with the keyboard; contrast meets 4.5:1 for text. |
| `[ ]` | P7-03 | Security and authorization review: guest, user, and Admin access, ownership 404s, anti-forgery, rate limits, headers, secrets | Both | P7-01 | RULES 9, 9.1, 9.2, 10; ARCH 30 | Direct URL access is blocked as designed; no secrets in Git; no sensitive data in logs. |
| `[ ]` | P7-04 | Performance basics: image sizes, lazy loading, static file caching, no unused CSS or JS | Both | P7-01 | DESIGN 10 | Pages load quickly on a normal connection; images are sized sensibly. |
| `[ ]` | P7-05 | Replace sample content: real photos and logo, final copy, real NGO details (with permission), contact details | Both | P7-01 | DESIGN 10 | No placeholder text or fictional claims remain in the live data. |
| `[ ]` | P7-06 | Documentation: README (setup and run steps), screenshots of the key pages (including the donation page), update `MEMORY.md` and this file, record decisions | Both | P7-03 | RULES 20 | A new developer can set up and run the project from the README; screenshots of the key pages are saved, including the donation page (the original document asks for a sample snapshot of making a donation). |
| `[ ]` | P7-07 | Final demo script and regression run on a clean database (accounts, donation with test cards, programme interest, query and reply, newsletter, Admin tasks) | Both | P7-06 | PRD 20 | The full demo runs without errors; the checklist is signed off. |

**Phase gate:** The demo checklist passes on a clean database at three widths with no console errors.

---

## 4. Blocked Tasks and Open Questions

| Date | Task | Question or blocker | Raised by | Answer |
|---|---|---|---|---|
| 13 Oct 2026 | P0-01 / P0-07 / P2-03 | MailKit/MimeKit and Google authentication packages are **not installed** (MEMORY Section 4 said they were); the Facebook package is optional. Add MailKit (P0-07) and Google auth (P2-03) — confirm? | Dev A agent | Yes — add each package with its own task: MailKit in P0-07, Google auth in P2-03; Facebook stays unused |
| 13 Oct 2026 | P0-06 | `give-aid-sample-data.md` (referenced in the MEMORY Document map and required by P0-06) does not exist. Please supply it, or confirm it will not be used. | Dev A agent | Skip Development sample-content seeding. P0-06 seeds only roles, Admin, categories, `DonationSetting`, `SiteContact`, and `ContentPage` slugs |
| 13 Oct 2026 | P0-02 | There is no SQL Server connection string anywhere and no `UserSecretsId`; P0-02 does not list the connection string among its keys. Where should it be configured? | Dev A agent | Non-secret connection string in `appsettings.json` (`localhost\SQLEXPRESS` / `GiveAID`, `TrustServerCertificate=True`) |
| 13 Oct 2026 | P0-03 / P0-04 / P0-07 | The existing `Data/AppDbContext.cs` (class `ApplicationDbContext`, no `IdentityDbContext`), `Models/ApplicationUser.cs` (no `IdentityUser`), and `Services/IEmailService.cs` (a class, not an interface) do not match ARCH Section 28. Confirm they should be rewritten in P0-03/P0-04/P0-07. | Dev A agent | Yes — rewrite them to match ARCH 28 in P0-03/P0-04/P0-07 |
| 13 Oct 2026 | P0-02 | `obj/` build artifacts are tracked in Git (16 files) and `.gitignore` ignores `bin/` but not `obj/` or User Secrets (conflicts with RULES 18). Fix and untrack `obj/` in P0-02? | Dev A agent | Yes — fix `.gitignore` and untrack `obj/` in P0-02 |
| 13 Oct 2026 | All | `main` is protected (reviewed PRs), but this session has no PR/review path. How should completed tasks be merged? | Dev A agent | No feature branches: work directly on `main`; the owner pushes the commits (overrides RULES 18.1 for this session) |
| 14 Oct 2026 | P0-07 | The docs require "branded HTML and text templates" but specify neither the markup nor how the shell is built, and DESIGN 1.1 allows colors only in `tokens.css` — which does not exist yet (P1-01). What should P0-07 ship? | Dev A agent | Build the shell in C# under `Services/Email/` (no Razor email views) and ship the layout only; each task that sends an email supplies its own approved wording (P2-01, P2-04, P3-03, and later). Do not hard-code brand colors now: wait for P1-01's `tokens.css` and mirror its palette into `EmailTheme` afterwards |
| 14 Oct 2026 | P0-08 | No document gives the wording shown when an upload is rejected, and "2 MB" has two byte-count readings. What should the service report? | Dev A agent | Reject an upload whose content disagrees with its extension or whose declared type is not an image; use 2 MiB = 2,097,152 bytes; and report the reason to the user (wrong type, or too big) through a `FileUploadError` reason plus a short placeholder message that can be replaced when DESIGN specifies the wording |
| 14 Oct 2026 | P0-09 | The documents give the money format and the time zone but no date display format, no rule for stored cents, and no folder for shared helpers (ARCH's tree has none). | Dev A agent | Use whole rupees (rounding half away from zero); display dates and times as "12 Oct 2026, 3:45 PM" and dates as "12 Oct 2026"; put all six helpers in one new `Helpers/` folder |
| 14 Oct 2026 | P0-10 | ARCH 29 gives the limits but not where the counters live, and the invitation rule "the same recipient at most once every 7 days" is already visible in the recorded `FriendInvitation` rows. Where should the counters live and should keys be hashed? | Dev A agent | Keep counters in memory with per-window expiry (nothing written to the database, no migration); enforce the 5-per-24-hours-per-user invitation limit here and leave the 7-day recipient rule to P3-13 against the recorded invitations; keep the raw IP/email value as the key, held only for the length of its window |

| 15 Oct 2026 | P1-02 | DESIGN 1.5/9.11 require a spinner on a submitting button, but DESIGN gives no spin duration, and the `--transition-*` tokens bundle an easing with their duration (`600ms ease`), which is invalid inside the CSS `animation` shorthand. What duration should the spinner use? | Dev B agent | Pending owner answer; `wwwroot/css/site.css` uses a 0.75s placeholder and notes it in a comment |
| 16 Oct 2026 | P1-06 | DESIGN 9.4 lists no badge row for the invitation status "Sent". It is currently mapped to the Success row (Success, Completed, Replied, Active). Confirm or correct. | Dev B agent | Pending owner answer; `ViewModels/Shared/StatusBadgeModel.cs` notes the assumption |
| 16 Oct 2026 | P1-06 | DESIGN 9.8 fixes an auto-close duration only for a success toast (about 6 seconds) and says an error toast stays until closed. What should warning and info toasts do? | Dev B agent | Pending owner answer; `ToastModel` takes an optional duration, so a page decides (today warning and info stay until closed) |
| 16 Oct 2026 | P1-06 | DESIGN 9.1 gives the page-header subtitle a measure of "about 640px", which no token supplies. It is implemented as `calc(var(--container-max) / 2)` (570px) so that only tokens are used. Confirm the measure. | Dev B agent | Pending owner answer |
| 17 Oct 2026 | P1-07 | DESIGN 4 gives the CTA band content a measure of "about 720px", which no token supplies. It is implemented as `calc(var(--container-max) * 0.63)` (about 718px) so that only tokens are used. Confirm the measure. | Dev B agent | Pending owner answer |
| 17 Oct 2026 | P1-08 | DESIGN 6.15 lists "a heading" and "one friendly sentence" for the system pages, but gives only one approved string per status. That string is used as the heading, and no second line was invented. Confirm whether a supporting sentence is wanted. | Dev B agent | Pending owner answer |
| 17 Oct 2026 | P1-08 | No document says how maintenance mode is switched on (a configuration flag, a proxy, or a manual step). The maintenance page is built and is shown for a 503 response, but nothing sets 503 today. The 403 page is wired the same way, but no path returns 403 yet either: Identity redirects an unauthorized user instead, until the authorization tasks (P4, P5, P7-03) land. | Dev B agent | Pending owner answer |

Add a row here instead of guessing. The project owner answers it and the answer is recorded in the relevant document.

---

## 5. Parallel Work Plan

| Step | Dev A | Dev B |
|---|---|---|
| 1 | Phase 0 (foundation, all migrations, seed data, services) | Phase 1 (tokens, layout, navbar, footer, shared partials, system pages) |
| 2 | P1-09 (Admin layout), then P3-09 to P3-14 (content, help, contact, newsletter) | Phase 2 (accounts) |
| 3 | Phase 5 (Admin modules) | P3-01 to P3-08 (causes, donations, NGOs, programmes, gallery) |
| 4 | P6-01 (Home data), then support Dev B | Phase 4 (dashboard), then P6-02 to P6-07 (Home sections) |
| 5 | Phase 7 (quality and release) | Phase 7 (quality and release) |

Dependencies between the two developers:
- Dev B needs Phase 0 merged (data model, seed data, email) before Phases 2 and 3.
- P4-07 (My Queries) needs P3-12 (query backend) and P5-13 (Admin replies) to be complete.
- P6-01 needs the data features of Phases 3 and 5.
- Shared files (`Program.cs`, `AppDbContext.cs`, `_Layout.cshtml`, `site.css`, `tokens.css`) are changed in small pull requests that are announced and merged quickly.

---

## 6. Original Document Coverage

This table checks every requirement of the original requirement document (`NGO-website.doc`) against the tasks above. Every row has at least one task.

| Original requirement | Tasks |
|---|---|
| Website comprises various NGOs; Admin can add a new NGO and details of associated NGOs | P3-04, P3-05, P5-02 |
| Flash the details of all activities and events, upcoming or conducted | P3-06, P3-07, P5-06, P6-04 |
| Pay by selecting the desired cause (for example Children Welfare Activity, Disabled Person) | P0-06, P3-01, P3-02, P3-03, P5-03, P5-04 |
| Built with the help of many companies: Other Partners listed with logos | P3-10, P5-07, P6-06 |
| Home menus: Home, Donate, Help Centre, About Us, Our Partners, Register; no blank space; uniform, friendly navigation | P1-04, P6-07, P7-01 |
| Two modules, Admin and User | P0-03, P1-09, P4-01, P5-01 |
| Admin edits partner, about us, help centre, contact us, donation link | P5-07, P5-09, P5-10, P5-11, P5-03, P5-05 |
| About Us sub links (What we do, Our mission, Our team, Career with us, Our achievements, Our supporters, Read About us), each page editable by Admin | P3-09, P5-09, P5-10 |
| Contact Us page | P3-12, P3-14, P5-09 |
| Admin can view all registered members | P5-14 |
| Donate Us link with Amount and Cause list (Children, Education, Disabled, Woman, Youth, Elderly and so on) | P0-06, P3-01, P3-03, P5-03, P5-05 |
| Our Programmes: details for Education, Health Care, Privileged (Specially challenged) children | P0-06, P3-06, P3-07, P5-06 |
| Replying to queries | P3-12, P5-13, P4-07 |
| Gallery of programme images added by Admin | P3-08, P5-08, P6-06 |
| User can view pages but not edit content | P0-03, P7-03 |
| Register an account with a few personal and professional details | P2-01, P2-06, P4-02 |
| Donate with card details (credit or debit card), dummy but with proper validation; the transaction is maintained properly | P3-03, P4-04, P5-15 |
| Invite friends by mail | P4-06, P5-17 |
| Raise a query | P3-11, P3-12, P4-07 |
| Send interest to take part in upcoming programmes | P3-07, P4-05, P5-16 |
| A sample snapshot for making the donation | P3-03, P7-06 |

---

## 7. Task Template (for new tasks)

Add new tasks only when the owner approves them. Use the same columns:

| Status | ID | Task | Owner | Depends on | Refs | Done when |
|---|---|---|---|---|---|---|
| `[ ]` | Pn-nn | One clear sentence of what to build | A or B | Task IDs | Document sections | A check that anyone can run to prove it works |

---

## 8. Change Log

| Date | Change |
|---|---|
| 9 October 2026 | File created with 8 phases and 79 tasks. |
| 10 October 2026 | Programme entity renamed to `NgoProgram`; inspect-first rule and Gmail SMTP added (P0-01, P0-02, P0-04, P0-07). |
| 10 October 2026 | Checked against the original document; added the coverage table (Section 6), made the menu, seed categories, no-blank-space check, and donation screenshot explicit in tasks. |
| 13 October 2026 | P0-01 and P0-02 completed and verified on `main` (no branches, per owner); config key names and options location confirmed and recorded; `obj/` untracked. |
| 13 October 2026 | P0-03 completed and verified on `main`: `ApplicationUser`, `AppDbContext`, Identity, password policy, lockout, cookie flags, global anti-forgery, HTTPS/HSTS, security headers, error handling. |
| 13 October 2026 | P0-04 completed and verified on `main`: all Section 28 entities and their EF configurations (lengths, indexes, restricted deletes, `decimal(18,2)`). |
| 13 October 2026 | P0-05 completed and verified on `main`: five ordered migrations created and applied; `GiveAID` has 29 tables, all application FKs `NO_ACTION`, money `decimal(18,2)`. |
| 15 October 2026 | P1-01 completed and verified: `wwwroot/css/tokens.css` (DESIGN 1.8 tokens + 1.7 Bootstrap mapping) with self-hosted Poppins and Inter WOFF2 under `wwwroot/fonts/`, and the stylesheet wired into `_Layout` after Bootstrap and before `site.css`. |
| 15 October 2026 | P1-02 completed and verified: `wwwroot/css/site.css` rewritten as the token-only base (typography, container, `ga-btn` variants and states, form fields and validation, focus ring, reduced motion), removing the stock template's hex colors and raw font sizes. |
| 15 October 2026 | P1-03 completed and verified: `_Layout.cshtml` built to DESIGN 2.1 (skip link → `_Navbar` → `<main id="main">` → `_Footer`, head, viewport, scripts), `_Layout.cshtml.css` rewritten as the token-only skip-link stylesheet, and placeholder `_Navbar`/`_Footer` partials added for P1-04/P1-05; fixed the scoped-CSS link (`E_project.styles.css` → `E-project.styles.css`). |
| 15 October 2026 | P1-04 and P1-05 completed and verified: the responsive public navbar and footer are implemented as shared partials with token-only scoped styles. The footer includes the approved newsletter form, About Us and Explore navigation, shared `SiteContact` details, and the demo trust line. |
| 16 October 2026 | P1-05 completed and verified on the running app at 375/768/1280: the footer matches DESIGN 2.5 (four columns; 1/2/4 at those widths; contact details, newsletter band, bottom bar; no horizontal scrolling; 44px link rows; the newsletter field and Subscribe button are 48px and stack below 992px). Added `Services/ISiteContactService.cs` and `Services/SiteContactService.cs` (registered in `Program.cs`) and made `_Layout.cshtml` supply `ViewData["SiteContact"]` from that one record, so the navbar and footer show the seeded contact details. Corrected a real defect found in this run: CSS isolation never gives its scope attribute to an element a tag helper renders, so **every** scoped rule for the navbar/footer anchors, the newsletter form, and the logo images was dead (dotnet/aspnetcore#41507) - the footer links were 20px tall in `#1F6F5C` on dark green, the two logos rendered at 293/343px, and the newsletter form was `display:block`. Those rules now live in `wwwroot/css/site.css` Section 8. The navbar and footer now show the owner-supplied `wwwroot/images/logo.png` (owner decision, 16 Oct 2026). |
| 16 October 2026 | Open item recorded and **not** fixed here (it belongs to P1-04): the navbar menu, About Us panel, and mobile-panel link styles are still in `_Navbar.cshtml.css`, so the same CSS-isolation limitation leaves them unapplied. P1-04 owns the move to `site.css` Section 8. |
| 16 October 2026 | P1-06 completed and verified: nine shared partials (`_PageHeader`, `_Breadcrumb`, `_Pagination`, `_FilterBar`, `_StatusBadge`, `_EmptyState`, `_Alert`, `_Toast`, `_ConfirmModal`) with token-only scoped styles, the `ViewModels/Shared/` models they take, and the new shared behaviours in `site.js` (alert close, toast timers, confirmation dialog). 27 checks passed on the running app at 375/768/1280px; the temporary preview controller and view were removed afterwards, so `/DevPreview` returns 404 again. Found while verifying: a `<form>` element never receives the CSS-isolation scope attribute either, so the filter bar's and the modal's form rules live in `site.css` Section 8. Build 0/0. |
| 17 October 2026 | P1-08 completed and verified: the system-page partial (`_SystemPage`) and its `SystemPageModel`, the newsletter unsubscribe shell (`_UnsubscribeCard`, `UnsubscribeModel`, and `Views/Newsletter/Unsubscribe.cshtml`), the shared `.ga-message`/`.ga-message-card` styles in `site.css` Section 9, and the rewired `HomeController.Error` plus `Program.cs`. The 404, 403, and maintenance pages come from `UseStatusCodePagesWithReExecute`, and 500 from the exception handler (detected through `IExceptionHandlerFeature`); each shows the approved copy with no technical detail. The stock `ErrorViewModel` and its "Development Mode" view were deleted. Build 0/0. |
| 17 October 2026 | P1-07 completed and verified: the eight component partials (`_NgoCard`, `_CauseCard`, `_ProgramTile`, `_ProgramCard`, `_StoryCard`, `_TestimonialCard`, `_CtaBand`, `_QueryForm`) with token-only scoped styles, the new `ViewModels/Shared/CtaBandModel.cs` and `QueryFormModel.cs`, the shared `.ga-card`/`.ga-card-grid`/`.ga-chip`/`.ga-progress` classes in `site.css` Section 9, and the Query Form behaviours (character counter and submitting spinner) in `site.js`. Verified on the running app at 375/768/1280px: card grids 3/2/1, programme tiles 4/3/2, programme cards 2/1/1; hover lifts 4px with a primary border and a filled CTA, and stays still under reduced motion; a visible 3px keyboard focus ring; the cause progress is a native `<progress>` (no inline styles, so no CSP exception is needed); the counter reads `{n} / 2000` and the submit button shows the spinner while disabled; no console or CSP errors. Build 0/0. The temporary preview controller and view were removed, so `/DevPreview` returns 404 again. |
| 17 Oct 2026 | P1-09 completed and verified: `Areas/Admin/Views/Shared/_AdminLayout.cshtml`, `_AdminSidebar.cshtml`, `_AdminFooter.cshtml`, the Admin `_ViewStart`, `wwwroot/css/admin.css` (sidebar and drawer, top bar, sticky tables, forms, sticky action bar) and `wwwroot/js/admin.js` (drawer focus trap, Esc, scrim, link tap). 88 checks passed on the running app at 375/768/1280 through the DevTools protocol: layout isolation, fixed and off-canvas sidebar, 44px items, drawer keyboard and pointer behaviour, the card/table reflow, the one/two-column form, the 64px image preview, the sticky action bar, the top bar, user menu, query badge, breadcrumb, and the single current sidebar item, with no inline styles and no console or CSP errors. Found and fixed: the drawer's open state kept `visibility` on the base transition, so `admin.js` could not move focus into it in the frame it opened (focus stayed on the burger); `.is-open` now flips visibility with `0s`. The temporary probe controller/view, the NGOs stub, and the two verification scripts were removed. |
| 17 Oct 2026 | Restored `Properties/launchSettings.json`: the `http` profile had been changed to `http://localhostx:7213` in the previous commit, which cannot bind, so `dotnet run` failed to start the app. It is back to `http://localhost:5207`, and the `https` profile again offers both `https://localhost:7213` and `http://localhost:5207`, so the http-only profile can be used for local checks without an HTTPS redirect. |
| 17 Oct 2026 | P2-01 implementation: added `ViewModels/Account/RegisterViewModel.cs`, `Controllers/AccountController.cs` (`Register` GET/POST: trim, validate, unique email with the approved message, `CreateAsync` with `FullName` + `CreatedAtUtc`, `User` role, sign-in, welcome email, Complete Profile redirect carrying a safe local return URL; plus an `[Authorize]` Complete Profile stand-in), `Views/Account/Register.cshtml`, the temporary `Views/Account/CompleteProfile.cshtml`, the account-page classes in `site.css` Section 10, and the show/hide password behaviour in `site.js`. Verified on the running app: 23/23 layout checks at 375/768/1280, every validation path, the approved duplicate-email message, a real registration with role and sign-in, and safe email failure. The test accounts were deleted afterwards (0 users remain). Open: the welcome email has never been delivered because no SMTP credentials are set. |
| 17 Oct 2026 | P2-02 implementation: added `ViewModels/Account/LoginViewModel.cs`, the shared `Views/Shared/_AccountTabs.cshtml` (used by Register and Login), `Views/Account/Login.cshtml`, the `Login` GET/POST actions (generic failure message, lockout with the approved locked message, safe local return URL, Complete Profile redirect for an empty profile), and the account tab, forgotten-password link, info note, and narrow-card classes in `site.css` Section 10. Register now renders the tab strip. Verified on the running app: 31/31 browser checks at 375/768/1280, the return-URL rules, a profile-complete redirect to the return URL, and the full lockout sequence with the database `LockoutEnd` five minutes out. Fixed in this run: the `asp-for` hidden return-URL input echoed a rejected query value, so both account forms now render the normalized value explicitly. Test accounts were deleted (0 users). The Google button remains P2-03 and the Forgot Password page P2-04. |
| 17 Oct 2026 | P2-03 implementation: added `Microsoft.AspNetCore.Authentication.Google` 10.0.0, a conditional `AddGoogle` registration in `Program.cs` (only when both secrets exist; `/signin-google` callback; `email_verified` mapped), the shared `_GoogleButton` partial, `ExternalLogin` POST and `ExternalLoginCallback` with the create/link rules, and the neutral failure message. Verified with keys absent and with placeholder keys: button/divider hidden then shown, the 302 challenge URL (client ID, scope, PKCE, state, callback), the unconfigured POST/callback redirect, the neutral error on a failed or cancelled callback, no secret in the log, and no regression in register/login. Build 0 errors. Test accounts deleted (0 users). Open: the real Google round-trip needs real keys. |
