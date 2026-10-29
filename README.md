# Give-AID

A multi-NGO donation and welfare website built as the Aptech 3rd Semester Project.
Visitors browse NGOs, causes, programmes, gallery stories and About pages, send queries and
newsletter sign-ups, and donate with a demo card. Signed-in users get their own dashboard
(donations, programme interests, invitations, queries), and an Admin area manages all content,
queries, users and donations.

The repository root holds the solution (`E-project.slnx`) and this README; the ASP.NET Core project
lives in the `E-project/` folder and its documents in `E-project/docs/`.

## Stack

| Item | Value |
|---|---|
| Framework | ASP.NET Core MVC, .NET 10, Razor Views |
| Database | SQL Server Express (`localhost\SQLEXPRESS`), database `GiveAID`, EF Core code-first migrations |
| Authentication | ASP.NET Core Identity (local accounts) plus Google sign-in |
| Email | MailKit/MimeKit over Gmail SMTP |
| Payments | Demo only - card data is validated and discarded, never stored |
| Roles | `Admin`, `User` |
| Styling | Bootstrap + `wwwroot/css/tokens.css` + `wwwroot/css/site.css` (Admin: `admin.css`) |

## Requirements

1. **.NET SDK 10.0** - `dotnet --version` should print `10.x`.
2. **SQL Server Express** running as the instance `localhost\SQLEXPRESS` with Windows authentication.
3. **EF Core command-line tools** - `dotnet ef --version` should print `10.x`. If it is missing:
   `dotnet tool install --global dotnet-ef`
4. Optional: a Gmail account with an **app password** (for real email delivery) and **Google OAuth**
   credentials (to show "Continue with Google"). The app starts and works without them.

## Setup

Run the commands from the **repository root** (the folder that contains `E-project.slnx`).

```bash
# 1. Restore the NuGet packages
dotnet restore

# 2. Trust the local HTTPS certificate (needed for https://localhost:7213)
dotnet dev-certs https --trust
```

### 3. User Secrets

The five values below are secrets and are **never** stored in the repository. Set them once for the
project; `dotnet user-secrets list --project E-project` shows the names that are set (it prints the
values too, so do not paste its output anywhere):

```bash
dotnet user-secrets set "SeedAdmin:Password" "<strong password for the seeded Admin>" --project E-project
dotnet user-secrets set "Email:SmtpUser" "<gmail address>" --project E-project
dotnet user-secrets set "Email:SmtpPassword" "<gmail app password>" --project E-project
dotnet user-secrets set "Authentication:Google:ClientId" "<google client id>" --project E-project
dotnet user-secrets set "Authentication:Google:ClientSecret" "<google client secret>" --project E-project
```

| Secret | Used for | Without it |
|---|---|---|
| `SeedAdmin:Password` | Password of the seeded Admin account | The Admin account is not created |
| `Email:SmtpUser`, `Email:SmtpPassword` | Welcome, query, reply, reset and invitation emails | Sending fails safely and is logged; no request breaks |
| `Authentication:Google:ClientId`, `Authentication:Google:ClientSecret` | "Continue with Google" | The Google button and divider are hidden |

### 4. Create the database

```bash
dotnet ef database update --project E-project
```

This applies the five migrations (`M1` to `M5`) and creates the `GiveAID` database if it does not
exist. On the first start the app also runs `DbInitializer`, which idempotently seeds the roles, the
seeded Admin, the cause and programme categories, the donation settings, the contact record and the
seven About pages. Running it again creates no duplicates.

### 5. Run

```bash
dotnet run --project E-project
```

Open **<https://localhost:7213>**. The launch profile binds HTTPS only, so use the `https://` URL. To
pin specific ports instead, pass them explicitly:

```bash
dotnet run --project E-project --urls "https://localhost:7213;http://localhost:5207"
```

## Signing in

| Who | How |
|---|---|
| Admin | `Give-Aid@gmail.com` with the value of `SeedAdmin:Password`; the Admin Panel link appears in the account menu, and `/Admin` opens the Admin area |
| Normal user | Register, then complete the profile (phone and address are required) |
| Google user | "Continue with Google" appears only when both Google secrets are set |

## Trying the donation flow

Sign in, open any cause and choose **Donate**, or open `/Donate/Create?causeId=<id>`. The page lists
the demo test cards:

| Card number | Result |
|---|---|
| `4242 4242 4242 4242` | Success |
| `4000 0000 0000 0002` | Payment fails |
| `4000 0000 0000 0010` | Payment pending |

Any future expiry date and any 3-digit CVV work. Every result is recorded in `/Admin/Donations`.

## Configuration (`E-project/appsettings.json`)

