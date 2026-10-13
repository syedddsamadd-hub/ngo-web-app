# Product Requirements Document (PRD)

## 1. Document Information
- **Project Name:** Give-AID
- **Project Type:** Multi-NGO donation and welfare website
- **Academic Context:** Aptech 3rd Semester Project
- **Document Status:** Approved Scope (all open decisions approved on 8 October 2026)
- **Initial Target Market:** Pakistan
- **Last Updated:** 2026-10-08

## 2. Product Overview
Give-AID is a server-rendered web platform that connects donors, multiple NGOs, welfare programmes, partners, and people in need. Visitors can browse NGOs, causes, programmes, events, partners, and gallery content. Registered users can create an account, sign in with email/password or Google, donate through a dummy payment flow, invite friends by email, submit programme-participation interest, and submit queries.

One central Admin manages NGOs, causes, programmes, partners, gallery content, public content, donations, and user queries.

## 3. Goals
The initial version must:
1. Provide a complete responsive NGO website.
2. Support multiple NGOs managed by one central Admin.
3. Support public browsing of NGOs, causes, programmes, events, partners, gallery, Help Centre, and About Us content.
4. Support local registration/login and Google login.
5. Allow only authenticated users to make dummy donations.
6. Allow authenticated users to invite friends through email.
7. Allow authenticated users to submit interest for eligible upcoming programmes.
8. Allow guest visitors and users to submit Contact Us queries.
9. Support role-based access for `Admin` and `User`.
10. Use ASP.NET Core MVC, Razor Views, SQL Server, EF Core, Identity, and MailKit.

## 4. Non-Goals
Not included unless explicitly approved later:
- Public REST API
- SPA frontend, React, Vue, Angular
- Native mobile applications
- Real payment gateway or real banking transaction
- Raw card/CVV/bank data storage
- Separate NGO dashboards or NGO manager accounts
- Multi-tenant database isolation
- Recurring donations, multi-currency, full accounting, real-time chat, and automated NGO verification

## 5. Users and Roles

### 5.1 Guest Visitor
A guest can browse public pages, view NGOs/causes/programmes/partners/gallery, register/login, and submit a Contact Us query. A guest cannot donate, see donation history, access private user pages, or access Admin routes.

### 5.2 Registered User / Donor
A registered user can:
- Register and log in using email/password
- Log in using Google
- Browse public content
- Select a cause and make a dummy donation
- View only their own donation history and receipts
- View and edit their own profile (and change their password)
- View their own queries and the replies to them
- View the programmes they showed interest in
- Submit Contact Us/support queries
- Send individual email invitations to friends
- Submit interest for eligible upcoming NGO programmes
- Receive relevant emails when enabled

A registered user cannot manage platform content or access Admin routes.

### 5.3 Administrator
An Admin has the `Admin` role and can access the protected Admin Area. The Admin manages NGOs, causes, programmes, partners, gallery items, public content, users where applicable, donation records/reports, user queries, programme-interest submissions, and invitation activity if tracking is implemented.

An Admin must never access/expose user passwords, raw card data, CVV, bank details, SMTP credentials, OAuth secrets, or other application secrets.