| Key | Meaning |
|---|---|
| `ConnectionStrings:DefaultConnection` | SQL Server connection string (Windows auth, `TrustServerCertificate=True`) |
| `App:PublicBaseUrl` | Base URL used inside emailed links (reset password, unsubscribe, invitations) |
| `Support:ReplyTargetHours` | Reply promise shown on the Contact and My Queries pages (24) |
| `Email:SenderName`, `Email:FromAddress` | Display name and From address of outgoing mail |
| `Email:SmtpHost`, `Email:SmtpPort` | SMTP server (`smtp.gmail.com`, 587, STARTTLS) |

No secret belongs in this file; the five secret names above live in User Secrets only.

## Folder layout

```
E-project.slnx          Solution
README.md               This file
E-project/
  docs/                 RULES, PRD, ARCHITECTURE, DESIGN, TASKS, MEMORY, screenshots
  Controllers/          Public and account controllers
  Areas/Admin/          Admin controllers, views and layout
  Services/             One service per feature (queries, validation, email, files, rate limits)
  Data/                 AppDbContext, ApplicationUser, entity configurations, DbInitializer
  Models/               Entity classes
  ViewModels/           One ViewModel folder per area; views never bind entities
  Views/                Razor views and shared partials
  Helpers/              Money, Pakistan-time, paging, progress, plain-text and return-URL helpers
  Migrations/           M1 to M5, applied with `dotnet ef database update`
  wwwroot/              css/ (tokens, site, admin), js/site.js, fonts, images, uploads
```

## Demo content

The seed code creates only roles, the Admin, the two category tables, donation settings, the contact
record and the About pages. The demo content - NGOs, causes, programmes, gallery stories,
testimonials, FAQs, partners, team members, positions, milestones - lives in the local `GiveAID`
database as permanent content taken from `give-aid-seed-data.json`, and is editable from the Admin
area. Image, logo and avatar files are added by the owner through the Admin uploads; until a file
exists the approved placeholders (initials, neutral tiles) are shown.

## Project documents

| File | Holds |
|---|---|
| `E-project/docs/RULES.md` | Mandatory constraints |
| `E-project/docs/PRD.md` | Product requirements |
| `E-project/docs/ARCHITECTURE.md` | Structure, data model, security baseline |
| `E-project/docs/DESIGN.md` | Every page and component design |
| `E-project/docs/TASKS.md` | The 79 tasks, owners, order and verification notes |
| `E-project/docs/MEMORY.md` | Living notebook: current state, decisions, gotchas |

## Screenshots

Key pages, captured at 1440px wide on 29 October 2026 with the seeded demo content
([`E-project/docs/screenshots/`](E-project/docs/screenshots/)):

| Page | File |
|---|---|
| Home | `E-project/docs/screenshots/01-home.png` |
| Causes listing | `E-project/docs/screenshots/02-causes.png` |
| Cause details | `E-project/docs/screenshots/03-cause-details.png` |
| NGOs listing | `E-project/docs/screenshots/04-ngos.png` |
| NGO details | `E-project/docs/screenshots/05-ngo-details.png` |
| Programmes listing | `E-project/docs/screenshots/06-programmes.png` |
| Programme details | `E-project/docs/screenshots/07-programme-details.png` |
| Gallery | `E-project/docs/screenshots/08-gallery.png` |
| About Us | `E-project/docs/screenshots/09-about.png` |
| Help Centre | `E-project/docs/screenshots/10-help.png` |
| Contact Us | `E-project/docs/screenshots/11-contact.png` |
| Our Partners | `E-project/docs/screenshots/12-partners.png` |
| Register | `E-project/docs/screenshots/13-register.png` |
| Donation page (signed in, demo card entered) | `E-project/docs/screenshots/14-donation.png` |
| My Profile | `E-project/docs/screenshots/15-my-profile.png` |
| Admin dashboard | `E-project/docs/screenshots/16-admin-dashboard.png` |

## Troubleshooting

| Symptom | Fix |
|---|---|
| `Failed to determine the https port for redirect.` in the console | The app was started with HTTP-only URLs; start it with the HTTPS URL above |
| Browser warns about the certificate | `dotnet dev-certs https --trust`, then restart the browser |
| `A network-related or instance-specific error` / cannot connect | Check that SQL Server Express is running and the instance is `localhost\SQLEXPRESS`; the connection string already sets `TrustServerCertificate=True` |
| `There are pending model changes` or a column is missing | `dotnet ef database update --project E-project` |
| No email arrives | The SMTP secrets are unset or wrong; sending failures are logged with the address masked |
| No Google button on Login/Register | Both Google secrets are unset |
| Empty images on cards and covers | The image files have not been uploaded yet; placeholders are expected |