### 5.4 User Account Area (My Account)
Signed-in users have an account area with: **My Profile** (view and edit the profile; change password for local accounts), **My Donations** (own history and receipts), **My Programs** (programmes they showed interest in; users can withdraw their interest), **Invite Friends**, **My Queries** (own queries and the Admin's replies), and **Logout**. Users see only their own data. The visual design is in `docs/DESIGN.md` Section 7.

### 5.5 Original Admin Requirements Coverage
| Original requirement | Admin module |
|---|---|
| Donation categories users can pick (Children Welfare, Disabled Person, and so on) | Causes and Categories |
| Donate link with Amount and Cause list | Causes and Categories; Donation settings (preset and limit amounts) |
| Other partners with logos | Partners |
| About Us sub links (What We Do, Our Mission, Our Team, Career With Us, Our Achievements, Our Supporters, Read About Us) editable by Admin | Content |
| Contact Us page | Content (contact details) |
| View all registered members | Users |
| List of associated NGOs, Admin adds NGO details | NGOs |
| Our Programmes (Education, Health Care, Privileged/Specially Challenged children) | Programmes |
| Replying to queries | Queries |
| Gallery of programme images | Gallery |
| Help Centre FAQs | FAQs |

## 6. Multi-NGO Scope
Give-AID is a centralized multi-NGO platform. One central Admin manages all NGOs in one shared application.

- Each Cause belongs to one NGO.
- Each Programme belongs to one NGO.
- Each Donation belongs to an authenticated user and selected Cause; the Cause identifies the related NGO.
- Separate NGO login accounts, NGO dashboards, and data isolation are not required in the initial release.

## 7. Public Website Requirements
The main navigation must include the links from the original requirement, in this order (Donate is provided by the prominent Donate Now button rather than a repeated menu link):
- Home
- Help Centre
- About Us, with a dropdown for: What We Do, Our Mission, Our Team, Career With Us, Our Achievements, Our Supporters, Read About Us
- Our Partners
- Register (guests only)

The header also provides:
- Contact details (email and phone) from the site contact content.
- **Login** (guests) or a user menu (signed-in users) containing My Donations, Invite Friends, and Logout; Admin users also see an Admin Panel link.
- A prominent **Donate Now** button. A guest who selects Donate Now is asked to log in and then returns to the donation flow through a safe local return URL.

NGO listing, Programmes, Gallery, and Contact Us are reachable from Home sections, the footer, and the Help Centre rather than the main menu. The navigation must be clear, consistent, responsive, and user friendly. Its visual design is defined in `docs/DESIGN.md`.

### 7.1 Home Page
The home page must introduce Give-AID, contain a prominent Donate Now CTA, show selected active NGOs/causes/programmes/partners, and link clearly to registration, login, donation, and contact pages.

### 7.1.1 Home Requirements
| Topic | Requirement |
|---|---|
| Home section order | Hero → Welcome → Featured Causes → What We Do → Partner NGOs → Our Programmes → Testimonials → Gallery → Partners → CTA → Footer |
| Statistics | Standalone Statistics section removed; NGO-card statistics remain |
| Featured Causes | Three active causes belonging to active NGOs; featured first, latest eligible causes fill remaining slots |
| Mission Pillars | Three supplied pillars; category destinations with `/Causes` fallback |
| Partner NGOs | Admin-managed NGO records; Home displays three active NGOs |
| Our Programmes | Maximum eight active programmes belonging to active NGOs; upcoming first, then completed; category filtering |
| Testimonials | Admin-entered testimonials (quote, author, role or organization, avatar); only active items are shown in the Admin's order; no public submission; no fabricated content |

Visual details of each section (spacing, sizes, colors, hover behavior, dividers, image ratios) belong in `docs/DESIGN.md`, not in this PRD.

### 7.1.2 Assets and Ownership
- Mission background, programme images, and testimonial avatars are provided by the owner.
- NGO cover/logo management is an Admin requirement; the upload workflow will be specified separately.
- NGO partners (Section 7.3) and corporate Partners (Section 7.4) are separate content types.

### 7.1.3 Boundaries and Approved Decisions
- The `IsFeatured` flag on causes, the Testimonial entity, and every other entity listed in ARCHITECTURE Section 28 are approved.
- Testimonials are entered only by the Admin (no public submission).
- Programme category filtering runs over the complete eligible catalogue first; Home then shows the first eight.
- Anything not written in this PRD, ARCHITECTURE.md, or DESIGN.md is not approved and must not be invented.

### 7.2 About Us
Support editable sections:
- What We Do
- Our Mission
- Our Team
- Career With Us
- Our Achievements
- Our Supporters
- General About Us content

### 7.3 NGOs
Each NGO can include name, description, logo, contact email, contact phone, address, registration number, active/inactive status, and created timestamp.

### 7.4 Partners
Each partner may include name, logo, website URL, description, partnership type, and status where needed.

### 7.5 Causes
Initial cause examples include Children Welfare, Education, Disabled Persons, Women Empowerment, Youth Development, Elderly Care, Health Care, and Privileged/Specially Challenged Children.

Each Cause should include name, description, related NGO, target amount, raised amount, active/inactive status, and optional image when implemented.

### 7.6 NGO and Programme Pages
- **NGO listing:** active NGOs with search, category and city filters, sorting, and pagination; each NGO shows its details and key figures (raised, active causes, programmes).
- **NGO details:** cover, logo, about, causes, programmes, photos, and contact details; a donate entry that leads to the NGO's causes.
- **Programmes listing:** upcoming, completed, or all programmes, with category areas for Education, Health Care, and Specially Challenged Children, plus search and filters. All programme content is added by the Admin.
- **Programme details:** overview, goals, who it helps, activities, key facts, and the participation-interest action (Section 10).

### 7.7 Cause and Donation Pages
- **Causes page:** the entry to donating (every Donate Now button opens it): browse causes by category with progress, search, NGO filter, and sorting.
- **Cause details:** story, progress, the NGO, and a donate box with preset amounts (preset amounts and limits are Admin settings).
- **Donation page:** only signed-in users; cause, amount, payment method (credit or debit card, demo only), validated card fields, and a donation summary; success, failed, and pending result pages. A donation confirmation email is sent on success.

### 7.8 About Sub-pages and Our Partners Page
- About sub-pages (What We Do, Our Mission, Our Team, Career With Us, Our Achievements, Our Supporters) are Admin-editable content pages; team members, open positions, and milestones have approved data models (ARCHITECTURE Section 28).
- The Our Partners page lists corporate partners with logos, partnership type, and website links, and invites companies to partner through a query.

### 7.9 System Pages
Friendly 404, 403, 500, and maintenance pages that never show technical details.

## 8. Authentication and Registration

### 8.1 Local Registration
The original project requirement states that the website must collect **personal and professional data**. By owner decision this is done in two steps.

#### Step 1: Registration form (account information)
- Full Name
- Email Address
- Password
- Confirm Password

#### Step 2: Complete Profile (right after the first login)
- Phone Number
- Address
- Date of Birth
- Profession

Requirements:
- Full Name, Email, Password, and Confirm Password are required on the registration form.
- Email must be valid and unique.
- After a user's first login (local or Google) the user is taken to a Complete Profile page to provide the Step 2 details. Phone Number and Address are required; Date of Birth and Profession are optional. The step cannot be skipped, and it is not shown again once saved; the profile can be edited later in My Profile.
- Password policy: at least 8 characters with an uppercase letter, a lowercase letter, and a number. Five failed sign-in attempts lock the account for 5 minutes.
- Password and Confirm Password must match.
- Passwords must be handled only by ASP.NET Core Identity and never stored as plain text.
- Users can sign in and sign out.
- Email confirmation is not required in the initial version.
- Password reset ("Forgot Password") is part of the initial release (owner decision): the user requests a reset link by email, opens it, and sets a new password. The reset link is valid for 5 minutes. The response never reveals whether an email address is registered.

### 8.2 Google Login
The initial release must support Continue with Google through OAuth. A Google login must create or link to a local ASP.NET Core Identity user. A user who first signs in with Google also goes through the Complete Profile step (Section 8.1). The Register and Login pages offer a Continue with Google button. Client ID and Client Secret must be stored securely outside committed source code.

### 8.3 Facebook Login
Facebook login is not part of the initial user-facing release. The package may remain installed, but no Facebook button, active configuration, or flow must be implemented unless explicitly approved later.

### 8.4 Authorization
Initial roles are `Admin` and `User`.
- Public content is accessible to guests.
- Donation and personal donation history require authentication.
- Admin pages/actions require the `Admin` role.
- Server-side authorization must block direct unauthorized URL access.

## 9. Dummy Donation Flow
Only authenticated users may donate. The initial payment process is dummy/test only.

Flow:
1. User browses active causes.
2. User selects a cause and sees its NGO.
3. User enters/selects an amount.
4. User chooses a dummy payment method.
5. User submits validated dummy payment data if required for demonstration.
6. System records a dummy transaction reference and status.
7. User sees success, pending, or failed result.
8. User sees the donation in their own history.

Donation records must include user reference, cause, related NGO through cause relationship, amount, dummy payment method, dummy transaction reference, payment status, donation timestamp, and anonymous preference if implemented.

Approved donation details:
- Amount limits and the preset amount buttons are Admin settings (defaults: minimum Rs. 100, maximum Rs. 500,000, presets Rs. 500, 1,000, 2,500, and 5,000).
- The donor may choose to donate anonymously. The choice is stored; donor names are never shown publicly either way, and only the Admin can see who donated.
- Demo card rules: a card number that fails the Luhn check is rejected; 4000 0000 0000 0002 produces a Failed result, 4000 0000 0000 0010 produces a Pending result, and any other valid number produces Success. Card number, expiry, CVV, and name on card are validated and then discarded (never stored or logged).
- A donation confirmation email is sent after a successful donation.
- A cause that reaches its goal stays open for donations and shows a "Goal reached" label.


No actual payment occurs. Never store raw card numbers, CVV, debit/credit card details, or banking information.

## 10. Programmes and Participation Interest
Each programme may include programme name, description, related NGO, start date, end date, location, image, and active/inactive status. Programme examples include Education, Health Care, Privileged Children, Specially Challenged Persons, welfare activities, and fundraising events.

Authenticated users must be able to submit interest for eligible upcoming programmes.

Interest requirements:
- Authentication is required.
- The selected programme must exist, be active, and be upcoming.
- The submission records the user, programme, and submission timestamp.
- A user must not create duplicate active interest submissions for the same programme.
- Admin users can view interest submissions.
- A user can withdraw their interest (it is marked Withdrawn, not deleted) and can show interest again later.
- Interest is not automatic approval, registration, or guaranteed participation.
- A Programme Details page shows overview, goals, who it helps, activities, and key facts; "My Programs" in the user account lists the programmes a user showed interest in.

## 11. Gallery
Gallery items represent NGO programme/activity images. Each item may include image, caption, related programme, and upload timestamp. Only Admin users can upload/edit/remove gallery items.

The Gallery page has a sliding carousel of featured items, a grid of story cards (image, NGO, date, title, short description, Learn more), and a detail page with a large image and a detailed description. The Gallery page needs additional item fields (title, short description, detailed description, NGO, date, location, and a "show in carousel" flag). They are approved, and gallery content is entered only by the Admin (no outside source or API).

## 12. Contact Us and Help Centre
Guests and authenticated users can submit Contact Us queries. A query should include Name, Email, Subject, Message, timestamp, and status. Admin users can view and reply to queries.

The Help Centre provides support information and FAQ-style content.

### 12.1 Help Centre Page
The Help Centre page contains, in order: a search box, category entry points (Donors, NGOs, Partners, Raise a Query), a Common Questions group, FAQs grouped by category, and a Raise a Query form. Its visual design is defined in `docs/DESIGN.md`.

### 12.2 FAQs
- FAQs are managed by the Admin: create, edit, order, publish/unpublish, and group into categories. The public sees only published FAQs.
- The Admin chooses which FAQs appear as Common Questions (a small set, three by default).
- Search finds published FAQs by keyword.
- The FAQ module is approved; its data model is in ARCHITECTURE Section 28.

### 12.3 Raise a Query
- Guests and signed-in users can raise a query from the Help Centre page; the same form is reused on the Contact Us page.
- Fields: Name, Email, Subject, Message. Signed-in users have Name and Email prefilled.
- The page states that the team replies **within 24 hours**, and the confirmation shown after submission repeats it.
- The Admin replies from the Admin Queries module; the reply is emailed to the address the user provided.
- Basic spam protection is required for the form.
- The 24-hour target is counted continuously from the moment of submission, every day. The Admin sees an overdue indicator for New queries older than 24 hours.
- The person who raises a query receives an acknowledgment email.
- Spam protection: a hidden honeypot field, a limit of 5 queries per hour per IP address, and a limit of 3 queries per day per email address.
- A query raised while signed in is linked to the user's account, and the user can see it and the Admin's reply under My Queries. Guest queries are not linked.

### 12.4 Contact Us Page
- The Contact Us page contains a full-width hero, a message form, a Get In Touch block (address, email, phone, office hours), and a closing band with the Raise a Query form. Its visual design is defined in `docs/DESIGN.md`.
- Contact details are Admin-editable site content shared with the navbar and footer.
- Both forms use the same query pipeline and the same 24-hour reply statement as Section 12.3.
- The message form offers a Subject choice from a fixed list (General question, Donations, NGOs, Partnerships, Technical issue, Other) and an optional Phone field, which is stored with the query.

### 12.5 Newsletter Signup
- The footer offers a newsletter signup (email address only).
- The address is validated and stored; a duplicate address shows the same success message. A short welcome email with an unsubscribe link is sent. Unsubscribing deactivates the address.
- Spam protection: a honeypot field and a limit of 5 attempts per hour per IP address.
- Subscribers are visible to the Admin. Sending bulk campaigns is not part of this release.

## 13. Friend Invitation Emails
Authenticated users must be able to invite friends to support Give-AID through individual email invitations.

Requirements:
- Authentication is required.
- User enters one recipient email address per invitation submission.
- Recipient email is server-side validated.
- Invitation is sent through `IFriendInvitationService` and `IEmailService` using MailKit/MimeKit.
- Invitation contains Give-AID branding and a safe public website/register link.
- Anti-forgery protection is required.
- Bulk email campaigns, referral rewards, and referral-point systems are not required.
- The sender may add an optional personal message of up to 300 characters (plain text).
- Limits: 5 invitations per user per 24 hours, and the same recipient at most once every 7 days.
- Each invitation is recorded (sender, recipient, date, status Sent or Failed) and is visible to the Admin and to the sender.

## 14. Email Requirements
MailKit and MimeKit provide SMTP email capability. Planned initial email use cases:
- Welcome email after registration
- Password reset email
- Query acknowledgment email
- Newsletter welcome email (with an unsubscribe link)
- Donation confirmation after successful dummy donation
- Query-reply notification
- Friend invitation email

SMTP settings and credentials must remain outside committed source code. Controllers must use an email service abstraction and must not contain SMTP logic.

## 15. Security Requirements
- Use HTTPS in production.
- Use ASP.NET Core Identity for passwords.
- Do not store plain-text passwords.
- Do not commit secrets, OAuth credentials, SMTP passwords, payment secrets, or database passwords.
- Use server-side validation and role-based authorization.
- Use anti-forgery protection for state-changing MVC forms.
- Use ViewModels for public form input.
- Validate file uploads.
- Do not expose internal errors in production.
- Do not log passwords, tokens, connection strings, secrets, raw payment data, or CVV.

## 16. Data Requirements
- SQL Server database: `GiveAID` on `localhost\SQLEXPRESS` for local development.
- EF Core Code First migrations manage schema changes.
- Persist timestamps in UTC; prefer `DateTimeOffset.UtcNow`.
- Use `decimal` for money.
- Do not use `float` or `double` for monetary fields.

## 17. UX Requirements
The application must be responsive, easy to navigate, consistent, accessible, and clear. It must show understandable validation/success/error states, labels for fields, meaningful image alt text, keyboard-friendly interactions, readable typography, and trustworthy NGO/donation information.

The final brand theme, logo, colors, typography, and detailed page designs are deferred to `docs/DESIGN.md`.

## 18. Technical Constraints
- ASP.NET Core MVC
- .NET 10
- C#
- Razor Views (`.cshtml`)
- HTML, CSS, JavaScript
- Bootstrap layout/components plus custom CSS
- SQL Server
- Entity Framework Core
- ASP.NET Core Identity
- Google external authentication
- MailKit/MimeKit
- No Web API controllers for normal site features

## 19. Current Implementation Status
Completed/started foundation work:
- ASP.NET Core MVC project created.
- Product name: Give-AID; project folder: E-project.
- .NET 10 and Razor Views selected.
- `AppDbContext` created in `Data`.
- `ApplicationUser` created.
- EF Core, Identity, Google, Facebook, and MailKit packages installed.
- Basic `Program.cs` registration configured.
- Basic `IEmailService` and `EmailService` setup started.

Pending:
- Finish/test MailKit SMTP setup.
- Verify SQL Server connection.
- Create/apply initial Identity migration.
- Create custom AccountController and account Razor Views.
- Implement the registration form and the Complete Profile step (Section 8.1).
- Configure/test Google OAuth.
- Seed roles and initial Admin account.
- Define and implement domain entities/CRUD modules.

## 20. Success Criteria
The project is successful when:
1. Application builds and connects to SQL Server.
2. Identity migration creates expected tables.
3. User can register with Full Name, Email, and Password, and complete the profile (phone, address, date of birth, profession) after the first login.
4. Email/password and Google sign-in work, and password reset by email works.
5. Guests can browse public content and submit Contact Us queries.
6. Guests cannot donate.
7. Authenticated users can complete dummy donation and view only their history.
8. Authenticated users can send friend invitation emails.
9. Authenticated users can submit upcoming-programme interest.
10. Admin can manage NGOs, causes, programmes, partners, gallery, content, queries, and relevant interest data.
11. Non-admin access to Admin routes is blocked.
12. The website is responsive and consistent.
13. No secrets or sensitive payment data are committed/stored improperly.
14. Newsletter signup stores the address, sends a welcome email, and supports unsubscribe.
15. FAQs, testimonials, gallery stories, team members, open positions, and milestones are Admin-managed and shown on the public pages.
16. Queries raised while signed in appear under My Queries with the Admin's reply; the Admin sees overdue queries.
17. Users can edit their profile, withdraw programme interest, and see their own donations, programmes, invitations, and queries.

## 21. Future Enhancements
- Email confirmation
- Profile image upload
- NGO manager and volunteer roles
- PDF donation receipts
- Real payment gateways such as JazzCash/EasyPaisa/bank transfer/Stripe/PayPal
- Recurring donations
- Reporting/export/search/filtering/pagination
- Audit logs, SEO, Urdu/multilingual support, backup, deployment, monitoring
- Bulk newsletter sending

## 22. Confirmed Decisions
| Area | Decision |
|---|---|
| Product name | Give-AID |
| Folder name | E-project |
| Purpose | Aptech 3rd Semester Project |
| Platform | Multi-NGO website, one central Admin |
| Framework | ASP.NET Core MVC, .NET 10 |
| Database | SQL Server / GiveAID |
| ORM | EF Core Code First |
| Local auth | ASP.NET Core Identity |
| Registration | Account information at registration; personal and professional profile details collected after the first login (Complete Profile) |
| Password reset link | Valid for 5 minutes |
| External auth | Google only initially |
| Facebook | Not active initially |
| Donation | Authenticated users only; dummy flow |
| Contact Us | Guests and users may submit |
| Help Centre FAQs | Managed by Admin (Section 12.2) |
| Query reply target | Within 24 hours, counted continuously (Section 12.3) |
| Newsletter signup | Approved; stores addresses and sends a welcome email (Section 12.5) |
| Testimonials | Admin-entered only |
| Gallery content | Admin-entered only; extra story fields approved |
| Password policy | At least 8 characters with uppercase, lowercase, and a number |
| Sign-in lockout | 5 failed attempts lock the account for 5 minutes |
| Complete Profile | Phone and Address required; Date of Birth and Profession optional; no skip |
| Withdraw programme interest | Approved |
| Friend invitation limits | 5 per day per user; the same recipient once every 7 days |
| Donation settings | Admin-managed amount limits and preset amounts |
| Anonymous donations | Approved (stored, never shown publicly) |
| Demo payment results | Defined by test card numbers (Section 9) |
| Pending decisions | None (all approved on 8 October 2026) |
| Friend invitations | Initial feature for authenticated users |
| Programme interest | Initial feature for authenticated users |
| Email | MailKit/MimeKit |
| API | No public Web API |
| Theme | Final; defined in `docs/DESIGN.md` |
| Home section order | Defined in Section 7.1.1 |
| Home Statistics section | Standalone section removed; NGO-card statistics remain |
