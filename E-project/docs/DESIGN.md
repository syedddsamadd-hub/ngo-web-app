# Give-AID Design Specification

**Status:** Complete design baseline (design tokens, shared layouts, every Home section, all public pages, the User Dashboard, and the Admin area)
**Updated:** 8 October 2026
**Language:** English

This is a design specification, not an authorization to add models, migrations, routes, packages, payment providers, administrative workflows, or assets that have not separately been approved (see `RULES.md`, `PRD.md`, `ARCHITECTURE.md`).

**How to use this document:** Section 1 holds the design tokens (the only place colors, fonts, sizes, and spacing are defined). Section 2 describes the shared layout files. Sections 4 to 8 specify each page and section. Section 9 holds reusable patterns, Section 10 the asset folders, and Section 11 the completion status, the list of owner-specified designs (implement exactly as written), and the tracker. Every item that previously needed an owner decision was approved on 8 October 2026 and is recorded under "Approved decisions" in its section. Copy shown in this document is the approved default (seed) copy; content that the Admin manages can be changed from the Admin area. Agents must not invent anything that is not written here.

---

# 1. Design Tokens (Single Source of Truth)

All colors, font families, font sizes, weights, spacing, radius, shadows, and motion values are defined **once** in:

```text
wwwroot/css/tokens.css
```

`tokens.css` is loaded in both the public layout and the Admin layout, before `site.css` (and before any Admin CSS). Changing a value in `tokens.css` updates the whole website.

## 1.1 Token Rules (mandatory)
- Component CSS, Razor views, inline styles, and JavaScript must **not** contain hex colors, raw font-family names, or raw font sizes. They reference tokens with `var(--token-name)` only.
- To change a color, font, size, spacing, radius, or shadow, edit `tokens.css` only.
- Allowed literal values outside `tokens.css`: `0`, `1px` borders, `aspect-ratio` values, percentages, and media-query breakpoints (CSS variables cannot be used inside media queries).
- Do not add new tokens or values without approval; do not create a second token file.
- Bootstrap is used for layout and grid utilities only. Its theme variables are mapped to Give-AID tokens (see 1.7) and must not introduce other colors.
- Respect `prefers-reduced-motion: reduce` for every motion described in this document.

## 1.2 Color Tokens
Approved palette: green `#1F6F5C`, orange accent `#F28C28`, cream background.

| Token | Value | Use |
|---|---|---|
| `--color-primary` | `#1F6F5C` | Brand green: headings accents, links, active states, primary buttons, progress fill |
| `--color-primary-dark` | `#165244` | Primary hover/pressed |
| `--color-primary-soft` | `#E8F3EF` | Soft green backgrounds, chips, placeholders, hover tints |
| `--color-accent` | `#F28C28` | Donate actions (the only orange) |
| `--color-accent-dark` | `#D97A1A` | Accent hover/pressed |
| `--color-on-accent` | `#1A1A1A` | Text on orange (never white on orange) |
| `--color-bg` | `#FAF8F3` | Page background (cream) |
| `--color-surface` | `#FFFFFF` | Cards, navbar, panels |
| `--color-surface-dark` | `#12392F` | Dark sections and footer |
| `--color-overlay` | `rgba(18, 22, 20, 0.88)` | Strong overlay on background photos behind dark sections |
| `--color-overlay-soft` | `rgba(18, 22, 20, 0.55)` | Lighter dimming over hero and carousel photos |
| `--color-text` | `#222222` | Main text |
| `--color-heading` | `#1F2A26` | Headings |
| `--color-text-muted` | `#5F6B66` | Secondary text |
| `--color-border` | `#E2DED3` | Borders and dividers |
| `--color-on-dark` | `#FFFFFF` | Text on dark surfaces |
| `--color-on-dark-muted` | `#C9D1CD` | Secondary text on dark surfaces |
| `--color-border-on-dark` | `rgba(255, 255, 255, 0.2)` | Dividers on dark surfaces |
| `--color-primary-on-dark` | `#4FB594` | Eyebrow/icon accent on dark surfaces |
| `--color-success` | `#2E7D32` | Success states |
| `--color-warning` | `#9A5B00` | Warning states |
| `--color-error` | `#C62828` | Error states |
| `--color-info` | `#1565C0` | Info states |
| `--color-focus` | `#1565C0` | Keyboard focus ring on light surfaces |
| `--color-focus-on-dark` | `#FFFFFF` | Keyboard focus ring on dark surfaces |

Color rules:
- Orange is reserved for Donate actions. Do not use it for decoration.
- Use dark text (`--color-on-accent`) on orange; white on orange fails contrast.
- Never communicate meaning through color alone (always add text or an icon).
- Validate real contrast of every text/background pair (target 4.5:1 for body text, 3:1 for large text and UI components). Values above were chosen for AA but must be verified in the browser.

## 1.3 Typography Tokens
Approved fonts: **Poppins** (headings) and **Inter** (body and supporting text).

| Token | Value |
|---|---|
| `--font-heading` | `"Poppins", system-ui, -apple-system, "Segoe UI", sans-serif` |
| `--font-body` | `"Inter", system-ui, -apple-system, "Segoe UI", sans-serif` |

Font loading: self-host WOFF2 files under `wwwroot/fonts/` with `@font-face` and `font-display: swap` (no external font CDN). Weights loaded: Poppins 500, 600, 700; Inter 400, 500, 600.

Font size scale (rem-based so user browser settings are respected):

| Token | Value | Use |
|---|---|---|
| `--fs-xs` | `0.75rem` (12px) | Chips, captions, status chips |
| `--fs-sm` | `0.875rem` (14px) | Muted/secondary text, labels |
| `--fs-base` | `1rem` (16px) | Body text, inputs, buttons |
| `--fs-md` | `1.125rem` (18px) | Lead paragraphs, card titles |
| `--fs-lg` | `1.25rem` (20px) | `h3` |
| `--fs-xl` | `1.5rem` (24px) | `h2` on mobile, large numbers |
| `--fs-2xl` | `clamp(1.625rem, 3vw, 2.25rem)` | `h2` section headings |
| `--fs-3xl` | `clamp(2rem, 5vw, 3rem)` | `h1` / hero heading |

Role tokens (components use these, not the raw scale):

| Token | Maps to |
|---|---|
| `--fs-body` | `var(--fs-base)` |
| `--fs-small` | `var(--fs-sm)` |
| `--fs-caption` | `var(--fs-xs)` |
| `--fs-h1` | `var(--fs-3xl)` |
| `--fs-h2` | `var(--fs-2xl)` |
| `--fs-h3` | `var(--fs-lg)` |
| `--fs-h4` | `var(--fs-md)` |

Weights and line heights:

| Token | Value |
|---|---|
| `--fw-regular` | `400` |
| `--fw-medium` | `500` |
| `--fw-semibold` | `600` |
| `--fw-bold` | `700` |
| `--lh-tight` | `1.2` (headings) |
| `--lh-snug` | `1.35` (card titles) |
| `--lh-body` | `1.6` (paragraphs) |

Typography rules: headings use `--font-heading`, everything else `--font-body`; body text is never smaller than `--fs-body`, except labels, chips and captions; heading hierarchy follows the document outline (one `h1` per page).

## 1.4 Spacing, Layout, Radius, Shadow, Motion Tokens

| Token | Value | Use |
|---|---|---|
| `--space-1` | `0.25rem` (4px) | |
| `--space-2` | `0.5rem` (8px) | |
| `--space-3` | `0.75rem` (12px) | |
| `--space-4` | `1rem` (16px) | |
| `--space-5` | `1.5rem` (24px) | Grid gap |
| `--space-6` | `2rem` (32px) | |
| `--space-7` | `3rem` (48px) | |
| `--space-8` | `4rem` (64px) | |
| `--space-9` | `6rem` (96px) | |
| `--section-py` | `4.5rem` (72px); `3rem` (48px) below 768px | Vertical section padding |
| `--container-max` | `1140px` | Page container max width |
| `--container-pad` | `var(--space-4)` | Container side padding |
| `--radius-sm` | `8px` | Buttons, inputs |
| `--radius-md` | `12px` | Tiles, small panels |
| `--radius-lg` | `16px` | Cards |
| `--radius-pill` | `999px` | Chips, badges, pills |
| `--shadow-sm` | `0 1px 3px rgba(0, 0, 0, 0.08)` | Default card shadow |
| `--shadow-md` | `0 8px 24px rgba(0, 0, 0, 0.10)` | Hover shadow |
| `--transition-fast` | `150ms ease` | Color/border changes |
| `--transition-base` | `250ms ease` | Lift and transform |
| `--transition-slide` | `600ms ease` | Carousel slide movement |
| `--lift` | `-4px` | Hover lift distance |
| `--focus-outline` | `3px solid var(--color-focus)` | Focus outline (with `outline-offset: 2px`) |
| `--z-header` | `100` | Sticky header |
| `--z-dropdown` | `110` | Dropdown panels above the header |

Component size tokens:

| Token | Value |
|---|---|
| `--size-touch` | `2.75rem` (44px minimum tap target, default button height) |
| `--size-touch-lg` | `3rem` (48px, large CTA buttons) |
| `--size-icon-lg` | `2.5rem` (40px, pillar icons) |
| `--size-avatar` | `4rem` (64px, avatars and NGO logos) |
| `--size-logo-h` | `3rem` (48px, partner logo height inside marquee tiles) |
| `--size-icon-tile` | `3rem` (48px, icon tiles on the About page) |
| `--size-accent-bar` | `0.25rem` (4px, accent lines and card top bars) |
| `--ls-caps` | `0.06em` (letter spacing for uppercase labels) |
| `--marquee-duration` | `40s` (one full loop of the partner logo marquee) |

Breakpoints (literal values in media queries only): mobile below `768px`; tablet `768px` to `991px`; desktop `992px` and above; wide `1200px`.

## 1.5 Buttons (tokens-level rules)
Button classes are custom (not Bootstrap theme classes), prefixed `ga-btn`:

| Class | Look | Use |
|---|---|---|
| `ga-btn ga-btn--primary` | Green fill, white text | Main non-donation actions |
| `ga-btn ga-btn--donate` | Orange fill, dark text | Donate actions only |
| `ga-btn ga-btn--outline` | Transparent, green border and text; fills green on hover | "View NGO", "View all ...", secondary actions |
| `ga-btn ga-btn--link` | Text link, double-chevron optional | "Learn more" |
| `ga-btn ga-btn--light` | `--color-surface` fill, `--color-primary` text; hover `--color-primary-soft` | Buttons on dark surfaces (for example the footer) |
| `ga-btn ga-btn--google` | `--color-surface` fill, `1px solid var(--color-border)`, `--color-text` label, Google "G" mark; hover `--color-bg` | "Continue with Google" on Register and Login |

Shared button rules: minimum height `--size-touch`; `--radius-sm` (pill style where a component says so); text `--fs-base`, `--fw-medium`; hover uses the `*-dark` token; visible focus ring; disabled state is visually distinct and not clickable; a loading state (spinner) is shown while a form submits. Detailed per-page button copy is defined with each page.

## 1.6 Icons and Images
- Icons are inline SVG, single color (inherit `currentColor`), decorative icons `aria-hidden="true"`.
- Photos are provided by the owner; no stock assets without approval.
- Every content image has meaningful `alt`; decorative images use `alt=""`.
- Missing images use a neutral placeholder that preserves the layout ratio.

## 1.7 Bootstrap Mapping (inside `tokens.css`)
Map Bootstrap variables to Give-AID tokens so Bootstrap forms and grid pick up the brand:

```css
:root {
  --bs-body-font-family: var(--font-body);
  --bs-body-color: var(--color-text);
  --bs-body-bg: var(--color-bg);
  --bs-border-color: var(--color-border);
  --bs-link-color: var(--color-primary);
  --bs-link-hover-color: var(--color-primary-dark);
}
```

## 1.8 Reference `tokens.css`
```css
:root {
  /* Colors */
  --color-primary: #1F6F5C;
  --color-primary-dark: #165244;
  --color-primary-soft: #E8F3EF;
  --color-accent: #F28C28;
  --color-accent-dark: #D97A1A;
  --color-on-accent: #1A1A1A;
  --color-bg: #FAF8F3;
  --color-surface: #FFFFFF;
  --color-surface-dark: #12392F;
  --color-overlay: rgba(18, 22, 20, 0.88);
  --color-overlay-soft: rgba(18, 22, 20, 0.55);
  --color-text: #222222;
  --color-heading: #1F2A26;
  --color-text-muted: #5F6B66;
  --color-border: #E2DED3;
  --color-on-dark: #FFFFFF;
  --color-on-dark-muted: #C9D1CD;
  --color-border-on-dark: rgba(255, 255, 255, 0.2);
  --color-primary-on-dark: #4FB594;
  --color-success: #2E7D32;
  --color-warning: #9A5B00;
  --color-error: #C62828;
  --color-info: #1565C0;
  --color-focus: #1565C0;
  --color-focus-on-dark: #FFFFFF;

  /* Typography */
  --font-heading: "Poppins", system-ui, -apple-system, "Segoe UI", sans-serif;
  --font-body: "Inter", system-ui, -apple-system, "Segoe UI", sans-serif;
  --fs-xs: 0.75rem;
  --fs-sm: 0.875rem;
  --fs-base: 1rem;
  --fs-md: 1.125rem;
  --fs-lg: 1.25rem;
  --fs-xl: 1.5rem;
  --fs-2xl: clamp(1.625rem, 3vw, 2.25rem);
  --fs-3xl: clamp(2rem, 5vw, 3rem);
  --fs-body: var(--fs-base);
  --fs-small: var(--fs-sm);
  --fs-caption: var(--fs-xs);
  --fs-h1: var(--fs-3xl);
  --fs-h2: var(--fs-2xl);
  --fs-h3: var(--fs-lg);
  --fs-h4: var(--fs-md);
  --fw-regular: 400;
  --fw-medium: 500;
  --fw-semibold: 600;
  --fw-bold: 700;
  --lh-tight: 1.2;
  --lh-snug: 1.35;
  --lh-body: 1.6;

  /* Spacing and layout */
  --space-1: 0.25rem;
  --space-2: 0.5rem;
  --space-3: 0.75rem;
  --space-4: 1rem;
  --space-5: 1.5rem;
  --space-6: 2rem;
  --space-7: 3rem;
  --space-8: 4rem;
  --space-9: 6rem;
  --section-py: 4.5rem;
  --container-max: 1140px;
  --container-pad: var(--space-4);

  /* Shape, depth, motion */
  --radius-sm: 8px;
  --radius-md: 12px;
  --radius-lg: 16px;
  --radius-pill: 999px;
  --shadow-sm: 0 1px 3px rgba(0, 0, 0, 0.08);
  --shadow-md: 0 8px 24px rgba(0, 0, 0, 0.10);
  --transition-fast: 150ms ease;
  --transition-base: 250ms ease;
  --transition-slide: 600ms ease;
  --lift: -4px;
  --focus-outline: 3px solid var(--color-focus);
  --z-header: 100;
  --z-dropdown: 110;

  /* Component sizes */
  --size-touch: 2.75rem;
  --size-touch-lg: 3rem;
  --size-icon-lg: 2.5rem;
  --size-avatar: 4rem;
  --size-logo-h: 3rem;
  --size-icon-tile: 3rem;
  --size-accent-bar: 0.25rem;
  --ls-caps: 0.06em;
  --marquee-duration: 40s;
}

@media (max-width: 767.98px) {
  :root { --section-py: 3rem; }
}

@media (prefers-reduced-motion: reduce) {
  :root { --transition-fast: 0ms; --transition-base: 0ms; --transition-slide: 0ms; --lift: 0px; }
}
```

---

# 2. Shared Layout Files

Only these shared layout partials are created now. Reusable component partials (NGO Card, Cause Card, and so on) are created together with the section that uses them.

## 2.1 Public website
| File | Included in | Notes |
|---|---|---|
| `Views/Shared/_Navbar.cshtml` | `Views/Shared/_Layout.cshtml` | Added as `<partial name="_Navbar" />` |
| `Views/Shared/_Footer.cshtml` | `Views/Shared/_Layout.cshtml` | Added as `<partial name="_Footer" />` |

Layout order: skip link → `_Navbar` → `<main id="main">@RenderBody()</main>` → `_Footer`. Navbar and footer are never copied into individual pages.

## 2.2 Admin area (Admin layout only)
| File | Included in | Notes |
|---|---|---|
| `Areas/Admin/Views/Shared/_AdminSidebar.cshtml` | `Areas/Admin/Views/Shared/_AdminLayout.cshtml` | Admin navigation sidebar |
| `Areas/Admin/Views/Shared/_AdminFooter.cshtml` | `Areas/Admin/Views/Shared/_AdminLayout.cshtml` | Admin footer |

The Admin layout is set through the Admin area's `_ViewStart.cshtml`. The public `_Navbar` and `_Footer` must not appear in Admin pages, and the Admin sidebar/footer must not appear on public pages. Both layouts load the same `tokens.css`.

## 2.3 Design status of shared files
| Shared file | Status |
|---|---|
| Public Navbar | **Designed and approved** (see 2.4) |
| Public Footer | **Designed** (see 2.5; newsletter signup approved) |
| Admin Sidebar | **Designed** (see 8.2) |
| Admin Footer | **Designed** (see 8.2) |

## 2.4 Public Navbar (`_Navbar.cshtml`)

**Status:** Designed from the owner's reference (two-row header, centered menu, About Us panel). All decisions are approved (see "Approved" below).

### Overall behavior
- The header is **always at the top of the viewport** (`position: sticky; top: 0`) on every public page, above page content, with `z-index: var(--z-header)`.
- Surface: `--color-surface` background with a bottom border `--color-border`.
- Markup: a skip link ("Skip to main content") first, then `<header>`; the menu links sit inside `<nav aria-label="Main">`.
- The header uses the page container (`--container-max`).

### Desktop layout (992px and above): two rows

**Row 1: top bar** (vertically centered, space-between)
1. **Left:** Give-AID logo (icon plus "Give-" regular and "AID" semibold wordmark, `--color-primary`). Links to Home. The logo file is supplied by the owner; use the wordmark until it is added.
2. **Center-left:** two contact items in a row, muted text (`--color-text-muted`, `--fs-small`/`--fs-body`): email (mail icon, `mailto:` link) and phone (phone icon, `tel:` link). Icons are inline SVG, `aria-hidden`. Values come from the site contact details (Admin-editable Contact content), not hardcoded in the view.
3. **Right:** two pill buttons (`--radius-pill`, height `--size-touch`, `--fs-base`, `--fw-medium`):
   - **Login** (outline pill, `--color-primary` border and text; fills on hover). Shown to guests only.
   - **Donate Now** (`ga-btn--donate`: `--color-accent` fill, `--color-on-accent` text, label followed by a heart icon). Always visible. This is the single Donate entry in the header; it opens the Causes page (Section 6.10), the start of the donation flow; guests are asked to log in when they begin a donation and return through a safe local return URL.

A thin divider line (`--color-border`) separates Row 1 from Row 2.

**Row 2: menu links** (centered, single line)
Links, in this order (from the original requirement document; "Donate" is covered by the Donate Now button in Row 1 and is intentionally not repeated in the menu):

| # | Link | Notes |
|---|---|---|
| 1 | Home | |
| 2 | Help Centre | |
| 3 | About Us | Dropdown panel (below) |
| 4 | Our Partners | |
| 5 | Register | Guests only; hidden when signed in |

Link styling: `--fs-base`, `--color-text-muted` by default; hover/focus `--color-primary`; the current page uses `--color-primary`, `--fw-medium`, a 2px underline, and `aria-current="page"` (not color alone). Generous horizontal gap (`--space-7` approximately). The About Us label has a small chevron that rotates when open.

### About Us dropdown panel
- **Opening:** opens on pointer hover and also on click/Enter/Space of the About Us button and on keyboard focus; closes on Esc (focus returns to the button), outside click, and when the pointer or focus leaves (small close delay, about 150ms, to avoid flicker).
- The About Us label is a `<button>` with `aria-haspopup="true"`, `aria-expanded`, and `aria-controls`.
- **Panel:** positioned directly below the About Us link, horizontally centered on it and kept inside the viewport. `--color-surface` background, `1px solid var(--color-border)`, large rounded corners (`--radius-lg`), `--shadow-md`, padding `--space-5`, width about 600px, `z-index: var(--z-dropdown)`.
- **Layout:** two columns, items in row order, equal column gaps (`--space-6`), small row gap. With seven items the last cell stays empty (no placeholder).
- **Item:** a block link with a title (`--fs-base`, `--fw-medium`, `--color-heading`) and a one-line description below (`--fs-small`, `--color-text-muted`). Hover/focus: item background `--color-primary-soft` with `--radius-sm`, title `--color-primary`, visible focus outline.
- **Motion:** fade/slide using `--transition-fast`; none under reduced motion.

| Title | Description (approved copy) |
|---|---|
| What We Do | Our work and focus areas |
| Our Mission | Why Give-AID exists |
| Our Team | The people behind Give-AID |
| Career With Us | Join our team |
| Our Achievements | Milestones and impact |
| Our Supporters | People and partners who help |
| Read About Us | Our story in brief |

Link destinations resolve from implemented routes; do not guess route names.

### Signed-in state (default applied)
- Row 2: **Register** is hidden.
- Row 1: **Login** is replaced by a user menu button (circular avatar with the user's initial, or the first name). Its dropdown (same panel style, single column) contains **My Profile**, **My Donations**, **My Programs**, **Invite Friends**, **My Queries**, and **Logout** (POST with anti-forgery token), matching the account navigation in Section 7.1. Admin users also see **Admin Panel**.
- **Donate Now** remains.

### Tablet and mobile (below 992px, assumption)
- Single compact row (height about 56px): logo left; **Donate Now** (compact pill) and a hamburger button (at least `--size-touch` tap target) at the right.
- Contact items and Row 2 are hidden from the bar. The hamburger opens a full-width panel below the header: the five links stacked (each row at least `--size-touch-lg` high), About Us as an accordion (single-column list of the seven titles), then the Login button (guests) or the user menu items (signed-in), and the email and phone at the bottom.
- The panel scrolls inside the viewport if tall; it closes on Esc, outside tap, or link tap. The hamburger has `aria-label`, `aria-expanded`, and `aria-controls`.

### Explicitly not included
Language selector, "Be a Sponsor" button or link, cart icon, WhatsApp number, and the reference's Services, Media, Contact Us, Bank Details, and Donor Dashboard links.

### Accessibility
- Skip link visible on focus; landmarks (`header`, `nav`); all interactive targets at least `--size-touch`.
- Keyboard: Tab order follows visual order; Enter/Space opens the About Us panel; Esc closes it.
- Visible focus ring (`--focus-outline`, offset 2px) on every control.
- Contrast of every link and button state is verified against its background.

### Decisions recorded
- "Donate" is **not** a menu link; only the Donate Now button is used (owner decision).
- Signed-in menu style: no preference given, so the default above (circular avatar with initial plus dropdown) applies until changed.

### Approved
1. The mobile and tablet panel behavior above is approved.
2. Contact details (email and phone) come from the Admin-editable contact details (`SiteContact`, Section 8.9) and the phone number is shown.

## 2.5 Public Footer (`_Footer.cshtml`)

**Status:** Designed from the owner's answers (dark green background, four columns, newsletter signup). The newsletter feature itself is **not approved for implementation** (see "Newsletter signup" below).

### Overall
- `<footer>` landmark at the end of every public page, outside `<main>`.
- Background `--color-surface-dark` (same dark green as the Mission section); all text uses the on-dark tokens (`--color-on-dark`, `--color-on-dark-muted`, `--color-primary-on-dark`).
- Content sits inside the page container (`--container-max`); vertical padding uses `--space-7`/`--space-8`. Dividers use `--color-border-on-dark`.
- Order, top to bottom: newsletter band, four columns, bottom bar.

### Newsletter band (top)
- Desktop: one row, space-between. Left: heading ("Stay in touch", `h2`, `--fs-xl`, `--fw-medium`) with a one-line description beneath (`--fs-body`, `--color-on-dark-muted`). Right: a form row with an email field and a **Subscribe** button.
- Field: `--color-surface` background, dark text, `--radius-pill`, height `--size-touch-lg`, visible or visually hidden `<label>` ("Email address"), placeholder text only as a hint.
- Button: `ga-btn ga-btn--light` (new variant for dark surfaces: `--color-surface` fill, `--color-primary` text, hover `--color-primary-soft`), pill shape, same height as the field. Orange is reserved for Donate actions.
- States: default, focus (`--focus-outline` using `--color-focus-on-dark`), inline error under the field ("Enter a valid email address", `aria-live="polite"`), success message replacing the form ("Thank you for subscribing."), and a loading/disabled state on the button while submitting. Color is never the only indicator (add icon or text).
- Mobile: heading and description stack above the form; field above button, both full width.
- A divider (`--color-border-on-dark`) separates the band from the columns.

### Four columns
Desktop columns (brand column slightly wider), equal gaps `--space-6`:

| # | Column | Content |
|---|---|---|
| 1 | Brand | Give-AID wordmark in on-dark color (logo file supplied by the owner), plus a short description (approved copy: "Give-AID brings partner NGOs together so helping people in need is simple and transparent.") |
| 2 | About Us | Links: What We Do, Our Mission, Our Team, Career With Us, Our Achievements, Our Supporters, Read About Us (same destinations as the navbar dropdown, titles only) |
| 3 | Explore | Links: NGOs, Programmes, Gallery, Our Partners, Help Centre, Contact Us |
| 4 | Contact | Address, email (`mailto:`), phone (`tel:`), office hours; each line has a small inline-SVG icon in `--color-primary-on-dark` (`aria-hidden`) |

- Column headings are `h2` (`--fs-body`, `--fw-medium`, `--color-on-dark`, `--font-heading`); links are `--fs-small`, `--color-on-dark-muted`, with generous vertical spacing; link hover/focus switches to `--color-on-dark` with an underline (not color alone).
- Contact details come from the same site contact content as the navbar (Admin-editable); they are not hardcoded in the view.
- The About Us and Explore lists are wrapped in `<nav aria-label="...">` landmarks with distinct labels.
- No social media icons (none requested).

### Bottom bar
- A divider above; one line: "© {current year} Give-AID. All rights reserved." (`--fs-small`, `--color-on-dark-muted`); the year is produced server-side.
- A trust line for the academic demo: "Demo project: donations on this site are for testing only." (approved)

### Responsive
- Desktop (992px and above): newsletter row plus four columns.
- Tablet (768px to 991px): columns become two by two.
- Mobile (below 768px): single column; the newsletter form stacks; link rows keep at least `--size-touch` tap height.

### Newsletter signup (approved)
- The band is rendered on every public page. The form posts the email address only (POST with anti-forgery) to the newsletter service.
- Server-side validation; an address that is already subscribed shows the same success message (no information is revealed). Spam protection: a honeypot field and a limit of 5 attempts per hour per IP address.
- On success the address is stored, and a short welcome email with an unsubscribe link is sent through the email service (an email failure does not undo the subscription and is logged safely).
- Messages: success "Thank you for subscribing. A confirmation email is on its way."; invalid email "Enter a valid email address."; limit reached "Too many attempts. Please try again later."
- The unsubscribe link opens the confirmation page described in Section 6.15. No bulk campaign sending is built now; subscribers are stored and shown to the Admin (Section 8.17).

### Accessibility
- Landmarks (`footer`, labeled `nav` regions); contrast of every on-dark text and link state is verified against `--color-surface-dark`.
- Visible focus ring on dark surfaces; all links and buttons at least `--size-touch`.
- Form field has a programmatic label; errors and success are announced politely.

### Approved decisions
1. Newsletter signup is approved and rendered (see above).
2. The demo trust line is shown in the bottom bar.
3. The brand description copy and office hours text are approved as written (office hours come from the contact details).

---

# 3. Home Page Order

1. Shared public navbar (`_Navbar`), designed in Section 2.4
2. Hero (mosaic) (Section 4)
3. Welcome / About introduction (Section 4)
4. Featured Causes
5. What We Do / Mission Pillars
6. Partner NGOs
7. Our Programmes
8. Testimonials
9. Gallery (Section 4)
10. Partners (corporate logo marquee) (Section 4)
11. Closing CTA (Section 4)
12. Shared public footer (`_Footer`), designed in Section 2.5

**Statistics is removed.** Do not add a standalone statistics strip. The Raised, Causes, and Programmes figures inside an NGO Card remain part of that component.

Home sections below use the tokens in Section 1 only (where a section says "approved token", it means a token from Section 1).

# 4. Home Sections

## Hero (Mosaic)

**Status:** Approved (8 October 2026). The mosaic layout, copy, and the two buttons (Donate Now and Learn More) are approved as designed; the four photos are supplied by the owner.

### Placement
First section of Home, directly below the shared navbar. Background `--color-bg`; vertical padding `--section-py`. This section contains the page's only `h1`.

### Desktop layout (992px and above)
- Two equal columns inside the page container, vertically centered, column gap `--space-7`.
- **Left: text block** (left aligned), top to bottom:
  1. Eyebrow pill badge (approved copy: "Partner NGOs, one platform"): `--color-primary-soft` background, `--color-primary-dark` text, `--radius-pill`, `--fs-small`.
  2. `h1` on two lines (approved copy: "Give hope. Change lives."): `--font-heading`, `--fs-h1`, `--fw-medium`, `--lh-tight`, `--color-heading`.
  3. Description, one or two lines (approved copy: "Discover partner NGOs, choose a cause you care about and donate in a few simple steps."): `--fs-md`, `--color-text-muted`, max width about 480px.
  4. Button row, gap `--space-3`:
     - **Donate Now**: `ga-btn--donate`, large (height `--size-touch-lg`), pill shape, label followed by a heart icon. Goes to the donation flow; guests are sent to Login and return through a safe local return URL.
     - **Learn More**: `ga-btn--outline`, same size and shape, label followed by a double-chevron icon. Goes to the About Us page (Read About Us).
  - Spacing: badge to heading medium, heading to description medium, description to buttons large.
- **Right: photo mosaic**, four photo tiles in a staggered two-column arrangement:
  - Column 1 (top aligned): a tall tile, then a shorter tile below it.
  - Column 2 (offset downward by about `--space-7`): a shorter tile, then a tall tile.
  - Gap `--space-4`; radius `--radius-lg`; images `object-fit: cover`; no text, captions, or overlays on photos; no shadows.
  - Approximate heights at desktop: 300, 180 (column 1) and 200, 280 (column 2); keep column heights nearly equal so the mosaic reads as one block.

### Responsive
- Tablet (768px to 991px): one column; text block first, mosaic below at full container width with smaller tile heights; text left aligned.
- Mobile (below 768px): one column; heading uses the fluid `--fs-h1`; both buttons stack full width (Donate Now first); mosaic below as a two-column staggered grid with smaller heights and `--space-3` gaps.

### Images
- Owner-supplied files under `wwwroot/images/hero/` (four photos). No stock substitutes without approval.
- Each photo has meaningful `alt` text describing what it shows (or `alt=""` if purely decorative); explicit `width` and `height` to avoid layout shift.
- The first (largest) photo is loaded eagerly; the others may be lazy-loaded.
- Missing photo: neutral `--color-primary-soft` placeholder tile preserving its height.

### Content and behavior
- Heading, description, and badge are static marketing copy in the view; photos are static owner assets (not database content).
- No slider, autoplay, parallax, or scroll animation. Button hover uses the standard button states.

### Accessibility
- One `h1` for the page; buttons are real links/buttons with visible labels; focus ring on each.
- Text and button contrast verified on `--color-bg`.
- Mosaic photos must not carry essential text.

### Approved decisions
1. Heading, description, and badge copy are approved as written.
2. The four hero photos and their alt text are supplied by the owner.
3. The staggered mosaic arrangement is approved.

## Welcome (About Introduction)

**Status:** Layout approved by the owner (photo collage left, text right, two progress bars). Heading, paragraph, and label copy are approved.

### Placement
Directly after the Hero and before Featured Causes. Background `--color-bg`; vertical padding `--section-py`. An optional very faint decorative geometric pattern behind the section is allowed only if it is CSS/inline SVG, `aria-hidden`, and light enough not to reduce text contrast; it is not required.

### Desktop layout (992px and above)
Two columns inside the page container, vertically centered: left collage about 5/12, right text about 7/12, column gap `--space-7`.

**Left: photo collage** (a `position: relative` container so layers overlap; fixed container height with the layers below):
1. **Main photo:** portrait orientation (about 4:5), aligned to the right edge of the column, `object-fit: cover`, radius `--radius-md`.
2. **Offset frame block:** a solid rectangle in `--color-primary` placed behind the main photo, extending beyond its top-left corner by about `--space-5` upward and leftward. Width about 70% and height about 55% of the main photo. Decorative: no text, no border, `aria-hidden`; stacked below the main photo.
3. **Secondary photo:** landscape (about 4:3), width about 55% of the main photo, overlapping the main photo's bottom-left corner and extending past it to the left and slightly below. Stacked above the main photo, radius `--radius-md`, with a `--space-1` border in `--color-surface` so it separates cleanly from the main photo.

**Right: text column** (left aligned), top to bottom:
1. Eyebrow: one short line (approved copy: "Welcome to Give-AID"), `--fs-body`, `--color-primary`, `--fw-medium`.
2. Heading `h2` on two lines (approved copy: "Helping each other / can make the world better"), `--font-heading`, `--fs-h2`, `--lh-tight`, `--color-heading`. Break after "each other" on desktop only.
3. Paragraph of about three lines (approved copy: "Give-AID brings partner NGOs together on one platform. Choose a cause, see where your help goes and follow the programmes it supports."), `--fs-body`, `--color-text-muted`, max width about 60 to 65 characters.
4. Two progress blocks, stacked with a small gap:
   - **Funding goal reached**
   - **Programmes completed**
   Each block: a label above (`--fs-small`, `--fw-medium`, `--color-primary`) and a full-width bar below: track `--color-border`, fill `--color-primary`, pill shape (`--radius-pill`), height about `--space-5`, percentage text centered inside the fill (`--fs-caption`, `--fw-medium`, `--color-on-dark`). If the fill is below about 15%, show the percentage outside the bar (to the right of the track) so the text never clips.
5. CTA: **Learn more**, `ga-btn--primary`, pill shape, label followed by a double-chevron icon (inline SVG). Goes to About Us (What We Do). Larger gap above the button than between the bars.

### Data rules (progress bars)
- Values are computed on the server and passed through the Home ViewModel; they are never hardcoded and JavaScript does not calculate them.
- **Funding goal reached:** sum of raised amounts of active causes (belonging to active NGOs) divided by the sum of their target amounts. Raised amounts come from successful donations.
- **Programmes completed:** completed active programmes (belonging to active NGOs) divided by all active programmes.
- Each percentage is rounded and clamped to 0 to 100; a zero denominator shows 0%. The section is never hidden because of empty data.
- A short text alternative states the real values, for example "38% of the funding goal reached".

### Responsive
- Tablet (768px to 991px): one column; collage first (centered, limited width), then text left aligned; bars and button full width of the text column.
- Mobile (below 768px): one column; the collage fills the width with the same overlap, smaller frame offset (about `--space-3`) so nothing leaves the screen; heading uses the fluid heading size and no forced line break; bars full width; button left aligned.

### Images
- Owner-supplied: `wwwroot/images/welcome/about-main.jpg` and `wwwroot/images/welcome/about-secondary.jpg`. No stock substitutes without approval.
- Meaningful `alt` text; explicit `width` and `height`; lazy loading (the section is below the fold).
- Missing image: neutral `--color-primary-soft` placeholder preserving the ratio.

### Accessibility
- Progress bars use `role="progressbar"` with `aria-valuenow`, `aria-valuemin="0"`, `aria-valuemax="100"` and `aria-labelledby` pointing to their label.
- Percentage text contrast on the fill is at least 4.5:1 (checked for `--color-on-dark` on `--color-primary`).
- Frame block and pattern are `aria-hidden`; no motion except an optional width transition that respects reduced motion.

### Approved decisions
1. Eyebrow, heading, and paragraph copy are approved as written.
2. The two photos and their alt text are supplied by the owner.
3. The optional background pattern is not used.

## Featured Causes

**Position:** After Welcome / About introduction and before What We Do.

### Section Header

- Center the header with generous vertical section padding.
- Eyebrow: `Help the people`.
- Section heading: `<h2>Be the reason of someone's smile</h2>`.
- Use a medium approved gap between header and card grid.

### Responsive Grid

Within the page container:

- Desktop, 992px and above: three equal columns.
- Tablet, 768px to 991px: two columns.
- Mobile, below 768px: one full-width column.
- Use equal approved gaps.
- Display three cards by default.
- With one or two cards, start at the left; do not center the cards.
- Center a `View all causes` link/button below the grid. Resolve its actual destination from implemented routes; do not guess a route name.

Cards within the same grid row must be equal height. Use flex-column composition so the amount/action area remains aligned at the bottom.

### Cause Card

1. **Image:** Full card width, approximately 2:1 aspect ratio, `object-fit: cover`, rounded only at the card's top corners.
2. **Content panel:** Surface panel overlapping the image upward by approximately 20–24px, with rounded top corners and comfortable approved padding approximately equivalent to 16–20px.
3. **Category:** Left-aligned text pill, such as Medical, Food, or Education. It must not communicate category through color only.
4. **Title:** `<h3>`, maximum two lines, ellipsis after line clamp.
5. **Description:** Actual short cause description, maximum three lines; never lorem ipsum.
6. **Progress:** Full panel-width, thin pill track approximately 16–18px high. Fill reflects raised divided by goal.
7. **Amounts:** One space-between row. Left shows raised amount plus `Raised`; right shows goal amount plus `Goal`.
8. **Donate action:** Present on every card, below the amount row. It may be full width or consistently left-aligned; exact width remains an implementation/design review choice.

Use currency format such as `Rs. 185,000`, never `$`.

### Progress Text and Semantics

- Fill percentage equals the supplied calculated percentage.
- If fill is greater than 15%, show the percentage inside the fill only when there is adequate room and at least 4.5:1 contrast.
- If fill is 15% or less, place the percentage outside at the bar's right side or alongside the amount row so it cannot be clipped.
- Do not enlarge fill width merely to fit the text.
- Provide `role="progressbar"`, `aria-valuenow`, `aria-valuemin="0"`, `aria-valuemax="100"`, and `aria-label="{cause title}: {percentage}% of goal raised"`.

### Interaction and Accessibility

- The non-action card area links to Cause Details using valid semantic stretched-link structure.
- Donate is a separate action with a distinct focus state and donation destination; do not nest a button or anchor inside another anchor.
- Keep the Donate action above any stretched-link overlay.
- On hover, lift the card approximately 4px and use approved hover shadow/transition duration.
- Under reduced motion, remove lift and transition movement.
- Make keyboard focus visible on the card-details link and Donate action.
- Use meaningful cause-image alt text.
- Preserve `h2` section heading and `h3` cause-title hierarchy.

### Visual Edge States

- No active cards: keep header and show `No active causes right now. Please check back soon.`
- Missing image: use an approved neutral placeholder while preserving the image area and card layout.
- Long titles/descriptions: use stated line clamps without breaking equal-height composition.

## What We Do / Mission Pillars

**Position:** After Featured Causes and before Partner NGOs.

### Background and Container

- Use a full-bleed dark section with an inner page container.
- Owner-supplied background asset path: `wwwroot/images/mission-bg.jpg`.
- Use `background-size: cover` and `background-position: center`.
- Add a full-cover dark overlay so the image appears only as subtle texture and text remains readable.
- Do not use `background-attachment: fixed`, parallax, or motion background effects.
- Treat image as decorative: CSS background, or an empty-alt/`aria-hidden` image.
- If recognizable children appear, use only an asset with clear permission/license.
- If the asset is missing, use the approved dark-surface fallback without showing a broken image.
- Use generous vertical padding, approximately 72px on desktop and 48px on mobile, resolved through approved spacing tokens.

### Header

- Centered eyebrow: `What we do`.
- `<h2>A mission to make giving simple</h2>`.
- Large approved gap from header to pillars.

### Pillar Layout

- Desktop, 992px and above: three equal columns in one row.
- Tablet, 768px to 991px: retain three columns with compact padding/copy.
- Mobile, below 768px: one stacked column at a time.
- On desktop/tablet, use thin decorative vertical dividers between columns only. Dividers match pillar-content height, not overall section height; no outer-edge dividers.
- On mobile, replace vertical dividers with horizontal dividers between pillars.

Each center-aligned pillar uses equal-height flex-column composition:

1. Approximately 40px single-color inline SVG icon, `aria-hidden`.
2. One-line `<h3>` title.
3. Description clamped to three lines, centered, maximum width approximately 280px.
4. `Learn more` link followed by decorative inline SVG double-chevron. Use a larger approved gap after description and `margin-top: auto` so links align horizontally.

### Pillar Content

| Pillar | Icon | Requested link |
|---|---|---|
| Health care | Heart with pulse | `/Causes?category=Health+Care` |
| Food and shelter | Food/meal | `/Causes?category=Children+Welfare` |
| Education support | Graduation cap | `/Causes?category=Education` |

If category-filter routes are not implemented, use `/Causes`. Do not invent final routing behavior. Short marketing descriptions can be static; content-management editing is a separate feature.

### Interaction and Accessibility

- No card lift or animation.
- Learn-more hover/focus may underline or use an approved color change.
- Section uses `aria-labelledby` pointing to its H2.
- Every Learn-more link has a unique accessible name, for example `Learn more about Health care`.
- Icons and dividers are `aria-hidden`.
- Ensure text over overlay meets at least 4.5:1 contrast.
- Keyboard focus remains clear against the dark background.

## Partner NGOs

**Position:** After What We Do and before Our Programmes.

Home displays three NGO Cards. The same reusable NGO Card is used on the NGO listing page. The section header and listing action are defined below.

- Home: three selected cards, subject to approved data selection.
- Listing: three columns desktop, two tablet, one mobile.

### Section header and action (final)
- Header row, left aligned on desktop: eyebrow "Our partner NGOs" (`--fs-body`, `--color-primary`, `--fw-medium`), `h2` "Organisations doing the work" (`--fs-h2`, `--color-heading`), and a one-line subtitle ("Welfare organisations working with Give-AID.", `--fs-md`, `--color-text-muted`). On mobile the header is centered.
- Listing action: on desktop a "View all NGOs" link with a double-chevron icon (`--color-primary`, `--fw-medium`) at the right end of the header row; on tablet and mobile an outline pill button "View all NGOs" (`ga-btn--outline`) centered below the cards. Both open the NGO listing page (Section 6.6).
- Background `--color-surface`. Tablet: two columns (the third card wraps below); mobile: one column. If fewer than three active NGOs exist, show what exists left aligned; if none, hide the section.
- Cards use equal height and equal approved gaps.

## Our Programmes

**Position:** After Partner NGOs and before Testimonials.

### Header

Centered content:

1. Pill badge: `Our initiatives`.
2. `<h2>Our Programmes</h2>`.
3. Two-line centered description, maximum width approximately 620px (approved copy: "Welfare drives, camps and training programmes run by our partner NGOs. Join an upcoming one or see what we have already achieved.").
4. Medium approved gap before filter chips.

### Filters

- Centered single chip row: All, Health care, Education, Children welfare, Women, Elderly care.
- Chips are pill-shaped; active state is filled and inactive state outlined, using existing tokens.
- On mobile, chips stay in a single horizontally scrollable row; do not wrap.
- Use buttons with `aria-pressed` and keyboard operation.
- Use a large approved gap between chips and tile grid.

### Tile Grid

- Desktop, 992px and above: four columns and up to two rows (eight tiles maximum).
- Tablet, 768px to 991px: three columns.
- Mobile, below 768px: two columns.
- Use equal approved gaps; do not add fake tiles to fill a row.

Each tile:

- Uses approximately 4:3 ratio, approved rounded corners, and cover image.
- Shows a small status chip at top-left: a date for upcoming programmes or `Completed` for completed programmes.
- Shows centered white/surface pill label at bottom, with a one-line programme name. Clamp/ellipsis long names; maximum width approximately 86% of tile width.
- Is a semantic link to Programme Details through a valid stretched-link pattern.
- Has accessible name `{programme name}, {date or Completed}`.
- Uses meaningful image alt text when content-bearing; use empty alt when decorative.
- Has subtle hover/focus lift **or** image zoom, chosen consistently. Remove movement under reduced motion and retain a clear focus ring.

### Footer and States

- Center an outline `View all programmes` action with decorative chevrons below the grid.
- Owner-supplied image directory: `wwwroot/images/programmes/`.
- Missing image: neutral placeholder tile preserving ratio.
- Empty filtered result: `No programmes in this category yet.`

Filtering is required, but its data scope must be defined outside this document before implementation: filtering only loaded Home records and filtering the entire catalogue produce different results.

## Testimonials

**Position:** After Our Programmes and before Gallery.

Avatar images are owner supplied under `wwwroot/images/testimonials/`. Testimonial content is dynamic; do not fabricate reviews.

### Desktop Layout

At 992px and above, place a vertically centered two-part row within the page container:

- Left: approximately one-third-width, left-aligned intro.
- Right: approximately two-thirds-width carousel.
- Use generous vertical padding and a clear approved gap between sides.

Left intro:

- Eyebrow: `Our testimonials`.
- `<h2>Don't believe us? See what people say</h2>`, maximum two lines.

### Carousel and Controls

- Show two equal-width cards at a time on desktop, separated by an approved gap.
- Use native horizontal scrolling with CSS `overflow-x` and `scroll-snap-type: x mandatory`; no carousel library/package.
- Beneath cards, aligned to carousel left edge, place circular **Previous** then **Next** buttons. Their order must not be reversed.
- Buttons have at least 44px touch target, small gap between them, and medium gap from cards.
- Each button moves exactly one card stride, not a two-card page.
- No loop and no autoplay.
- Disable Previous at first position and Next at final valid scroll position; use native `disabled` and/or `aria-disabled` with clear visual styling.
- Swipe/manual touch scrolling remains available.
- Smooth programmatic scroll is allowed; under reduced motion it must be instant.

### Testimonial Card

1. Comfortable top padding and quote text clamped to five lines.
2. Bottom-pinned author row after appropriate gap.
3. Approximately 64px circular avatar at the left.
4. Small circular quote-mark badge overlaps avatar's right edge. Quote icon is inline SVG and `aria-hidden`.
5. To avatar's right: bold one-line author name, then one-line smaller role or organization.
6. Equal-height flex-column cards using approved card radius.
7. Cards are not clickable and have no hover animation.

### Accessibility

- Section uses `aria-labelledby` pointing to H2.
- Carousel has an accessible `Testimonials` label.
- Controls have accessible names `Previous testimonial` and `Next testimonial`.
- Decorative quote icons are hidden from assistive technology.
- Avatar alt is meaningful only if the image adds information; otherwise use empty alt.
- Ensure visible keyboard focus on controls.

### Responsive and edge states (final)
- **Desktop (992px and above):** intro on the left, two cards visible on the right, controls below the cards (as above).
- **Tablet (768px to 991px):** the intro sits above the carousel (left aligned); the carousel fills the container width and shows one card per view on narrower tablets and two on wider ones; Previous and Next controls sit below the cards, left aligned.
- **Mobile (below 768px):** intro on top, one card per view with swipe (CSS scroll-snap), Previous and Next buttons centered below the card with a "1 / N" text indicator; controls are at least `--size-touch`.
- **Two cards:** both are visible on desktop and no controls are shown; on mobile controls appear because only one card fits.
- **One card:** a single card, no controls. **No testimonials:** the whole section is hidden; never render an empty carousel or fabricated testimonials.
- Previous is disabled at the start and Next at the end (no looping); disabled controls are visibly dimmed and use `aria-disabled`. No autoplay, and no hover animation on cards.
- Testimonials are entered and ordered by the Admin (Section 8.16); there is no public submission, and nothing is shown unless the Admin has published it. Quotes are limited to about 220 characters.

## Gallery (Masonry)

**Status:** Layout approved by the owner (masonry, no captions, every photo links to the Gallery page). The section header copy and the section-footer button are approved.

### Placement
After Testimonials and before the corporate Partners section. Background `--color-surface`; vertical padding `--section-py`.

### Header (centered)
- Eyebrow: one short line (approved copy: "Our gallery"), `--fs-body`, `--color-primary`, `--fw-medium`.
- Heading `h2` (approved copy: "Moments from the field"), `--font-heading`, `--fs-h2`, `--color-heading`.
- Header to grid: medium gap.

### Masonry grid
- Photos keep their own aspect ratios, so tiles have different heights (masonry).
- Desktop (992px and above): 4 columns. Tablet (768px to 991px): 3 columns. Mobile (below 768px): 2 columns.
- Build it with CSS only (multi-column layout or equivalent) and no third-party masonry library or new package. Items must not split across columns (`break-inside: avoid`). Reading order follows the column flow; it is acceptable that DOM order runs top to bottom per column.
- Gap `--space-4` in both directions; tiles use `--radius-md`; images `width: 100%`, `height: auto`, `object-fit: cover` inside the tile.
- **No captions, overlays, badges, or text on photos.**

### Photo behavior
- **Every photo is a link to the Gallery page.** The whole tile is the link (not a nested element inside a card).
- Hover: the image scales slightly (about 3%) inside its clipped tile using `--transition-base`; no shadow or overlay. Under reduced motion there is no scaling.
- Keyboard focus: visible `--focus-outline` around the tile (offset so it is not clipped).
- Cursor shows the pointer.

### Section footer
- Centered outline pill button "View gallery" (`ga-btn--outline`, large, double-chevron icon) linking to the Gallery page. Included for consistency with other sections and for keyboard and screen-reader users (approved).

### Data rules
- Photos are Admin-managed gallery items (uploaded through the Admin gallery module); none are hardcoded in the view.
- Show the latest 8 items by upload date, newest first.
- The stored caption (if any) is used only as the image `alt` text, never displayed. If an item has no caption, use a generic alt such as "Photo from a Give-AID programme".
- Missing or broken image file: skip that item rather than rendering a blank tile.
- Empty state: keep the header and show a short message ("No photos yet. Please check back soon."); do not leave a blank section.

### Images
- Admin uploads under `wwwroot/uploads/gallery/` (paths from the database).
- `loading="lazy"` (below the fold); include `width` and `height` attributes when the stored dimensions are known so layout does not jump.

### Accessibility
- Each photo link's accessible name comes from the image `alt`; links with the same destination are acceptable but alt text should differ per photo where captions exist.
- Focus order follows DOM order; tap targets are the whole tile.
- No information is conveyed by the photos alone.

### Approved decisions
1. The eyebrow and heading copy are approved.
2. The "View gallery" button is kept.
3. Eight photos are shown on Home.

## Corporate Partners (Logo Marquee)

**Status:** Layout approved by the owner (auto-scrolling marquee, logos always in their original colors, logos not clickable). Header copy and the pause control are approved.

### Placement
After Gallery and before the Closing CTA. Background `--color-bg`; vertical padding `--section-py`. These are corporate Partners (Section 7.4 of the PRD), not the Partner NGOs section.

### Header (centered)
- Eyebrow (approved copy: "Our partners"), `--fs-body`, `--color-primary`, `--fw-medium`.
- Heading `h2` (approved copy: "Companies that support our mission"), `--font-heading`, `--fs-h2`, `--color-heading`.

### Logo tiles
- Each partner logo sits in a uniform tile: `--color-surface` background, `1px solid var(--color-border)`, `--radius-md`, internal padding `--space-3` to `--space-4`; all tiles share one width and height.
- The logo image is shown in its **original colors** (no grayscale or filters), `object-fit: contain`, height `--size-logo-h`, centered in the tile.
- **Logos are not clickable**: no links, no hover effect, not focusable. The partner website URL is not used in this section.
- Gap between tiles: `--space-5`.

### Marquee behavior
- A single row scrolls slowly from right to left in a continuous loop (CSS animation on a track; the logo set is rendered twice for a seamless loop and the duplicate set is `aria-hidden="true"`).
- Speed is slow and constant (`--marquee-duration` for one full loop), linear easing. Left and right edges fade softly (CSS mask) so logos do not appear to cut off abruptly; the fade is decorative.
- The animation pauses while the pointer is over the marquee.
- **Pause/Play button** (icon button, at least `--size-touch`, centered below the row; added so moving content can be stopped): toggles the animation, has an accessible name that changes ("Pause partner logos" / "Play partner logos") and `aria-pressed`. This needs only a few lines of vanilla JavaScript; no library.
- **Reduced motion:** with `prefers-reduced-motion: reduce` there is no animation; the logos display as a centered, wrapping static row, the duplicate set and the pause button are not rendered.
- **Few logos:** if there are fewer than 6 partners the section shows a centered, wrapping static row (no animation, no duplicate set, no pause button).

### Data rules
- Partners come from the Admin Partners module (corporate partners); none are hardcoded in the view.
- Show active partners only if a status exists; skip any partner without a usable logo file rather than rendering a blank tile.
- Order is stable (alphabetical by name unless an explicit order field is later approved).
- If there are no partners, hide the whole section (no empty strip).
- Logo `alt` text is the partner name.

### Responsive
- Desktop (992px and above): tile height about 5rem; logo height `--size-logo-h`.
- Mobile (below 768px): smaller tiles and logo height (about 3rem tile height, 2rem logo); same slow scroll; the pause button stays at least `--size-touch`.

### Images
- Admin uploads under `wwwroot/uploads/partners/` (paths from the database). Upload validation follows RULES Section 14.

### Accessibility
- The pause control satisfies the requirement that moving content can be paused; no flashing; motion stays slow.
- The marquee is a decorative-looking list but still exposes partner names through `alt`; the duplicate set is hidden from assistive technology.
- Pause button has visible focus ring and an accessible name.

### Approved decisions
1. The header copy is approved.
2. The pause button is kept.
3. Logos are ordered alphabetically by partner name.

## Closing CTA

**Status:** Approved (8 October 2026). Uses the reusable CTA Band component that is also used at the end of the About Us page (Section 6.1).

### Placement
After the Corporate Partners section and directly before the shared `_Footer`. This is the last Home section.

### Layout
- Full-width band: background `--color-surface-dark` with an owner-supplied photo behind it (`wwwroot/images/home/closing-cta-bg.jpg`) dimmed by `--color-overlay`; vertical padding `--section-py`. The photo is decorative (`alt=""` or CSS background); no parallax or fixed attachment.
- Centered content, max width about 720px:
  1. `h2` (approved copy: "Your small help can change a life"): `--font-heading`, `--fs-h2`, `--color-on-dark`.
  2. One or two lines (approved copy: "Pick a cause, choose an amount and donate in a few simple steps."): `--fs-md`, `--color-on-dark-muted`.
  3. Two buttons in a row, gap `--space-3`: **Donate Now** (`ga-btn--donate`, large, pill, heart icon; opens the Causes page, Section 6.10) and **Explore causes** (`ga-btn--light`, large, pill; also opens the Causes page filtered to nothing).
- No social icons and no newsletter band here (the footer owns the newsletter, which is not yet approved).

### Responsive and accessibility
- Desktop and tablet: buttons side by side. Mobile: buttons stack, full width, Donate Now first.
- Heading is an `h2`; text contrast on the dimmed photo is at least 4.5:1; buttons keep visible focus rings (`--color-focus-on-dark`).

### CTA Band component (shared rules)
| Use | Content |
|---|---|
| Home Closing CTA | Heading, line, Donate Now and Explore causes |
| About Us (Section 6.1) | Heading, paragraph, Donate Now |
| Help Centre and Contact Us (Sections 6.2 and 6.3) | Heading, line, and the Query Form card |

All variants share the dark surface, centered text, token colors, and padding.

### Approved decisions
1. The copy is approved and the closing photo is supplied by the owner.
2. Both buttons (Donate Now and Explore causes) are kept.

# 5. Reusable Components

## NGO Card

**Use:** Home Partner NGOs section and NGO listing page.

### Responsive Use

- Home: three cards, subject to approved selection logic.
- Listing: three columns desktop, two tablet, one mobile.
- All cards in the same row are equal height.

### Card Structure

1. **Cover image:** Full width, approximately 16:7 ratio, `object-fit: cover`, approved rounded top corners.
2. **Registration badge:** Top-right pill with icon and text `Registered NGO`. Display only when registration number exists.
3. **Logo:** Bottom-left 64px circular logo overlapping cover/body by approximately half its height, with approved white/surface ring.
4. **Body:** Approved padding approximately equivalent to 20px, with additional top breathing room for logo overlap.
5. **Name:** `<h3>`, one line, ellipsis for overflow.
6. **Location:** Map-pin icon plus city/province in small muted text.
7. **Description:** Maximum two lines.
8. **Cause chips:** Maximum two visible category chips; remaining distinct categories become `+N`.
9. **Statistics:** Top-bordered row with three equal columns and thin dividers: Raised, Causes, Programmes.
10. **CTA:** Full-width outline `View NGO` action followed by decorative double-chevron, pinned to card bottom with `margin-top: auto`.

Format amount as `Rs. 305,000`; show `Rs. 0` and `0` for zero values.

### States and Accessibility

- Default: approved neutral border.
- Hover/focus-within: lift approximately 4–6px, primary border, and filled CTA with contrasting text. Use an approved 150–250ms transition; no lift/motion under reduced motion.
- The card target must be one valid semantic link. It can be styled as the full-width View NGO control and support the card's stretched-link behavior; do not create nested links.
- Accessible action name: `View {NGO name}`; card context exposes NGO name.
- Card focus ring is clear.
- No cover: neutral soft placeholder with icon, retaining ratio.
- No logo: circle showing the first two letters of NGO name.
- Decorative cover uses `alt=""`; logo alt is NGO name.
- Badge includes text and is not conveyed by color alone.
# 6. Public Pages

## 6.1 About Us Page (Read About Us)

**Status:** Approved (8 October 2026). Layout taken from the owner's reference page (structure only; no colors, fonts, branding, or claims from the reference); all copy below is approved Give-AID copy. The page is the destination of the navbar link "Read About Us" and of the Home "Learn More" buttons.

### Page structure (top to bottom)
1. Shared `_Navbar`
2. Intro header with stats card
3. Who We Are
4. What We Do
5. Join Our Mission (CTA band)
6. Shared `_Footer`

Section backgrounds alternate for rhythm: intro `--color-bg`, Who We Are `--color-surface`, What We Do `--color-bg`, CTA `--color-surface-dark`. Every section uses `--section-py` padding and the page container (`--container-max`). The page has one `h1`, and the document `<title>` is "About Us | Give-AID".

### Section 1: Intro header (centered)
Top to bottom:
1. **Badge pill** (approved copy: "About Give-AID"): `--color-primary-soft` background, `--color-primary-dark` text, `--radius-pill`, `--fs-small`.
2. **`h1`** "Give-AID" in two tones: "Give-" in `--color-primary` and "AID" in `--color-heading`; `--font-heading`, `--fs-h1` (may step up one size on desktop), `--fw-medium`, `--lh-tight`.
3. **Subtitle** (approved copy: "One place to discover partner NGOs, support the causes you care about, and see the difference your giving makes."): `--fs-md`, `--color-text-muted`, max width about 640px, centered, up to three lines.
4. **Button row** centered, gap `--space-3`:
   - **Start Donating**: `ga-btn--donate`, large (`--size-touch-lg`), pill, heart icon before the label. Goes to the donation flow; guests are sent to Login and return through a safe local return URL.
   - **Learn More**: `ga-btn--outline`, same size and shape; scrolls to the Who We Are section (`#who-we-are`).
5. **Stats card**, centered below the buttons (larger gap above): max width about 880px, `--color-surface`, `1px solid var(--color-border)`, `--radius-lg`, padding `--space-5`; four equal columns. Each column: number (`--fs-2xl`, `--fw-semibold`, `--color-primary`) over a label (`--fs-caption`, uppercase, letter spacing `--ls-caps`, `--color-text-muted`).
   - Items: Partner NGOs, Active Causes, Programmes, Members.
   - Values come from the database through the ViewModel (active records only; Members = registered users). Zero shows 0. Numbers use thousands separators.
   - Do not invent claims such as years of service, lives impacted, or support hours.

### Section 2: Who We Are
Two equal columns on desktop (`--space-7` gap), top aligned.

**Left column**
1. Heading row: a short solid accent line (`--color-primary`, width about 3rem, height `--size-accent-bar`, `--radius-pill`, decorative) followed inline by the `h2` "Who We Are" (`--fs-h2`, `--fw-bold`). The section element has `id="who-we-are"`.
2. Sub-heading `h3` (approved copy: "A platform for partner NGOs"): `--fs-xl`, `--fw-semibold`, `--color-heading`.
3. Two short paragraphs (`--fs-body`, `--color-text-muted`, `--lh-body`). Approved copy:
   - "Give-AID brings multiple NGOs together on a single, transparent platform. Visitors can explore each organisation, follow its programmes and donate to the cause that matters most to them."
   - "Our partner NGOs run welfare programmes in health care, education, food and shelter, women's empowerment and elderly care. Every cause shows its target and progress, so supporters can see where their help goes."
4. Two cards in a row below the text (gap `--space-4`): **Our Vision** and **Our Mission**.
   - Card: `--color-primary-soft` background, `--radius-lg`, padding `--space-5`.
   - Content: a small inline-SVG icon (`--color-primary`, `aria-hidden`) beside the title (`h3`, `--fs-md`, `--fw-semibold`), then one short text (`--fs-small`, `--color-text-muted`).
   - Approved copy: Vision: "A compassionate world with equal opportunities for all." Mission: "To make giving simple, transparent and meaningful by connecting donors with welfare programmes."

**Right column: "Our Impact Areas" panel**
- Panel: `--color-surface`, `1px solid var(--color-border)`, `--radius-lg`, padding `--space-5`.
- Header row (space-between): `h3` "Our Impact Areas" (`--fs-lg`, `--fw-semibold`) and a small outline pill "Priority areas" (`--fs-caption`, `--color-text-muted`, `1px solid var(--color-border)`, `--radius-pill`).
- Below, a vertical list (`<ul>`) of five rows, gap `--space-3`. Each row: `--color-bg` background, `1px solid var(--color-border)`, `--radius-md`, padding `--space-3` to `--space-4`; a round icon tile (`--size-icon-tile`, `--radius-pill`, `--color-primary-soft` background, `--color-primary` icon, `aria-hidden`) followed by the label (`--fs-body`, `--fw-medium`, `--color-heading`).
- Items: Children Welfare; Education and Skill Development; Health Care and Medical Aid; Women Empowerment; Elderly Care.
- Rows are informational (not links).

### Section 3: What We Do
1. **Header (centered):** `h2` "What We Do" (`--fs-h2`), a short centered underline bar below it (`--color-primary`, width about 4rem, height `--size-accent-bar`, `--radius-pill`, decorative), and a subtitle (approved copy: "Welfare programmes from our partner NGOs, designed to meet real needs across communities."; `--fs-md`, `--color-text-muted`, max width about 620px).
2. **Card grid:** two columns on desktop and tablet, one column on mobile; gap `--space-5`; cards in a row have equal height.
3. **Service card:**
   - `--color-surface`, `1px solid var(--color-border)`, `--radius-lg`, `overflow: hidden`.
   - A top accent bar across the full card width (`--size-accent-bar` high, `--color-primary`; all cards use the same color to stay within the palette).
   - Inside, padding `--space-5`: an icon tile (`--size-icon-tile`, `--radius-md`, `--color-primary-soft` background, `--color-primary` icon, `aria-hidden`); title `h3` (`--fs-lg`, `--fw-semibold`, `--color-heading`); description (`--fs-body`, `--color-text-muted`, up to three lines); a wrapping list of tag pills (`--fs-caption`, `--color-text-muted`, `--color-bg` background, `1px solid var(--color-border)`, `--radius-pill`, gap `--space-2`).
   - Cards are not clickable and have no hover effect.
4. **Cards (approved copy; tags are sample content until real NGOs and programmes exist):**

| Card | Description | Tags |
|---|---|---|
| Children Welfare | Food, shelter and care for children who need it most, delivered through our partner NGOs. | Food and shelter; Back-to-school drive; Special education support |
| Education | Scholarships, school supplies and skills training that help students stay in school and find work. | Scholarships; School supplies; Digital skills bootcamp |
| Health Care | Free medical camps and treatment support for families who cannot afford care. | Medical camps; Mobility aids; Eye care |
| Women Empowerment | Skills training and starter grants that help women earn and support their families. | Skills training; Starter grants; Skills fair |
| Elderly Care | Care-home support, health checkups and warm essentials for elderly citizens. | Care homes; Winter warmth; Eye care for seniors |
| Youth Development | Digital skills and recognition programmes that prepare young people for work. | Digital skills bootcamp; Scholarship awards |

### Section 4: Join Our Mission (CTA band)
- Full-width band, background `--color-surface-dark` with an owner-supplied photo behind it dimmed by `--color-overlay` (decorative; `alt=""` or CSS background). No parallax or fixed attachment.
- Centered content: `h2` "Join Our Mission" (`--fs-h2`, `--color-on-dark`); a short paragraph (approved copy: "Every contribution, however small, helps someone take a step forward. Together we can build a community where compassion reaches everyone."; `--fs-md`, `--color-on-dark-muted`, max width about 620px); then **Donate Now** (`ga-btn--donate`, large, pill, heart icon after the label).
- This band is the same reusable component as the Home Closing CTA; build it once as a partial and reuse it when that section is designed.
- The reference's "Follow our journey" social icon row is **not rendered**: Give-AID has no approved social accounts. If social links are approved later, they sit below the button, rendered only when URLs exist in the site contact settings.

### Content and data
- Text is About Us content: it should be Admin-editable through the `ContentPage` module (PRD Section 7.2). Until that module exists, seed default content with the copy above. The `ContentPage` fields are defined in ARCHITECTURE Section 28.
- Stats card numbers are the only database-driven values on the page.
- The page stays honest to the real platform: no invented founding year, ranking, or impact figures.

### Responsive
- Desktop (992px and above): as described.
- Tablet (768px to 991px): intro unchanged; Who We Are becomes one column (text, then Vision/Mission cards side by side, then the Impact Areas panel at full width); service grid stays at two columns.
- Mobile (below 768px): stats card becomes a 2 by 2 grid; buttons stack full width; Vision and Mission cards stack; service grid is one column; CTA padding reduced.

### Images
- Owner-supplied CTA background: `wwwroot/images/about/join-mission-bg.jpg`. No stock substitutes without approval.

### Not taken from the reference
Language selector, cart icon, "Be a Sponsor" button, other menu links, the floating donation-type bar and scroll/help buttons, the newsletter band (the shared footer owns that feature, which is still unapproved), social icon rows, DMCA badge, the multi-number contact list, and every claim about the reference organization ("Established 1999", "Largest NGO", "25+ years", "1M+ lives", "24/7 support").

### Accessibility
- One `h1`; sections use `h2`/`h3` in order; lists use real `<ul>` and tag lists are `<ul>`.
- Stats use a definition-list or equivalent structure so each number is read with its label.
- Decorative lines, icons, and the CTA photo are `aria-hidden` or have empty `alt`.
- Contrast verified for text on `--color-primary-soft`, `--color-surface-dark`, and the stats card.
- Anchor scroll (`#who-we-are`) leaves room for the sticky header and respects reduced motion (no smooth scrolling when reduced motion is requested).

### Approved decisions
1. All copy (badge, subtitle, paragraphs, Vision and Mission, impact areas, service cards, tags, CTA text) is approved.
2. The other About links open separate pages (Section 6.13), not anchors on this page.
3. The stats card shows Partner NGOs, Active Causes, Programmes, and Members.
4. The CTA background photo is supplied by the owner.
5. The wording "partner NGOs" is used because the product does not verify NGOs automatically.
## 6.2 Help Centre Page

**Status:** Approved (8 October 2026). Layout taken from the owner's reference page (structure only; no colors, fonts, branding, or content from the reference); copy is approved. The **Raise a Query** form is an owner addition to the reference layout.

### Page structure (top to bottom)
1. Shared `_Navbar`
2. Hero with search
3. Four category cards (overlapping the hero edge)
4. Common Questions
5. FAQs (accordion by category)
6. Still Have Questions? band containing the Raise a Query form
7. Shared `_Footer`

The page has one `h1`. The document `<title>` is "Help Centre | Give-AID". The shared navbar is the normal sticky navbar (the reference's transparent header over the photo is not used).

### Section 1: Hero with search
- Full-width band with an owner-supplied photo (`wwwroot/images/help/help-hero.jpg`) covered by `--color-overlay`-style dimming strong enough for white text (target 4.5:1); the photo is decorative (`alt=""`/CSS background). Vertical padding about `--space-9`.
- Centered content:
  1. `h1` "How can we help you?" (`--font-heading`, `--fs-h1`, `--fw-medium`, `--color-on-dark`).
  2. Subtitle (approved copy: "Search our help centre for answers to common questions."), `--fs-md`, `--color-on-dark`.
  3. **Search form** (maximum width about 640px, `role="search"`): a wide field and a button in one row with gap `--space-3`.
     - Field: `--color-surface` background, dark text, pill shape (`--radius-pill`), height `--size-touch-lg`, a search icon at the start (`aria-hidden`), placeholder "Search for a keyword…", and a label that is visually hidden ("Search the help centre").
     - Button: "Search", `ga-btn--primary`, same height, pill shape. (The reference's orange button is not used: orange is reserved for Donate actions.)
- Search is a normal page request (`GET /Help?q=term`), see "Search behavior" below.

### Section 2: Category cards
- A row of four equal cards on desktop, with a gap of `--space-5`, inside the page container.
- **Overlap treatment (from the reference):** a solid band in `--color-surface-dark`, height about `--space-8`, sits directly below the hero photo. The cards start about `--space-4` above the hero's bottom edge and extend below the band onto the page background, so each card visibly crosses the photo, the band, and the page. Cards sit above both (z-order).
- Card: `--color-surface`, `1px solid var(--color-border)`, `--radius-md`, padding `--space-5`, equal height. Content: icon tile (`--size-icon-tile`, `--radius-md`, `--color-primary-soft` background, `--color-primary` outline icon, `aria-hidden`), title `h2` (`--fs-lg`, `--fw-semibold`, `--color-heading`), short description (`--fs-small`, `--color-text-muted`, up to four lines).
- The whole card is a link (anchor). Hover/focus: lift (`--lift`, `--transition-base`), border `--color-primary`, visible focus ring; no lift under reduced motion.
- Cards and approved copy:

| Card | Description | Goes to |
|---|---|---|
| Donors | Find answers about how to donate, your donation history and inviting friends. | The Donors FAQ group (expands it) |
| NGOs | Learn how partner NGOs share their causes and programmes on Give-AID. | The NGOs FAQ group |
| Partners | Discover how companies and organisations can support Give-AID. | The Partners FAQ group |
| Raise a Query | Can't find what you need? Send us a message and we will reply within 24 hours. | The Raise a Query form (`#raise-query`) |

### Section 3: Common Questions
- Centered `h2` "Common Questions" (`--fs-h2`, `--color-heading`); medium gap below.
- Three columns on desktop (gap `--space-6`). Each item: the question as a link (`--fs-body`, `--fw-semibold`, `--color-primary`, underline on hover/focus) and below it a truncated answer (`--fs-small`, `--color-text-muted`, up to four lines, ending with an ellipsis when cut).
- Selecting a question jumps to that FAQ inside the accordion below, opens its group and item, and moves focus to the question. (There is no separate FAQ detail page.)
- The items are the FAQs the Admin flags as common (three by default).

Approved sample copy (Admin-managed; seed data only):

| Question | Answer |
|---|---|
| How do I make a donation? | Log in, choose a cause, enter an amount and confirm your payment. You can see the result straight away and find the donation in your history later. |
| Is this a real payment? | Give-AID currently uses a demo payment flow, so no real money is charged and no card details are stored. |
| Do I need an account to donate? | Yes. You need to register or log in to donate, so we can show your donation history. You can browse NGOs, causes and programmes without an account. |

### Section 4: FAQs (accordion)
- Centered `h2` "FAQs"; medium gap below.
- One full-width accordion row per FAQ category (categories: Donors, NGOs, Partners), stacked with gap `--space-3`, inside the container.
- Row (collapsed): `--color-surface`, `1px solid var(--color-border)`, `--radius-md`, padding `--space-4` to `--space-5`; the title (`--fs-md`, `--fw-semibold`, `--color-heading`) on the left and a chevron icon on the right.
- Row (expanded): border `--color-primary`, chevron rotated; inside, the category's FAQs as nested items separated by `--color-border` lines. Each item is a disclosure: the question (`--fs-body`, `--fw-medium`) with its own chevron; opened, it shows the answer (`--fs-body`, `--color-text-muted`, `--lh-body`, max width about 760px).
- All groups start collapsed; several can be open at once. Opening/closing uses `--transition-fast` and no animation under reduced motion.
- Built with real buttons or native `<details>`/`<summary>`; keyboard (Tab, Enter/Space) works; `aria-expanded` and `aria-controls` are set; headings keep the outline order. A small amount of vanilla JavaScript may open the right group and item for hash links; the page must still show all answers readably if scripting fails.
- Sample FAQs (approved seed content, Admin-managed):
  - Donors: How do I make a donation? Where can I see my past donations? How do I invite a friend?
  - NGOs: How are NGOs shown on Give-AID? Where does my donation go? ("Each cause belongs to one NGO, and your donation is recorded against that cause.")
  - Partners: How can a company become a partner? ("Send us a query with your company details and our team will get back to you.") Where are partners shown? ("Corporate partners appear on the Home page and the Our Partners page.")

### Section 5: Still Have Questions? band with the Raise a Query form
- Full-width band, `--color-surface-dark`, vertical padding `--section-py`, anchor `id="raise-query"`.
- Centered content: `h2` "Still Have Questions?" (`--color-on-dark`, `--fs-h2`) and a line (approved copy: "Our team is here to help. Send us your query and we will reply within 24 hours.", `--fs-md`, `--color-on-dark-muted`), then the form card.
- **Form card:** `--color-surface`, `--radius-lg`, padding `--space-6`, max width about 720px, centered, text left aligned.
  1. **Reply-time pill** at the top: a clock icon and "We reply within 24 hours" (`--fs-small`, `--color-primary-dark` on `--color-primary-soft`, `--radius-pill`).
  2. **Fields** (labels above, always visible, `--fs-small`, `--fw-medium`, `--color-heading`; inputs `--fs-body`, height `--size-touch-lg`, `1px solid var(--color-border)`, `--radius-sm`, `--color-surface` background; gap `--space-4`):
     - Row of two: **Your name** and **Email address** (stacked on mobile).
     - **Subject**.
     - **How can we help?** (textarea, at least six lines, vertical resize only) with a character counter (`0 / 2000`, `--fs-caption`, right aligned).
  3. **Footer row:** a short privacy note on the left (approved copy: "We use your email only to reply to your query.", `--fs-small`, `--color-text-muted`) and the submit button on the right: "Send Query", `ga-btn--primary`, large, pill, send icon before the label (full width on mobile).
  4. A hidden honeypot field (visually hidden, `tabindex="-1"`, `aria-hidden`, not announced) for spam protection.
- **Field states:**
  - Focus: `--focus-outline` with offset; border `--color-primary`.
  - Invalid: border `--color-error`, an error icon and message below the field (`--fs-small`, `--color-error`, linked with `aria-describedby`, `aria-invalid="true"`); an error summary at the top of the form (`role="alert"`) listing problems with links to the fields, and focus moves to it after a failed submit.
  - Disabled/submitting: the button shows a spinner and is disabled to stop double submission.
- **Validation messages (approved):** "Please enter your name.", "Please enter a valid email address.", "Please enter a subject.", "Please enter a message of at least 10 characters.", and "Something went wrong. Please try again."
- **Success state:** after a valid submit the page reloads at `#raise-query` and the form card shows a confirmation instead of the form: a check icon (`--color-success` with a text label), heading "Query received", text "Thank you. We have received your query and will reply to {email} within 24 hours.", and a "Raise another query" link that shows the form again. Announced politely (`role="status"`).
- **Signed-in users:** name and email are prefilled from the account (editable); guests start empty.

### Search behavior
- Submitting the search form loads `/Help?q=term` and replaces the Common Questions and FAQs area with a **results view**: heading "Search results for "{term}"" with the result count, and a list of matching FAQs (question as a link, short answer snippet). The hero, category cards, and the Still Have Questions band remain.
- No results: "No answers found for "{term}". Try different words or raise a query below." with a link to the form.
- Terms shorter than two characters show a gentle message asking for at least two characters. The term is always shown HTML-encoded. A "Clear search" link returns to the normal page.

### Data and logic (summary)
- FAQs and categories are Admin-managed; the page shows published items only; none are hardcoded in the view. Details are in `ARCHITECTURE.md` Section 24 and the PRD Section 12.
- Query submission is a POST to the contact flow with anti-forgery, server-side validation, spam protection, and a post/redirect/get success message; the reply is emailed by the Admin from the Admin Queries module.
- The "24 hours" text comes from one configured value so the pill, subtitle, card text, and success message always agree.

### Responsive
- Desktop (992px and above): as described; four category cards in a row; three Common Questions columns.
- Tablet (768px to 991px): category cards 2 by 2; Common Questions in one or two columns; the accordion and form card unchanged in width logic.
- Mobile (below 768px): everything in one column; the search field and button stack (button full width); category cards stack with the overlap reduced; form name/email stack; the submit button is full width.

### Images
- Owner-supplied hero photo: `wwwroot/images/help/help-hero.jpg`. No stock substitutes without approval.

### Not taken from the reference
GlobalGiving branding and its "Help center" header, "Back to" link, "Submit a request" and "Sign in" buttons, the floating Help button and back-to-top box, social icons and legal footer text, the serif headings, and all content about currencies and tax rules.

### Accessibility
- One `h1`; category card titles and section headings use `h2`; accordion questions follow in order.
- Search has a label and `role="search"`; results and errors are announced; all controls reachable by keyboard with visible focus.
- The accordion exposes state with `aria-expanded`; the form follows the validation pattern above and never relies on color alone.
- Text on the dimmed hero photo and on `--color-surface-dark` meets 4.5:1.
- Smooth anchor scrolling is disabled under reduced motion, and scrolled-to targets leave room for the sticky header.

### Approved decisions
1. All copy, categories (Donors, NGOs, Partners), and the sample FAQs (seed content, Admin-managed) are approved.
2. The 24-hour reply target is counted continuously from the moment of submission, every day.
3. The Admin sees an "Overdue" badge for New queries older than 24 hours.
4. An acknowledgment email is sent to the person who raises a query ("We received your query and will reply within 24 hours").
5. The hero photo is supplied by the owner.
6. The FAQ module (categories, FAQs, order, publish, Common Questions flag) is approved and designed in Section 8.10.
## 6.3 Contact Us Page

**Status:** Approved (8 October 2026). Layout taken from the owner's reference image (form on the left, "Get In Touch" details with round icons on the right) and extended with a full-width hero and a closing Raise a Query band, as requested. No colors, fonts, or content come from the reference; copy is approved.

### Page structure (top to bottom)
1. Shared `_Navbar`
2. Hero (full width, with image)
3. Contact section (message form left, Get In Touch right)
4. Closing CTA band with the Raise a Query form
5. Shared `_Footer`

The page has one `h1`. The document `<title>` is "Contact Us | Give-AID".

### Section 1: Hero (100% width, fully responsive)
- The hero spans the full viewport width (`width: 100%`, no horizontal overflow, outside the page container) and sits directly under the sticky navbar.
- **Image:** an owner-supplied photo that fills the band with `object-fit: cover` and a centered focal point, so it scales and crops cleanly on every screen size and orientation. Provide it through `<picture>`/`srcset` with several widths (for example 640, 960, 1440, and 1920 pixels) and a `sizes` hint; if only one file is supplied, a single image is acceptable.
- **Height:** fluid, never fixed in pixels (`min-height: clamp(14rem, 32vw, 24rem)`): shorter on phones, taller on large screens; the text block stays vertically and horizontally centered with comfortable padding (`--space-5` on mobile, `--space-8` on desktop).
- **Overlay:** a dimming layer (using `--color-overlay`) strong enough that white text meets 4.5:1 against the photo.
- **Content (centered):** `h1` "Contact Us" (`--font-heading`, `--fs-h1`, `--fw-medium`, `--color-on-dark`) and a one- to two-line subtitle (approved copy: "We are here to help. Reach us by phone, email or the form below.", `--fs-md`, `--color-on-dark`, max width about 600px).
- The image is decorative (`alt=""`). It is the first large image on the page: load it eagerly with `fetchpriority="high"` and give it `width`/`height` (or an aspect ratio) so the layout does not shift.
- Asset: `wwwroot/images/contact/contact-hero.jpg` (and any resized variants). No stock substitutes without approval.

### Section 2: Contact section (layout from the reference)
Two columns inside the page container on desktop (about two thirds and one third), gap `--space-7`, top aligned, vertical padding `--section-py`, background `--color-bg`.

**Left column: message form**
1. `h2` (approved copy: "Have a question? Send us a message."): `--font-heading`, `--fs-h2`, `--fw-medium`, `--color-heading`, up to two lines.
2. Supporting line (approved copy: "Questions about donating, partner NGOs or programmes? Our team will reply within 24 hours."): `--fs-md`, `--color-text-muted`.
3. **Form card:** `--color-surface`, `1px solid var(--color-border)`, `--radius-lg`, padding `--space-6`.
   - Row 1: **Your name** and **Email address**, two equal columns.
   - Row 2: **Phone (optional)** and **Subject** (a select), two equal columns. Subject options: General question, Donations, NGOs, Partnerships, Technical issue, Other.
   - **Message** textarea, full width, at least six lines, vertical resize only, with a character counter (`0 / 2000`).
   - **Submit row:** "Send Message" button (`ga-btn--primary`, large, pill, send icon) followed by the reply-time pill ("We reply within 24 hours", clock icon, `--color-primary-dark` on `--color-primary-soft`).
   - Labels sit above fields and stay visible; inputs and states follow the Help Centre form (Section 6.2): height `--size-touch-lg`, `1px solid var(--color-border)`, `--radius-sm`, focus ring `--focus-outline`, invalid state with `--color-error` border, icon, message, `aria-describedby`, and an error summary with `role="alert"`; submitting state disables the button with a spinner; a hidden honeypot field.
   - **Phone** is optional and stored with the query (approved): validation allows 7 to 15 digits with an optional leading `+`, spaces, and dashes (maximum 20 characters).
   - Signed-in users have Name and Email prefilled (editable).
   - **Success state:** the form card is replaced by a confirmation ("Message sent", "Thank you. We have received your message and will reply to {email} within 24 hours.", plus a "Send another message" link), announced with `role="status"`.

**Right column: "Get In Touch"**
- `h2` "Get In Touch" (`--fs-h2`, `--color-heading`).
- A vertical list of items, gap `--space-5`. Each item: a round icon (diameter `--size-avatar`, `--radius-pill`, `--color-primary` fill, white icon from `--color-on-dark`, `aria-hidden`) on the left and, beside it, a small label (`--fs-caption`, `--fw-medium`, `--color-primary`) over the value (`--fs-body`, `--color-text`).
- Items: **Address** (map-pin icon, plain text), **Email** (mail icon, `mailto:` link), **Phone** (phone icon, `tel:` link), and **Office hours** (clock icon, for example "Mon to Sat, 9:00 AM to 5:00 PM"). Office hours is an addition to the reference's three items and may be removed.
- Values come from the site contact details (Admin-editable Contact content), the same source as the navbar and footer; nothing is hardcoded in the view.
- No embedded map and no social icons.

### Section 3: Closing CTA band with Raise a Query
- Full-width band, `--color-surface-dark`, vertical padding `--section-py`, anchor `id="raise-query"`.
- Centered: `h2` "Still Have Questions?" (`--fs-h2`, `--color-on-dark`) and a line (approved copy: "Raise a query and our team will reply within 24 hours.", `--fs-md`, `--color-on-dark-muted`), then the **Query Form card**: the same component and styling as the Help Centre's Still Have Questions band (Section 6.2): reply-time pill, Your name, Email address, Subject (text), How can we help?, privacy note, "Send Query" button, honeypot, validation, success, and prefill behavior.
- Field ids and the honeypot are unique per form (a prefix such as `contact-` and `cta-`) because two forms exist on this page.
- After a submit the page reloads at the anchor of the form that was used; only that form shows the success message; the other form is unchanged.

### Responsive
- Desktop (992px and above): hero, two-column contact section, centered form card in the closing band.
- Tablet (768px to 991px): the contact section becomes one column (form first, Get In Touch below, its items in a two-column grid); the hero stays 100% wide with a shorter fluid height.
- Mobile (below 768px): one column everywhere; form rows stack (name, email, phone, subject each full width); both submit buttons are full width; the reply-time pill sits below the button; hero padding is reduced; the closing form card has `--space-5` padding.

### Data and logic (summary)
- Both forms post to the same query pipeline (PRD Section 12.3, ARCHITECTURE Section 24): anti-forgery, server-side validation, spam protection, post/redirect/get, Admin reply by email.
- The "24 hours" text comes from one configured value so every pill, subtitle, and success message agrees.
- Contact details come from Admin-editable contact content.

### Not taken from the reference
Its example address, phone, and email, the "Our Team Is Constantly Growing" careers wording and "Get a Quote" button, the faint hexagon background pattern, the dark icon circles' color, and the select-style Subject being the only subject control on the Help Centre form.

### Accessibility
- One `h1`; the two section headings and the band heading use `h2`.
- Every field has a persistent label; errors are linked to fields, announced, and summarized; success is announced politely.
- Contact links are real `mailto:` and `tel:` links; icons are decorative.
- Hero text contrast (against the overlay) and band text contrast (against `--color-surface-dark`) are at least 4.5:1.
- Keyboard order follows the visual order; focus rings are visible on the dark band too (`--color-focus-on-dark`).

### Approved decisions
1. Both forms (the message form and the closing Raise a Query form) are kept; they feed the same query list.
2. The Phone field is approved: it is optional and stored with the query.
3. Subject options (General question, Donations, NGOs, Partnerships, Technical issue, Other) are approved.
4. The Office hours item is kept.
5. The hero photo is supplied by the owner; all copy is approved.
## 6.4 Account Pages (Register, Login, Forgot Password, Reset Password)

**Status:** Approved (8 October 2026). Layout taken from the owner's reference screenshots (a tab strip above one centered card, titled form, full-width action button). The registration form collects account information only; profile details are collected on Complete Profile after the first login. "Continue with Google" and the password reset flow are owner additions. Colors and typography come only from the tokens in Section 1; copy is approved.

### Pages covered
| Page | Purpose |
|---|---|
| Register | Create a local account |
| Login | Sign in with email and password, or with Google |
| Forgot Password | Request a password reset link by email |
| Reset Password | Set a new password from the emailed link |
| Complete Profile | One-time step right after a user's first login (local or Google) to collect phone number, date of birth, address, and profession |

All pages sit between the shared `_Navbar` and `_Footer`. There is no hero: the page is a centered account area on `--color-bg` with vertical padding `--section-py`. The card title is the page's `h1`.

### Shared structure
1. **Tab strip** (Register, Login, Forgot Password pages only): three links, "Login", "Register", "Forgot Password?", placed directly above the card and aligned to its left edge.
   - Real links to separate pages (not JavaScript tabs), inside `<nav aria-label="Account">`; the current page link has `aria-current="page"`.
   - Active tab: `--color-surface` background, `1px solid var(--color-border)` (no bottom border so it joins the card), `--color-primary` text, `--fw-semibold`. Inactive tabs: `--color-primary-soft` background, `--color-text-muted` text, hover `--color-primary-dark`. Tabs have `--radius-sm` top corners and a minimum height of `--size-touch`.
   - The strip is hidden on Reset Password and Complete Profile.
2. **Card:** `--color-surface`, `1px solid var(--color-border)`, `--radius-lg`, padding `--space-6` (`--space-5` on mobile). Width: Register and Complete Profile about 560px; Login, Forgot Password, Reset Password about 460px; all centered.
3. **Card content order:** title (`h1`, `--font-heading`, `--fs-xl`, `--fw-semibold`, `--color-heading`), description line (`--fs-body`, `--color-text-muted`), alert area, fields, primary button, optional "or" divider and Google button, footer link or info note.
4. **Fields:** same pattern as the Help Centre form (Section 6.2): visible label above, height `--size-touch-lg`, `1px solid var(--color-border)`, `--radius-sm`, `--fs-body` (never below 16px so phones do not zoom), focus `--focus-outline`, invalid state with `--color-error` border, icon, message below, `aria-describedby`, and an error summary with `role="alert"` for failed submits.
5. **Primary button:** full width, `ga-btn--primary`, large, pill shape; submitting state disables it with a spinner.
6. **"or" divider:** a centered "or" (`--fs-small`, `--color-text-muted`) between two thin lines (`--color-border`), `--space-4` above and below.
7. **Alerts** at the top of the card: success (`--color-success`), error (`--color-error`), info (`--color-info`), each with an icon and text (never color alone); `role="alert"` for errors, `role="status"` for success.

### Continue with Google (Register and Login only)
- Placed **below the primary button**, after the "or" divider, so the form stays the primary path. It is not shown on Forgot Password, Reset Password, or Complete Profile.
- Component `ga-btn--google`: full width, pill, height `--size-touch-lg`, `--color-surface` background, `1px solid var(--color-border)`, `--color-text` label with `--fw-medium`; the official multicolor Google "G" mark (about 20px, inline SVG, `aria-hidden`) before the label "Continue with Google"; hover background `--color-bg`; visible focus ring; loading state shows a spinner and disables the button. Follow Google's branding guidelines for the logo.
- It is a form POST with an anti-forgery token (never a plain GET link) that starts the Google challenge and carries only a safe local return URL.
- If Google sign-in is not configured in the environment, hide both the divider and the button instead of showing a broken control.

### Register page
- Title "Register"; description (approved copy: "Create your Give-AID account to donate and follow your giving.").
- Fields (two columns on desktop and tablet; one column on mobile):

| Row | Left | Right |
|---|---|---|
| 1 | Full name (required) | Email address (required) |
| 2 | Password (required) | Confirm password (required) |

- All four fields are required (asterisk and `aria-required`). Autocomplete attributes are set on every field.
- **Owner decision:** phone number, date of birth, address, and profession are not asked on this form. They are collected on the Complete Profile page right after the user's first login.
- The reference's Country selector and phone flag picker are not used.
- Password fields have an approved show/hide toggle (icon button with an accessible name and `aria-pressed`) and a hint stating the approved password policy: "At least 8 characters, with an uppercase letter, a lowercase letter, and a number."
- Button "Create Account", then the Google divider and button, then a footer line (approved copy: "Already have an account? Log in").
- Errors: required, invalid email, passwords do not match, weak password (message from the policy), and an existing email ("An account with this email already exists. Log in or reset your password.").
- Success: the account is created, the user is signed in, a welcome email is sent, and, because the profile is still empty, the user is taken to the Complete Profile page; afterwards to the safe local return URL or the Home page.

### Login page
- Title "Login"; description (approved copy: "Enter your email and password to sign in to your account.").
- Fields: Email address, Password (with show/hide toggle). A small right-aligned link "Forgot your password?" sits under the password field.
- Button "Login", then the Google divider and button.
- Info note below (from the reference, polished): an info icon with the text "Your donation history is linked to your email address. Please use the same email each time so all your donations stay in one place." Style: `--color-bg` background, `1px solid var(--color-border)`, `--radius-md`, padding `--space-3`, icon `--color-info`, text `--fs-small`, `--color-text-muted`.
- Footer line (approved copy: "New to Give-AID? Register").
- Errors never say which part was wrong: "Incorrect email or password." After 5 failed attempts the account is locked for 5 minutes and the message reads "Too many attempts. Please try again in 5 minutes."

### Forgot Password page
- Title "Forgot Password"; description (approved copy: "Enter your email address and we will send you a link to reset your password.").
- Field: Email address. Button "Send reset link" (full width). Footer line: "Remembered it? Back to login".
- Success state, shown for every valid-looking email whether or not an account exists (approved copy): "If an account exists for {email}, we have sent a password reset link. It is valid for 5 minutes. Please check your inbox and spam folder." The form can be shown again after a short wait.
- The reset email contains a branded message with the link and states that the link is valid for 5 minutes. Because the lifetime is short, the success state offers a clear "Send a new link" action (after a short wait).

### Reset Password page (reached from the email link)
- Title "Reset Password"; description (approved copy: "Choose a new password for your account.").
- Fields: New password and Confirm new password (both with show/hide toggles and the policy hint). Button "Reset password".
- Invalid or expired link: an error alert ("This reset link is invalid or has expired. Reset links are valid for 5 minutes.") with a link to request a new one.
- Success: redirect to Login with a success alert ("Your password has been reset. Please log in.").

### Complete Profile page
- Shown once right after a user's first login (local or Google) while the profile is incomplete; Google users arrive with their name already known. It is not part of the tab strip and is not reachable by guests.
- Card about 560px wide; title "Complete your profile"; description (approved copy: "Add a few details to finish setting up your account.").
- Fields (two columns on desktop and tablet, one column on mobile):

| Row | Left | Right |
|---|---|---|
| 1 | Phone number | Date of birth |
| 2 | Address | Profession |

- Phone number: telephone input with an example hint (for example "0300 1234567"). Date of birth: native date input, not in the future. Autocomplete attributes are set on every field.
- Primary button "Save and continue" (full width).
- **Rules (approved):** Phone number and Address are required; Date of birth and Profession are optional. Phone allows 7 to 15 digits with an optional leading `+`, spaces, and dashes (maximum 20 characters); Date of birth cannot be in the future or before 1900; Address allows up to 250 characters and Profession up to 100. Required fields show an asterisk.
- **No Skip option:** the page cannot be skipped, so donating always happens with a saved profile. Once saved, the page is never forced again; the profile can be edited later in My Profile (Section 7.2).
- After saving, the user goes to the safe local return URL or the Home page.

### Responsive
- Desktop and tablet (768px and above): Register uses two-column rows; the tab strip sits above the card.
- Mobile (below 768px): the card fills the container width; every row stacks to one column; the tab strip becomes three equal segments across the card width (labels may wrap to two lines); card padding reduces to `--space-5`; buttons stay full width; tap targets are at least `--size-touch`.
- Login, Forgot Password, and Reset Password cards shrink gracefully down to the smallest phones with no horizontal scrolling.

### Accessibility
- One `h1` per page (the card title); labels always visible; required and invalid states exposed programmatically; error summary receives focus after a failed submit.
- Correct `autocomplete` values (name, email, tel, bday, street-address, new-password, current-password) and input types so password managers and mobile keyboards work.
- The password toggle is a button with a changing accessible name; passwords are never exposed to logs.
- Tabs are links with `aria-current`; the Google button has a clear text name; contrast of every state meets 4.5:1.

### Data and logic (summary)
Implemented in `AccountController` with dedicated ViewModels and ASP.NET Core Identity (PRD Sections 8 and 14, ARCHITECTURE Section 25): anti-forgery on every POST, server-side validation, safe local return URLs, generic login and reset responses, reset links built from a configured public URL, and email sent only through the email service.

### Not taken from the reference
The Country selector, the phone flag picker, the "Donor Name" label (the approved field is Full name), the flat rectangular green buttons (replaced by the Give-AID pill buttons), and the reference's colors and fonts.

### Approved decisions
- Phone number, date of birth, address, and profession are collected after login on Complete Profile, not on the Register form.
- Password reset links are valid for 5 minutes.
- The show/hide password toggle is approved.
- Password policy: at least 8 characters with an uppercase letter, a lowercase letter, and a number (no symbol required).
- Lockout: 5 failed sign-in attempts lock the account for 5 minutes.
- Complete Profile rules: Phone number and Address required; Date of birth and Profession optional; no Skip option.
- A "Keep me signed in" option is not included.


## 6.5 Gallery Page and Gallery Detail Page

**Status:** Approved (8 October 2026). Designed from the owner's description: a sliding carousel right after the navbar, story cards below it, and a detail page with a large image on the left. Images are supplied by the owner and managed by the Admin; the titles and descriptions below are the approved default (seed) content and relate to the sample NGOs and programmes.

### Page structure (top to bottom)
1. Shared `_Navbar`
2. Gallery carousel (first element directly under the navbar)
3. Gallery section: heading and story cards
4. Shared `_Footer`

The page has one `h1`. Because the carousel comes first, the `h1` "Gallery" is present in the page but visually hidden; carousel slide titles use `h2`, and card titles use `h3`. The document `<title>` is "Gallery | Give-AID".

### Section 1: Gallery carousel
- Full width (100% of the viewport, no container), directly below the sticky navbar. Fluid height (`clamp(18rem, 45vw, 34rem)`).
- Each slide is an owner-supplied image filling the slide (`object-fit: cover`, centered focal point), dimmed with `--color-overlay-soft` so white text meets 4.5:1.
- **Slide text block** (left aligned, vertically centered, inside the page container width, max width about 560px):
  1. NGO name chip: pill (`--radius-pill`) with `--color-surface` background and `--color-primary-dark` text, `--fs-small`.
  2. Title `h2`: `--font-heading`, `--fs-h1`, `--fw-medium`, `--lh-tight`, `--color-on-dark`, up to two lines.
  3. Description: `--fs-md`, `--color-on-dark`, up to two lines.
  4. "Learn more" button: `ga-btn--light`, large, pill, double-chevron icon, linking to that item's detail page.
- **Controls:**
  - Previous and next arrow buttons: circular (diameter at least `--size-touch`), `--color-surface` background, `--color-text` icon, vertically centered at the left and right edges; visible focus ring (`--color-focus-on-dark`).
  - Pagination dots at the bottom center: real buttons, the active dot wider (pill) in `--color-on-dark`, others at reduced opacity; each has an accessible name ("Go to slide 3 of 5"); tap target at least `--size-touch` (the visible dot can be smaller).
  - A **Pause/Play** button at the bottom right (icon button, at least `--size-touch`, `aria-pressed`, accessible name "Pause slideshow" / "Play slideshow").
- **Behavior:**
  - Slides move horizontally (slide transition using `--transition-slide`).
  - Auto-advance about every 6 seconds, looping from the last slide to the first.
  - Auto-advance pauses while the pointer is over the carousel or focus is inside it, and while Pause is active; it does not run at all under `prefers-reduced-motion: reduce` (the first slide shows and the user navigates manually, transitions are instant).
  - Swipe left or right on touch screens; Left and Right arrow keys move slides when focus is inside the carousel.
  - With one slide, hide arrows, dots, and Pause; with no slides, hide the whole carousel (never show an empty box).
- **Loading:** the first slide image loads eagerly (`fetchpriority="high"`); other slides are lazy-loaded. Slide images carry `alt=""` because the title and description beside them carry the meaning (or a meaningful `alt` if the owner prefers).
- **Responsive:** desktop as above; tablet uses a shorter height and slightly smaller title; on mobile the height is shorter, the text block moves to the bottom-left over a slightly stronger dimming, the title is limited to two lines and the description to two lines, arrows are smaller (still at least `--size-touch`) or omitted in favor of swipe plus dots, and Pause remains reachable.
- **Accessibility:** the carousel is `role="region"` with `aria-roledescription="carousel"` and an `aria-label`; each slide is `role="group"` with `aria-roledescription="slide"` and "1 of 5"; off-screen slides are `aria-hidden`/`inert`; the live region is off while auto-advancing and polite when paused or moved manually; no flashing.
- Typical slide count is 3 to 6 (the owner supplies the images).

### Section 2: Gallery section and story cards
- Background `--color-bg`; vertical padding `--section-py`; page container.
- **Header (centered):** eyebrow "Our gallery" (`--fs-body`, `--color-primary`, `--fw-medium`), `h2` "Moments from our programmes" (`--fs-h2`, `--color-heading`), and a one-line subtitle ("Photos and stories from the work of our partner NGOs.", `--fs-md`, `--color-text-muted`).
- **Grid:** three columns on desktop, two on tablet, one on mobile; gap `--space-5`; equal-height cards. Nine cards are shown (three rows on desktop). With more than nine items the cards are paged (9 per page, Section 9.3), newest first.
- **Story card:** `--color-surface`, `1px solid var(--color-border)`, `--radius-lg`, `overflow: hidden`.
  1. Image at the top, 4:3, `object-fit: cover`; a neutral `--color-primary-soft` placeholder keeps the ratio if the image is missing.
  2. Body padding `--space-5`:
     - Meta row (space-between): NGO name chip (`--color-primary-soft` background, `--color-primary-dark` text, `--fs-caption`, `--radius-pill`) and the month and year (`--fs-caption`, `--color-text-muted`).
     - Title `h3`: `--fs-lg`, `--fw-semibold`, `--color-heading`, up to two lines.
     - Short description: `--fs-small`, `--color-text-muted`, up to three lines.
     - **Learn more** button pinned to the bottom of the card: `ga-btn--outline`, pill, height `--size-touch`, double-chevron icon.
- The whole card acts as one link to the detail page (the Learn more button is the real link, stretched over the card); its accessible name is "Learn more about {title}".
- Hover/focus: card lifts (`--lift`, `--transition-base`), border `--color-primary`, Learn more fills with `--color-primary` and white text; no lift under reduced motion; visible focus ring.

### Section 3: Gallery detail page
Reached from a card or a slide button. Between `_Navbar` and `_Footer`; background `--color-bg`; vertical padding `--section-py`; page container.

- **Two-column layout on desktop** (about 7/12 and 5/12, gap `--space-7`):
  - **Left: large image.** Much larger than the card image: it fills its whole column, ratio 4:3, `object-fit: cover`, `--radius-lg`, with a minimum height of about 20rem. On desktop the image column is sticky below the header so the picture stays visible while the text is read.
  - **Right: details**, top to bottom:
    1. "Back to gallery" link with a left-arrow icon (`--color-primary`, `--fw-medium`).
    2. Meta row: NGO name chip and the month, year, and place (`--fs-small`, `--color-text-muted`).
    3. `h1`: the item title (`--font-heading`, `--fs-h2` or larger, `--fw-medium`, `--lh-tight`).
    4. Detailed description: two to four short paragraphs (`--fs-body`, `--color-text-muted`, `--lh-body`, readable line length).
    5. **Facts panel:** a definition list inside a bordered card (`--color-surface`, `1px solid var(--color-border)`, `--radius-md`, padding `--space-4`): NGO, Programme, Date, Location. Each row has a label (muted) and a value (`--fw-medium`), separated by thin `--color-border` lines.
    6. **Previous and next story:** two links at the bottom of the details column ("Previous story" with a left arrow and "Next story" with a right arrow, showing the neighbouring titles); each is hidden when there is none.
    7. **View NGO:** an outline pill button "View {NGO name}" (`ga-btn--outline`) linking to the NGO's page.
- **More from this NGO:** below the two columns, a row of up to three story cards from the same NGO (heading "More from {NGO name}"); hidden when there are none.
- **Tablet and mobile:** one column; the image comes first at full width (4:3, not sticky), then the details.
- **Image:** meaningful `alt` text (the title plus a short description of what the photo shows).
- A missing item or an invalid link shows a friendly "This story could not be found" message with a Back to gallery link.

### Sample content (design placeholders)
Each entry lists NGO, date, place, the card text, and the detail paragraphs. The first five items are also used for the carousel slides (title and the card text as the slide description).

| # | Title | NGO | Date and place |
|---|---|---|---|
| 1 | Back-to-School Drive | Hope Foundation | September 2026, Garden Road Centre, Karachi |
| 2 | Inclusive Sports Day | Roshni Welfare Trust | August 2026, Lahore Sports Complex |
| 3 | Mobile Eye Care Camp | Sukoon Care Society | July 2026, Rawalpindi |
| 4 | Scholarship Orientation Day | Ilm Foundation | July 2026, Islamabad |
| 5 | Sewing Skills Graduation | Nisa Empowerment Network | June 2026, Faisalabad |
| 6 | Community Meal Service | Hope Foundation | June 2026, Karachi |
| 7 | Wheelchair Distribution | Roshni Welfare Trust | May 2026, Lahore |
| 8 | Computer Lab Opening | Ilm Foundation | May 2026, Islamabad |
| 9 | Care Home Visit Day | Sukoon Care Society | April 2026, Rawalpindi |

1. **Back-to-School Drive.** Card: "Three hundred children received school bags, books and uniforms in Karachi." Detail: "As the new term began, Hope Foundation volunteers handed out school bags, books and uniforms so that no child had to start the year without the basics." / "Families from nearby neighbourhoods collected the supplies at the Garden Road centre, where volunteers also helped children try on their uniforms."
2. **Inclusive Sports Day.** Card: "A day of games and celebration for specially challenged children in Lahore." Detail: "Roshni Welfare Trust invited specially challenged children and their families to a day of games, races and shared meals designed so every child could take part." / "Volunteers and therapists supported each activity, and every child left with a certificate and a smile."
3. **Mobile Eye Care Camp.** Card: "Free eye checkups and spectacles for elderly residents in Rawalpindi." Detail: "A visiting team of eye specialists set up a mobile camp at local care homes and offered free eye checkups to elderly residents." / "Residents who needed glasses were fitted on the spot, and those who needed further treatment were referred for follow-up care."
4. **Scholarship Orientation Day.** Card: "New scholars met mentors and learned how to make the most of their studies." Detail: "Ilm Foundation welcomed this year's scholarship students with an orientation day at its learning lab in Islamabad." / "Mentors shared study tips and career guidance, and students met one another and the team that supports them through the year."
5. **Sewing Skills Graduation.** Card: "Women received certificates after completing a tailoring course." Detail: "A group of women completed a tailoring and stitching course run by Nisa Empowerment Network in Faisalabad." / "At the graduation they received certificates and starter tool kits to help them begin earning from home."
6. **Community Meal Service.** Card: "Volunteers served hot meals to families in need across the city." Detail: "Hope Foundation volunteers prepared and served hot meals to families at the Garden Road centre." / "The meal service is part of the foundation's food and shelter work, supported by donations to its children's welfare cause."
7. **Wheelchair Distribution.** Card: "Wheelchairs and walkers helped people regain their independence." Detail: "Roshni Welfare Trust distributed wheelchairs and walking aids to people with mobility difficulties in Lahore." / "Each recipient was fitted by trained staff, who also explained how to use and care for the equipment."
8. **Computer Lab Opening.** Card: "A new learning lab opened its doors for digital skills training." Detail: "Ilm Foundation opened a computer lab in Islamabad to host its digital skills training for young people." / "The lab will be home to bootcamps in computer basics, freelancing and communication skills."
9. **Care Home Visit Day.** Card: "Volunteers spent a day with elderly residents, sharing time and tea." Detail: "Sukoon Care Society volunteers visited care home residents in Rawalpindi for an afternoon of conversation, tea and small gifts." / "Visits like these remind elderly citizens that they are valued members of the community."

### Data and content (approved)
- Gallery items are entered by the Admin only (Section 8.8); there is no outside content source or API.
- Each item has: image, title, short description, detailed description, related NGO, optional related programme, month and year, location, and a "Show in carousel" flag (see ARCHITECTURE Section 28). The carousel shows the flagged items (up to six, newest first); the story cards list all items.
- The Home Gallery masonry section (Section 4) links to this page; its photo `alt` text uses the item title.
- The sample content below is seed content; once real events are used, the Admin replaces it. Do not publish text describing events that did not happen.

### Not part of this design
Filters or search on the gallery, comments or likes, social sharing, image downloads, and a lightbox. A donate action is not placed on the gallery pages; the "View NGO" button leads to the NGO's causes.

### Approved decisions
1. The carousel advances automatically every 6 seconds with a Pause button; it stops under reduced motion.
2. Each slide shows a "Learn more" button.
3. The carousel shows items flagged "Show in carousel" (3 to 6 slides); cards are ordered newest first.
4. More than nine items use pagination (9 per page).
5. The detail page includes Previous and Next story links, a "More from this NGO" row, and a View NGO button.
6. Content is Admin-entered with the fields listed above.
## 6.6 NGO Listing Page ("NGOs")

**Status:** Designed from research of multi-NGO platforms and directories (themes and sector filters, location filters, sort options, one card per organization) and the original requirement ("list of other associated NGOs"). Copy is approved.

**Structure:** shared `_Navbar` → page header → filter bar → results → pagination → "List your NGO" band → shared `_Footer`.

1. **Page header** (Section 9.1): breadcrumb Home > NGOs; `h1` "Partner NGOs"; subtitle (approved: "Welfare organisations working with Give-AID. Choose one to see its causes and programmes."); the total count ("24 NGOs") shown as a small muted line.
2. **Filter bar** (Section 9.2) in one row on desktop: search field ("Search NGOs by name"), **Category** select (cause categories), **City** select, **Sort by** select (Name A to Z, Newest, Most raised), and a "Clear filters" link. Active filters appear as removable chips under the bar. The form is a normal GET form so it works without JavaScript.
3. **Results:** a muted line ("Showing 12 of 24 NGOs") and a grid of **NGO Cards** (Section 5): three columns on desktop, two on tablet, one on mobile; 12 per page.
4. **Pagination** (Section 9.3) below the grid.
5. **List your NGO band**: a soft panel (`--color-primary-soft`, `--radius-lg`) with a heading ("Is your organization working for those in need?"), one line ("Raise a query and our team will tell you how to join Give-AID."), and an outline button "Raise a query" linking to the Help Centre form (`#raise-query`). NGOs are added by the Admin; there is no public NGO signup.
6. **Empty state** (Section 9.5): "No NGOs match your filters" with a "Clear filters" button.

**Data:** active NGOs only; category chips and "Raised" figures come from active causes and successful donations (see the NGO Card rules). Sort and filter values travel in the query string. **Responsive:** on mobile the filter bar collapses behind a "Filters" button that opens a panel (search stays visible); cards go full width.

## 6.7 NGO Details Page

**Status:** Designed (research: cover and logo header, key facts, stacked content sections, a persistent donate card, as seen on multi-NGO platforms). Copy is approved.

**Structure:** `_Navbar` → NGO header → in-page section links → main column with an aside → related NGOs → `_Footer`.

1. **NGO header:** breadcrumb (Home > NGOs > name); a wide cover image (about 21:6, `--radius-lg`, neutral placeholder if missing) with the logo (`--size-avatar` or larger, circular, `--color-surface` ring) overlapping its bottom-left edge; beside it the name as `h1`, the city and province with a map-pin icon, and a "Registered NGO" badge (only when a registration number exists). Quick links (website, email, phone) as small icon links under the name.
2. **Key figures strip:** a bordered card with four equal items: Raised (Rs.), Active causes, Programmes, and Photos; numbers `--fs-xl`, `--color-primary`; labels `--fs-caption` muted. Zero values show 0.
3. **In-page links:** a horizontal row of anchors (About, Causes, Programmes, Gallery, Contact) that becomes sticky below the navbar on scroll; the current section is highlighted (`--color-primary` text and a 2px underline).
4. **Main column (about two thirds):**
   - **About:** `h2` "About {NGO}" and the description (plain paragraphs); registration number in muted text.
   - **Causes:** `h2` "Causes you can support"; Cause Cards (Section 6.10 card) in two columns; a "View all causes" link if more than four.
   - **Programmes:** `h2` "Programmes"; compact horizontal programme cards (Section 6.8), upcoming first.
   - **Gallery:** `h2` "Moments"; a grid of up to six photos linking to their Gallery stories; hidden if none.
5. **Aside (about one third, sticky on desktop):**
   - **Support card:** a short line ("Support the work of {NGO}"), a primary `ga-btn--donate` "Donate to this NGO" button that jumps to the Causes section, and a muted note ("Choose a cause, then donate in a few steps.").
   - **Contact card:** address, email, phone (links), website; a text link "Raise a query" to the Help Centre.
6. **More NGOs:** three NGO Cards ("Other partner NGOs").

**Responsive:** tablet and mobile use one column: header, figures (two by two), in-page links (horizontal scroll), support card, then sections, then contact card. **States:** an inactive or missing NGO shows a friendly "This NGO could not be found" message with a link to the NGO listing. **Accessibility:** one `h1`; sections use `h2`; in-page links are real anchors with visible focus.

## 6.8 Programmes Listing Page ("Our Programmes")

**Status:** Designed from the original requirement (programmes for Education, Health Care, and Privileged/Specially Challenged children, shown whether upcoming or conducted) and research of charity programme pages (two-column image-and-description layout, goals and impact per programme, clear status). Admin adds all programme content. Copy is approved.

**Structure:** `_Navbar` → page header → programme areas → filter bar → programme cards → pagination → closing CTA band → `_Footer`.

1. **Page header** (Section 9.1): breadcrumb; `h1` "Our Programmes"; subtitle (approved: "Education, health care and welfare programmes run by our partner NGOs. See what is coming up and what we have already done.").
2. **Programme areas:** three equal tiles (the original requirement's categories): **Education**, **Health Care**, **Specially Challenged Children**. Each tile: icon tile, title (`--fs-lg`), one line ("Learning and skills for every child.", "Medical camps and care for families.", "Support for children with special needs."), and a count ("12 programmes"). Selecting a tile applies that category filter (the selected tile gets a `--color-primary` border and tint). Other categories (for example Welfare and Fundraising Events) are available in the filter bar.
3. **Filter bar** (Section 9.2): a status control (segmented: Upcoming, Completed, All; default Upcoming), search, Category select, NGO select, and Sort (Soonest first; Newest first).
4. **Programme cards:** a two-column grid of **horizontal cards** on desktop (image about 40% on the left, content on the right); tablet: one column of horizontal cards; mobile: stacked cards (image on top).
   - Card content: image (4:3, `object-fit: cover`); a status chip ("Upcoming" in `--color-primary-soft`/`--color-primary-dark`, "Completed" neutral); category chip; title `h3` (`--fs-lg`, two lines); NGO name; a details row with calendar and map-pin icons (date range, location); a description clamped to three lines; and a **View details** outline button.
   - The whole card links to the programme page (the button is the stretched link, with the title in its accessible name). Hover/focus follow the shared card hover rule.
5. **Pagination:** 8 programmes per page.
6. **Empty state:** "No programmes found" with suggestions ("Try another category or view completed programmes").
7. A closing CTA band (Section 4) invites visitors to explore causes.

**Data:** active programmes of active NGOs; "Upcoming" means the start date is today or later; ordering and counts follow the filter. **Responsive and accessibility:** filter bar collapses behind a "Filters" button on mobile; area tiles become a horizontal scroll row; status is shown as text, not color alone.

## 6.9 Programme Details Page

**Status:** Designed (research: overview, goals, activities, impact, clear facts and a single participation action). Includes the original requirement "send interest to take part in upcoming programmes". Copy is approved.

**Structure:** `_Navbar` → breadcrumb and title block → main column with aside → related programmes → `_Footer`.

1. **Title block:** breadcrumb (Home > Programmes > title); status and category chips; `h1` title; NGO name as a link with its logo (small).
2. **Main column (about two thirds):**
   - Large image (16:9, `--radius-lg`).
   - **Overview:** `h2` "About this programme" and the description.
   - **Goals:** `h2` "What we aim to do" as a checklist (icon bullets, `--color-primary`).
   - **Who it helps:** a short paragraph.
   - **What happens:** `h2` "Activities" as a simple list or a vertical timeline for multi-day programmes.
   - **Photos:** up to six related gallery photos linking to their stories (hidden if none).
3. **Aside (about one third, sticky on desktop):**
   - **Key facts card:** a definition list: NGO, Category, Date (range), Location, Status.
   - **Participation card** (the interest feature), with these states:
     - Guest, upcoming: heading "Interested in taking part?", text ("Log in to tell the organizers you are interested."), and a `ga-btn--primary` "Log in to show interest" button (login with a safe return URL).
     - Signed in, upcoming, not yet sent: `ga-btn--primary` "I'm interested" (POST, large, full width) and a note ("Showing interest is not a registration or a guaranteed place. The organizers may contact you.").
     - Already sent: a success message ("Interest sent on {date}"), the button replaced by a disabled "Interest sent" state, and a link to My Programs.
     - Completed or inactive: an info message ("This programme has ended.") with a link to the Gallery.
   - **Help link:** "Questions? Raise a query".
4. **More from this NGO:** up to three compact programme cards.

**Responsive:** one column on tablet and mobile; the participation card moves directly under the title block on mobile so the action stays visible. **States:** unknown or inactive programme shows a friendly "Programme not found" with a link to the listing. **Accessibility:** the interest button announces its result in a polite status region; success is not conveyed by color alone.

## 6.10 Causes Page (Choose a Cause)

**Status:** Designed from the original requirement (Donate Us with Amount and Cause list: Children, Education, Disabled, Women, Youth, Elderly, and more) and research of donation marketplaces (theme browsing, "closest to goal" and "newest" sorting, funding progress on every card). Copy is approved.

**Entry points:** every "Donate Now" button (navbar, Hero, CTA bands) and every "Donate" link opens this page. It is the start of the donation flow; guests are asked to log in when they begin a donation and return through a safe local return URL.

**Structure:** `_Navbar` → page header → category tiles → filter bar → Cause Cards → pagination → `_Footer`.

1. **Page header** (Section 9.1): breadcrumb; `h1` "Choose a cause"; subtitle ("Every donation goes to the cause you pick. Pick one and give in a few steps.").
2. **Category tiles:** one tile per cause category, shown as a wrapping grid (four columns desktop, two tablet and mobile) or a horizontal scroll row on mobile: icon tile, category name, count of active causes. "All causes" is the first tile. The selected tile is highlighted. Examples: Children Welfare, Education, Disabled Persons, Women Empowerment, Youth Development, Elderly Care, Health Care, Specially Challenged Children.
3. **Filter bar** (Section 9.2): search, NGO select, and Sort (Closest to goal, Newest, Most raised, Target: high to low).
4. **Cause Cards:** the Featured Causes card (Section 4): three columns desktop, two tablet, one mobile; 9 per page. A cause at or above its goal shows a "Goal reached" chip while its Donate button remains available (approved: donations stay open after the goal is reached).
5. **Pagination** and **empty state** (Sections 9.3 and 9.5).

**Data:** active causes of active NGOs; progress is computed on the server (rounded, clamped 0 to 100, zero goal handled).

## 6.11 Cause Details Page

**Status:** Designed (research: story and progress on the left, a persistent donate box on the right, the organization shown next to the project). Copy is approved.

1. **Title block:** breadcrumb (Home > Causes > name); category chip; `h1` name; NGO link with small logo.
2. **Main column (about two thirds):** large image (16:9); a **progress block** (a card with the raised and goal amounts in `--fs-xl`, a pill progress bar with the percentage, and "{n} donations" if available); **About this cause** (description); **How your donation helps** (optional list, content set by the Admin, not invented); **NGO card** (logo, name, city, "View NGO" outline button).
3. **Aside (about one third, sticky on desktop): donate card.** Heading "Donate to this cause"; quick amount buttons (outline pills: Rs. 500, 1,000, 2,500, 5,000) and a custom amount field with an "Rs." prefix; the selection updates the button label; primary `ga-btn--donate` "Donate Rs. {amount}" (full width) that opens the donation page (Section 6.12) with the cause and amount prefilled; a note ("This is a demo payment. No real money is charged."). Preset amounts come from the Admin donation settings.
4. **Related causes:** three Cause Cards ("More causes you may like").

**Responsive:** one column on tablet and mobile; the donate card moves directly under the title block, and a compact sticky "Donate" bar may appear at the bottom on mobile once the card scrolls out of view. **States:** unknown or inactive cause shows "Cause not found" with a link to the Causes page.

## 6.12 Donation Flow

**Status:** Designed from the original requirement and its sample donation snapshot (choose a cause, amount, card details with proper validation, dummy transaction) and best-practice research (few steps, preset amounts, visible summary, trust and demo note). Only signed-in users donate (guests are sent to Login and return to the same page).

### Donation page
**Structure:** `_Navbar` → page header (breadcrumb, `h1` "Make a donation") → two columns → `_Footer`.

**Left: form** (a card with numbered sections; one page, not a multi-page wizard):
1. **Cause:** the chosen cause shown as a compact summary row (thumbnail, name, NGO) with a "Change" link to the Causes page; if opened without a cause, a category select and a cause select are shown instead.
2. **Amount:** preset amount buttons (Rs. 500, 1,000, 2,500, 5,000) and a custom amount field with an "Rs." prefix; the selected preset is highlighted; helper text for any minimum or maximum (set by the Admin).
3. **Payment method:** two radio cards, **Credit card** and **Debit card**, with icons.
4. **Card details:** card number (digits only, auto-spaced, `inputmode="numeric"`, `autocomplete="cc-number"`), name on card, expiry (MM/YY), and CVV (masked). A visible **demo notice** (info alert): "This is a demo payment. No real money is charged and your card details are not stored." Under it, a collapsible "Test card numbers" disclosure lists: success `4242 4242 4242 4242`, payment fails `4000 0000 0000 0002`, payment pending `4000 0000 0000 0010` (any future expiry and any 3-digit CVV; any other valid card number succeeds).
5. **Options:** a checkbox "Make this donation anonymous" (approved). The choice is stored with the donation; donor names are never shown publicly either way, and only the Admin can see who donated.
6. **Submit:** full-width `ga-btn--donate` "Donate Rs. {amount}"; the loading state shows a spinner and disables the button to prevent double submission.

**Validation (server and client):** the card number must pass a Luhn check and have a valid length; expiry must be a future month; CVV must have 3 or 4 digits; name and amount are required; the amount must be a positive number within limits. Errors follow the form pattern (Section 6.4) with an error summary; card data is never stored or logged.

**Right: sticky Donation summary card:** cause thumbnail, cause name, NGO, amount line, total, a small lock icon with "Demo payment", and a text link "Need help? Raise a query". On mobile the summary appears at the top as a collapsed panel showing the total.

### Result pages
Shown in the same card layout, centered (max width about 560px):
- **Success:** large check icon (`--color-success` with text), `h1` "Thank you for your donation" (approved: "Thank you, {first name}!" unless anonymous), a receipt panel (reference number, date and time, cause, NGO, amount, payment method "Card (demo)", status), a line "A confirmation has been sent to {email}", and buttons: "View my donations" (primary), "Donate again" (outline).
- **Failed:** error icon, `h1` "Payment could not be completed", a plain reason (demo-friendly), buttons "Try again" (keeps cause and amount) and "Raise a query".
- **Pending:** info icon, `h1` "Your payment is pending", a short explanation, a link to My Donations where the status will update.

**Accessibility:** form fields follow the shared form rules; results use `role="status"`/`role="alert"`; the summary is announced; payment fields have autocomplete tokens; no sensitive value is echoed back.

## 6.13 About Us Sub-pages

**Status:** Designed (research: mission, team, supporters, and impact pages work best with short sections, photos of real people, and visible proof). All content is Admin-editable (PRD Section 7.2); team members, open positions, and milestones have approved data models (ARCHITECTURE Section 28). Copy is approved.

**Shared template:** `_Navbar` → page header (breadcrumb Home > About Us > page; `h1`; subtitle) → **About sub-navigation** (a horizontal pill list of the seven About links; the current page highlighted; scrolls sideways on mobile) → page body → CTA Band (Section 4) → `_Footer`. The Read About Us page is Section 6.1.

| Page | Body layout |
|---|---|
| What We Do | Introduction paragraph; the six service cards from Section 6.1; a link to the Programmes page |
| Our Mission | A large mission statement (`--fs-xl`, left accent line) and a vision statement; four value cards (icon, title, one line): Transparency, Compassion, Accountability, Inclusion |
| Our Team | A grid of team cards (four columns desktop, two tablet, one mobile): square photo (`--radius-lg`, initials placeholder if missing), name (`--fs-md`, semibold), role (muted), a two-line bio; optional "Leadership" and "Team" groups |
| Career With Us | Intro paragraph; "Why join us" three small cards; **Open positions** as rows (title, type, location, "Apply" link to the Contact page with the subject pre-filled); empty state ("No open positions right now. You can still introduce yourself through the Contact page.") |
| Our Achievements | A row of four stat cards (numbers from the database where possible), a vertical **timeline** of milestones (year, title, one line; a `--color-primary` line and dots), and an optional recognitions list |
| Our Supporters | A thank-you paragraph; the corporate partner logo grid (links to Our Partners); optional named individual supporters list; a "Become a supporter" button to the Causes page |

**Responsive and accessibility:** single column on mobile; tables and grids reflow; the sub-navigation is a `nav` with `aria-current`; photos have meaningful `alt`.

## 6.14 Our Partners Page

**Status:** Designed from the original requirement ("companies associated with the organisation must be listed with logos"). Copy is approved.

1. **Page header** (Section 9.1): breadcrumb; `h1` "Our Partners"; subtitle (approved: "Companies and organisations that help Give-AID reach more people.").
2. **Filter chips** by partnership type (All, Corporate Sponsor, CSR Sponsor, Technology Partner, Healthcare Partner, and so on); chips scroll sideways on mobile.
3. **Partner grid:** four columns desktop, three tablet, two mobile; each card: logo tile (original colors, `object-fit: contain`, height `--size-logo-h` plus padding), name (`--fw-semibold`), partnership type chip, a two-line description, and a "Visit website" link with an external-link icon (opens in a new tab with `rel="noopener noreferrer"`; hidden if there is no URL).
4. **Become a partner band:** soft panel with a heading ("Want to partner with Give-AID?"), a line, and a "Raise a query" button to the Help Centre form.
5. **Empty state:** "Our partners will appear here soon."

## 6.15 System Pages (404, 403, 500, Maintenance)

A centered card (max width about 560px) between the shared `_Navbar` and `_Footer`: a large status number (`--fs-3xl`, `--color-primary`), a heading (`--fs-xl`), one friendly sentence, and buttons ("Back to Home" primary; "Contact us" outline). Copy: 404 "We could not find that page"; 403 "You do not have access to this page"; 500 "Something went wrong on our side" (never show technical details); Maintenance "We are making improvements. Please check back soon." The Admin area uses the same pages inside its own layout. Pages have a `<title>` that states the error and a single `h1`.

**Newsletter pages:** the unsubscribe link in the newsletter welcome email opens a centered card with an icon, the heading "You have been unsubscribed" and one line ("You will no longer receive emails from Give-AID."), plus two buttons: "Subscribe again" (outline) and "Back to Home" (primary). An invalid or expired link shows "This link is not valid" with a link to Home.

---

# 7. User Dashboard (My Account)

**Status:** Designed from the owner's list: My Profile, My Donations, My Programs, Invite Friends, My Queries, Logout. All content is dynamic (loaded for the signed-in user only); this section defines the design. Logic and data rules are in `ARCHITECTURE.md` and `PRD.md`. Copy is approved.

## 7.1 Shell (shared by all account pages)
Pages sit between the shared `_Navbar` and `_Footer`; there is no separate dashboard layout file other than a partial for the account navigation.

- **Desktop (992px and above):** two columns inside the page container: a left **account navigation** card (about one quarter) and the content area (three quarters), gap `--space-6`. The navigation card is sticky below the navbar.
  - **User summary** at the top of the card: a circular avatar with the user's initial (`--size-avatar`, `--color-primary` fill, `--color-on-dark` text), the full name (`--fw-semibold`), the email (`--fs-small`, muted, truncated), and "Member since {month year}".
  - **Links** (each row `--size-touch` high, icon plus label): My Profile, My Donations, My Programs, Invite Friends, My Queries, then a separated **Logout** (a POST form button styled as a quiet row, `--color-text-muted`; no confirmation dialog). The current page has a `--color-primary-soft` background, `--color-primary` text, `--fw-semibold`, and `aria-current="page"`.
- **Tablet and mobile:** the navigation becomes a horizontal, scrollable row of pill links above the content (the user summary shrinks to a one-line greeting); Logout is the last pill.
- **Content area:** an inner page header (Section 9.1 without the band: breadcrumb "Home > My Account > page", `h1`, one-line description) and cards (`--color-surface`, `1px solid var(--color-border)`, `--radius-lg`, padding `--space-5`).
- The navbar user menu (Section 2.4) lists the same six items plus **Admin Panel** for Admin users.
- Guests who open an account URL are sent to Login and return to it afterwards.

## 7.2 My Profile
- **Overview strip** (three stat cards in a row, one column on mobile): Total donated (successful donations, Rs.), Donations made, Programmes of interest.
- **Profile card:** a read-only view (label and value rows: Full name, Email, Phone number, Date of birth, Address, Profession) with an **Edit profile** outline button; editing swaps the rows for the same fields as the Complete Profile form (Section 6.4; email is read-only) with **Save changes** (primary) and **Cancel**. Success appears as a toast and the card returns to read mode.
- **Incomplete profile banner:** an info alert at the top of the card ("Your profile is not complete.") with a "Complete profile" link, shown only when needed.
- **Change password card** (local accounts only): Current password, New password, Confirm new password (all with the show/hide toggle) and an "Update password" button. Google-only accounts see a note instead ("You sign in with Google, so there is no password to change.").
- **Account actions:** none beyond the above (account deletion is not included).

## 7.3 My Donations
- **Summary row:** Total donated, Number of donations, Causes supported (stat cards).
- **Filter row:** Status select (All, Success, Pending, Failed), Year select, and a "Clear" link. The page uses a GET form.
- **Desktop table** (`--color-surface` card; header row in `--color-bg`; rows separated by `--color-border`): Date, Cause (with NGO beneath in muted text), Amount (right aligned, `--fw-semibold`), Method ("Card (demo)"), Status (badge), and a **View** link. **Mobile:** each donation becomes a card (cause and amount on the first line, date and status beneath, a "View receipt" link).
- **Status badges** use Section 9.4 (Success, Pending, Failed).
- **Receipt page** (View): a centered card with the reference number, date and time, cause (link), NGO (link), amount, method, status, and a "Back to my donations" link; for failed payments a "Try again" button. A "Print receipt" action is optional (not included).
- **Empty state:** "You have not made a donation yet" with a Donate Now button (`ga-btn--donate`). Pagination: 10 rows per page.
- Users see only their own donations. Pages show a muted note that payments are a demo.

## 7.4 My Programs
- A list of the programmes for which the user sent interest, newest first. **Desktop:** table with a thumbnail and title (with NGO), Date and location, Programme status (Upcoming/Completed chip), Interest sent on, and actions (**View programme**, **Withdraw interest** for upcoming ones). **Mobile:** cards with the same content.
- Withdraw opens a small confirmation modal (Section 9.6) and returns a toast.
- Helper text near the top: "Showing interest is not a registration. The organizers may contact you."
- **Empty state:** "You have not shown interest in any programme yet" with a "Browse programmes" button.

## 7.5 Invite Friends
- **Form card:** `h2` "Invite a friend", a line ("Send a friendly email inviting someone to join Give-AID."), **Friend's email** (single field), **Personal message** (optional textarea with a `0 / 300` counter), and a **Send invitation** primary button. Below the button a small preview toggle ("Preview the email") shows the invitation text read-only.
- Notes: "We only use this address to send your invitation." and the sending limit ("You can send up to 5 invitations per day, and the same friend only once every 7 days.").
- **Success:** a toast and a status alert ("Invitation sent to {email}"), and the form resets. Errors follow the form pattern.
- **Sent invitations** (invitation tracking is approved): a table or cards with the email, the date, and a status badge (Sent, Failed); an empty state ("You have not invited anyone yet").
- One recipient per submission; no bulk upload and no referral rewards.

## 7.6 My Queries
- **List:** queries the user submitted while signed in, newest first. Each row/card: Subject, date raised, a status badge (New, Replied, Closed), and for unanswered queries "Reply expected by {date and time}" (24 hours after submission). A **View** link opens the query.
- **Query page:** a conversation view: the user's message in a card (name, date, text), then, if answered, the team's reply in a second card with a "Give-AID team" label and the reply date; status shown at the top; if unanswered, a muted line ("We reply within 24 hours."). A "Back to my queries" link and a **Raise another query** button (to the Help Centre form).
- **Empty state:** "You have not raised any queries" with a "Raise a query" button.
- Users never see other people's queries; queries submitted as a guest do not appear here.

## 7.7 Responsive and accessibility (all account pages)
- Navigation, cards, tables, and forms reflow as described; touch targets stay at least `--size-touch`.
- Each page has one `h1`; the account navigation is a `nav` with `aria-label="My account"`; badges include text; tables have proper headers and are replaced by cards on narrow screens rather than scrolling sideways.
- Success and error feedback uses toasts plus inline `role="status"`/`role="alert"` messages.

---

# 8. Admin Area

**Status:** Designed. Covers the shared Admin layout files (sidebar and footer) and every Admin module listed in the original requirement plus the modules added since. All screens use the same tokens as the public site (Section 1). The data fields shown are approved (see `ARCHITECTURE.md` Section 28).

## 8.1 Original requirement mapping (Admin module)
| Original requirement | Admin screen |
|---|---|
| Donation: list or other category the user can pick (for example Children Welfare, Disabled Person) | Causes and Categories (8.5) |
| Other Partners listed with logos | Partners (8.7) |
| About Us with sub links whose information the Admin can edit (What We Do, Our Mission, Our Team, Career With Us, Our Achievements, Our Supporters, Read About Us) | Content (8.9) |
| Contact Us page | Content, contact details (8.9) |
| View all registered members | Users (8.12) |
| Donate Us link with Amount and Cause (Children, Education, Disabled, Women, Youth, Elderly, and so on) | Causes and Categories, and Donation settings (8.5) |
| List of other associated NGOs; Admin can add NGO details | NGOs (8.4) |
| Our Programmes (Education, Health Care, Privileged/Specially Challenged children) | Programmes (8.6) |
| Replying to queries | Queries (8.11) |
| Gallery of programme images added by the Admin | Gallery (8.8) |
| Edit partner, about us, help centre, contact us, donation link | Partners, Content, FAQs (8.10), Contact details, Donation settings |

## 8.2 Shared layout files (Admin layout only)
`Areas/Admin/Views/Shared/_AdminLayout.cshtml` contains: skip link, `_AdminSidebar`, a top bar, the content area, and `_AdminFooter`. The public `_Navbar` and `_Footer` never appear in Admin pages.

### Sidebar (`_AdminSidebar.cshtml`)
- **Desktop (992px and above):** fixed on the left, width about 16rem, full height, background `--color-surface-dark`, text `--color-on-dark-muted`. The top shows the Give-AID wordmark (links to the Dashboard) and a small "Admin" label.
- **Groups** (small uppercase group labels in `--color-on-dark-muted` with `--ls-caps`, `--fs-caption`):
  - Overview: Dashboard
  - Content: NGOs, Causes, Programmes, Partners, Gallery, Content, FAQs, Testimonials
  - People and money: Users, Donations, Programme interests, Invitations, Newsletter
  - Support: Queries (with a count badge of New queries)
- **Item:** icon plus label, height `--size-touch`, `--radius-sm`; hover background `--color-border-on-dark`; the current item has a `--color-primary` background, `--color-on-dark` text and `aria-current="page"`. Count badges use `--radius-pill` with `--color-on-dark` text on `--color-primary` (orange stays reserved for Donate).
- **Bottom:** "View website" link (opens in a new tab) and **Logout** (POST).
- **Tablet and mobile:** the sidebar becomes an off-canvas drawer opened by a hamburger in the top bar; it closes on Esc, outside tap, or link tap; a dimming layer uses `--color-overlay-soft`; focus is trapped while open.

### Top bar
Height `--size-touch-lg` plus padding; `--color-surface`, bottom border `--color-border`. Left: hamburger (below 992px) and the page breadcrumb. Right: the admin's name with an avatar initial and a small dropdown (View website, Logout).

### Footer (`_AdminFooter.cshtml`)
A slim bar at the bottom of the content area: "© {year} Give-AID Admin" on the left and a "Back to website" link on the right (`--fs-small`, `--color-text-muted`), `--color-surface`, top border `--color-border`.

## 8.3 Page patterns (used by every module)
- **Content area:** background `--color-bg`, padding `--space-5` (`--space-4` on mobile), max width about 1280px.
- **Page header:** `h1` (`--fs-h2`), a one-line description (`--color-text-muted`), and on the right the primary action (for example "Add NGO", `ga-btn--primary`).
- **Toolbar** (list pages): search, filter selects (status and module-specific), a result count, and a clear link; a GET form.
- **Data table** (Section 9.7): in a card; sticky header; row actions as icon buttons with tooltips and accessible names (Edit, Activate/Deactivate, Delete when allowed); status badges (Section 9.4); pagination (10 to 20 rows). **Mobile:** each row becomes a card.
- **Form pages:** a card with sections and a two-column grid on desktop (one column on mobile); labels above fields; helper text under fields; an image field shows a preview, the allowed formats and size, and a remove option; a **sticky action bar** at the bottom with **Save** (primary) and **Cancel**; unsaved-changes warning is optional.
- **Destructive actions:** deactivate and delete use a confirmation modal (Section 9.6) and a POST with anti-forgery. NGOs, Causes, and Programmes are deactivated (soft); Gallery items and Partners may be deleted permanently (RULES Section 7); donation records are never deleted.
- **Feedback:** success and error toasts (Section 9.8) plus inline field errors; empty states (Section 9.5) with a "Create the first {item}" button.

## 8.4 NGOs
- **List columns:** logo, name, city, registration number, active causes, programmes, status.
- **Form:** name, description, logo and cover image uploads, contact email and phone, address, city and province, registration number, status (Active/Inactive).

## 8.5 Causes, Categories, and Donation settings
- **Tabs** at the top: Causes, Cause categories, Programme categories, Donation settings (links to pages, not scripts).
- **Causes list columns:** image, name, category, NGO, target, raised, a small progress bar, status. **Form:** name, category (select), NGO (select), description, "How your donation helps" (optional text, one point per line), target amount, image, status, and a "Featured" toggle.
- **Cause categories:** a simple list (name, icon choice, order, number of causes, status) with add, edit, and deactivate; examples: Children Welfare, Education, Disabled Persons, Women Empowerment, Youth Development, Elderly Care, Health Care, Specially Challenged Children. **Programme categories** work the same way (Education, Health Care, Specially Challenged Children, Welfare, Fundraising Events, Other).
- **Donation settings:** a small form for the preset amount buttons (a list of amounts), and the minimum and maximum donation amount (stored in the DonationSetting record). Defaults: presets Rs. 500, 1,000, 2,500, and 5,000; minimum Rs. 100; maximum Rs. 500,000.

## 8.6 Programmes
- **List columns:** image, name, category, NGO, start and end dates, location, interests count, status.
- **Form:** name, category (Education, Health Care, Specially Challenged Children, Welfare, Fundraising Events, and others), NGO, overview description, goals (a repeating list), who it helps, activities, start and end dates, location, image, status. The page content (Programme Details, Section 6.9) comes from these fields.

## 8.7 Partners
- **List columns:** logo, name, partnership type, website, status. **Form:** name, logo upload, website URL, description, partnership type, status. Permanent delete is allowed (with confirmation).

## 8.8 Gallery
- **List:** a thumbnail grid or table (image, title, NGO, date). **Form:** image upload, title, short description, detailed description, NGO, related programme (optional), month and year, location. Permanent delete is allowed. (Content source and extra fields: Section 6.5 data notes.)

## 8.9 Content (About Us, Contact details, other public text)
- A list of editable pages: What We Do, Our Mission, Our Team, Career With Us, Our Achievements, Our Supporters, Read About Us, Contact details, and shared texts used on public pages (for example the closing CTA lines). Each row shows the page name, last edited date, and an Edit button.
- **Editor:** title, summary line, and body as plain text paragraphs (no raw HTML); a preview link opens the public page. Pages with structured items show a repeating-items editor under the body: Our Team (team members: photo, name, role, bio, group, order, status), Career With Us (open positions: title, type, location, short description, order, status), and Our Achievements (milestones: year, title, one line, order, status). Team members, positions, and milestones may be deleted permanently (with confirmation).
- **Contact details form:** address, email, phone, office hours; these feed the navbar, footer, and Contact Us page.

## 8.10 FAQs
- Two areas: **Categories** (name, order, published) and **FAQs** (question, answer as plain text, category, order, published, "Common question" toggle). List columns: question, category, common (yes or no), order, status. Reordering uses an order number (drag and drop is optional later). Preview opens the Help Centre.

## 8.11 Queries
- **Inbox list:** status tabs (New, Replied, All), a search box, and columns: Subject, From (name and email), Received, Age, Status. A New query older than the reply target shows an "Overdue" badge (approved, 24 hours).
- **Query page:** a header with the subject and sender; the message card; the reply history; and a **Reply composer** (a textarea, a "Send reply" primary button, and a line "Your reply is emailed to {email}. Target: within 24 hours."). After sending, the status changes to Replied and a toast confirms. A secondary action marks a query as Closed.
- Admins never see or edit sender passwords or tokens.

## 8.12 Users
- **Read-only list:** name, email, phone, registered date, donations count, profile complete (yes or no). Search and filters (registered date range). No passwords or tokens are ever shown. A detail card (optional) shows the profile fields and recent activity.

## 8.13 Donations
- **Read-only list:** date, donor (or "Anonymous" label for admin-only context), cause, NGO, amount, method (card, demo), status, reference. **Filters:** status, NGO, cause, date range. A totals row above the table (count and total amount of successful donations, labeled "demo"). Raw card data is never available. CSV export is not included.

## 8.14 Programme interests and Invitations
- **Programme interests (read-only):** columns programme, user name and email, phone, submitted on; filter by programme; a programme summary header shows the number of interested users. No approval workflow.
- **Invitations:** sender, recipient email, date, status; read-only.

## 8.15 Dashboard
- **Stat cards** (four per row on desktop, two on tablet and mobile): NGOs, Active causes, Programmes, Registered users, Donations (demo total, Rs.), and Open queries (with the overdue count).
- **Panels:** Recent donations (5 rows), Recent queries (5 rows, with a "Reply" link), and Quick actions (Add NGO, Add programme, Add cause, Upload gallery photo).
- No charts are required (no extra library).

## 8.16 Testimonials
- **List columns:** avatar, author, organization, order, status. **Form:** quote (up to about 220 characters), author name, role or organization, avatar upload, display order, status (Active/Inactive). Testimonials are entered only by the Admin (no public submission) and may be deleted permanently (with confirmation). The Home carousel shows active items in order.

## 8.17 Newsletter subscribers
- **Read-mostly list:** email, subscribed on, status (Active/Unsubscribed); a search box and a status filter; the total count of active subscribers above the table. The Admin can deactivate or reactivate an address; addresses are not edited or deleted. No campaign sending is built now.

## 8.18 Admin responsive and accessibility
- Below 992px: off-canvas sidebar, tables become cards, forms become one column, and the sticky action bar stays at the bottom with full-width buttons.
- Every icon button has an accessible name; tables use real headers; modals trap focus; keyboard order follows the visual order; status is never conveyed by color alone.

---

# 9. Shared UI Patterns

These patterns are reused across the public site, the User Dashboard, and the Admin area. All values come from the tokens in Section 1.

## 9.1 Inner page header
Used on inner public pages (NGOs, Programmes, Causes, Partners, About sub-pages, dashboard pages). A band on `--color-bg` with padding `--space-7` at the top and `--space-5` at the bottom: breadcrumb (9.9), `h1` (`--font-heading`, `--fs-h1`, `--fw-medium`, `--color-heading`), an optional subtitle (`--fs-md`, `--color-text-muted`, max width about 640px), and an optional right-aligned action. A `1px solid var(--color-border)` line may separate it from the content. Pages that have their own hero (Help Centre, Contact Us, Gallery) do not use it.

## 9.2 Filter bar
A card or plain row above result lists: search field (pill, magnifier icon, visible or hidden label), selects (height `--size-touch`, `--radius-sm`), sort select, and a "Clear filters" link. Active filters appear as removable chips (`--color-primary-soft`, `--color-primary-dark`, an x button with an accessible name). It is a normal GET form, so results work without JavaScript. On mobile the search stays visible and the other controls sit in a panel opened by a "Filters" outline button (with a count of active filters).

## 9.3 Pagination
A `<nav aria-label="Pagination">` with Previous, page numbers, and Next as buttons or links (height and width `--size-touch`, `--radius-sm`, `1px solid var(--color-border)`); the current page is filled with `--color-primary` and `--color-on-dark` text with `aria-current="page"`; ellipsis for long ranges; disabled Previous/Next are dimmed. Centered below the list. On mobile it shows Previous, "Page X of Y", and Next.

## 9.4 Status badges
Small pills (`--radius-pill`, `--fs-caption`, `--fw-medium`, padding `--space-1` by `--space-3`) always with text:

| Status | Style |
|---|---|
| Success, Completed (donation), Replied, Active | `--color-success` text on a soft green tint (`--color-primary-soft`) |
| Pending, Warning, Overdue | `--color-warning` text on a neutral light background with a warning icon |
| Failed, Error, Inactive (blocking) | `--color-error` text on a neutral light background with an error icon |
| New, Info | `--color-info` text on a neutral light background |
| Upcoming | `--color-primary-dark` text on `--color-primary-soft` |
| Completed (programme), Closed, Inactive | `--color-text-muted` text on `--color-bg` with a border |

## 9.5 Empty states
A centered block inside the container or card: an icon tile (`--size-icon-tile`, `--color-primary-soft`), a short heading (`--fs-lg`), one explanatory line (`--color-text-muted`), and, where useful, one primary or outline button ("Clear filters", "Browse programmes", "Add the first NGO"). Never leave a blank area.

## 9.6 Confirmation modal
A centered dialog: `--color-surface`, `--radius-lg`, padding `--space-6`, max width about 28rem, over a dimming layer (`--color-overlay-soft`). Content: title, one sentence describing the consequence, and two buttons (the confirming action on the right, destructive actions use a `--color-error` outline or fill, and a neutral Cancel). It traps focus, closes on Esc and on Cancel, returns focus to the trigger, and is announced with `role="dialog"`/`aria-modal="true"`.

## 9.7 Data table
`<table>` inside a card with a sticky header row (`--color-bg`, `--fw-semibold`, `--fs-small`), row separators `--color-border`, row hover `--color-primary-soft` (subtle), cell padding `--space-3` to `--space-4`, numbers right aligned, an actions column with icon buttons. Sortable columns show a sort icon and `aria-sort`. Below 768px the table becomes a stack of cards (label and value pairs), not a sideways scroll.

## 9.8 Toasts and alerts
- **Alert** (inline): icon, text, optional close button; colors from `--color-success`, `--color-warning`, `--color-error`, `--color-info` with a soft tinted background and a matching 1px border; `role="alert"` for errors and `role="status"` for the rest.
- **Toast:** appears at the top right on desktop and at the bottom on mobile, `--color-surface`, `--radius-md`, `--shadow-md`, a leading status icon, max width about 24rem. Success toasts close after about 6 seconds; error toasts stay until closed; a close button is always present. Pause the timer on hover and focus. No motion under reduced motion.

## 9.9 Breadcrumb
`<nav aria-label="Breadcrumb">` with an ordered list: links in `--color-primary` (`--fs-small`), separated by chevron icons (`aria-hidden`), the current page in `--color-text-muted` with `aria-current="page"`. On mobile it may truncate the middle items.

## 9.10 Cards and chips (reference)
Card radius `--radius-lg` (small panels `--radius-md`), border `1px solid var(--color-border)`, hover lift `--lift`; chips use `--radius-pill`, `--fs-caption`, `--color-primary-soft` background. See the NGO Card (Section 5), Cause Card (Featured Causes), Programme tile (Our Programmes), and Story card (Section 6.5).

## 9.11 Loading and disabled states
Buttons show a spinner and become disabled while submitting; lists may show skeleton blocks (`--color-primary-soft`, `--radius-md`) while data loads, without shimmer under reduced motion; disabled controls are dimmed (about 50% opacity) and not focusable.

## 9.12 Not included (future, outside the PRD)
Blog or news, a volunteer signup, an events calendar, site-wide search, dark mode, Urdu or multi-language support, social sharing, live chat, and online receipts as PDFs. They are listed only so that nobody assumes they exist.

---

# 10. Asset Conventions

Owner-supplied assets referenced in this document. No stock substitutes may be used without owner approval; keep missing-asset fallbacks neutral and layout-safe. Upload validation, authorization, and storage policy are covered by `RULES.md` Section 14.

| Folder | Contents |
|---|---|
| `wwwroot/fonts/` | Self-hosted Poppins and Inter WOFF2 files |
| `wwwroot/images/hero/` | Four photos for the Hero mosaic |
| `wwwroot/images/welcome/` | `about-main.jpg`, `about-secondary.jpg` |
| `wwwroot/images/home/` | `closing-cta-bg.jpg` (Home Closing CTA) |
| `wwwroot/images/mission-bg.jpg` | What We Do background |
| `wwwroot/images/programmes/` | Programme photos for Our Programmes |
| `wwwroot/images/about/` | `join-mission-bg.jpg` (About Us CTA band) |
| `wwwroot/images/help/` | `help-hero.jpg` (Help Centre hero) |
| `wwwroot/images/contact/` | `contact-hero.jpg` and optional resized variants |
| `wwwroot/uploads/ngos/` | Admin-uploaded NGO logos and covers |
| `wwwroot/uploads/programs/` | Admin-uploaded programme images |
| `wwwroot/uploads/gallery/` | Admin-uploaded gallery photos |
| `wwwroot/uploads/testimonials/` | Admin-uploaded testimonial avatars |
| `wwwroot/uploads/team/` | Admin-uploaded team member photos |
| `wwwroot/uploads/partners/` | Admin-uploaded corporate partner logos |

The database stores relative paths for uploaded files only.

---

# 11. Completion Status and Tracker

## 11.1 Owner-specified designs (implement exactly as specified)
The owner supplied reference layouts or written instructions for these pages. Implement them as specified here; only colors, typography, and shared layout files differ from the references (those always come from Section 1 and Section 2).

| Owner instruction | Specification |
|---|---|
| About Us page, layout from a reference page | Section 6.1 |
| Contact Us page: full-width responsive hero with an image, then the reference layout, and Raise a Query in the closing CTA | Section 6.3 |
| Register, Login, and Forgot Password with a Continue with Google button, fully responsive | Section 6.4 |
| Gallery: top sliding carousel, story cards, large-image detail page | Section 6.5 |
| Help Centre from a reference layout with FAQs managed by the Admin and the Raise a Query form with a 24-hour reply statement | Section 6.2 |
| Navbar (two rows, About Us panel), Footer (dark green, four columns), Hero, Welcome, and every Home section | Sections 2.4, 2.5, and 4 |
| User Dashboard: My Profile, My Donations, My Programs, Invite Friends, My Queries, Logout | Section 7 |
| Admin panel files and every Admin module from the original document | Section 8 |

## 11.2 Sections designed by research
For pages without an owner reference (NGO listing and details, Programmes listing and details, Causes and Cause details, the donation flow, About sub-pages, Our Partners, system pages, the Home Closing CTA, and the shared UI patterns), the design follows common patterns of nonprofit and multi-NGO donation websites: a clear donate action on every page, programmes presented with goals and status, organization profiles with key facts and a persistent donate card, browsing donation causes by theme with progress and sorting, preset donation amounts with a visible summary, and trust signals (registration shown only when it exists, demo-payment notices). Theme, colors, and typography are always the finalized Give-AID tokens.

## 11.3 Page and section tracker
Status values: **Designed and approved** (specified in this document and approved by the owner on 8 October 2026) and **Later** (outside the current PRD scope).

### Public website
| Item | Where | Status |
|---|---|---|
| Navbar, Footer (including newsletter signup) | 2.4, 2.5 | Designed and approved |
| Home: Hero, Welcome, Featured Causes, What We Do, Partner NGOs, Our Programmes, Testimonials, Gallery, Corporate Partners, Closing CTA | 4 | Designed and approved |
| About Us (Read About Us) | 6.1 | Designed and approved |
| About sub-pages (What We Do, Our Mission, Our Team, Career With Us, Our Achievements, Our Supporters) | 6.13 | Designed and approved |
| Help Centre (with FAQs and Raise a Query) | 6.2 | Designed and approved |
| Contact Us | 6.3 | Designed and approved |
| Register, Login, Forgot and Reset Password, Complete Profile | 6.4 | Designed and approved |
| Gallery and Gallery Detail | 6.5 | Designed and approved |
| NGO listing, NGO details | 6.6, 6.7 | Designed and approved |
| Programmes listing, Programme details (with interest) | 6.8, 6.9 | Designed and approved |
| Causes, Cause details | 6.10, 6.11 | Designed and approved |
| Donation flow and result pages | 6.12 | Designed and approved |
| Our Partners | 6.14 | Designed and approved |
| System pages and newsletter unsubscribe pages | 6.15 | Designed and approved |

### User Dashboard
| Item | Where | Status |
|---|---|---|
| Account shell and navigation | 7.1 | Designed and approved |
| My Profile (view, edit, change password) | 7.2 | Designed and approved |
| My Donations and receipt | 7.3 | Designed and approved |
| My Programs (including withdraw interest) | 7.4 | Designed and approved |
| Invite Friends (message field, limits, tracking) | 7.5 | Designed and approved |
| My Queries | 7.6 | Designed and approved |

### Admin area
| Item | Where | Status |
|---|---|---|
| Admin layout, Sidebar, Footer | 8.2 | Designed and approved |
| Dashboard | 8.15 | Designed and approved |
| NGOs, Causes and Categories, Programmes, Partners, Gallery | 8.4 to 8.8 | Designed and approved |
| Donation settings (preset and limit amounts) | 8.5 | Designed and approved |
| Content (About, Contact details, team, positions, milestones) | 8.9 | Designed and approved |
| FAQs | 8.10 | Designed and approved |
| Queries (inbox, reply, overdue indicator) | 8.11 | Designed and approved |
| Users, Donations, Programme interests, Invitations | 8.12 to 8.14 | Designed and approved |
| Testimonials, Newsletter subscribers | 8.16, 8.17 | Designed and approved |

### Later (outside the current PRD)
Audit log and role or permission administration; blog or news; volunteer signup; events calendar; site-wide search; dark mode; multi-language; PDF receipts; bulk newsletter sending; real payment gateways.

## 11.4 Implementation notes
1. Build in this order: tokens and fonts, shared layouts (navbar, footer, Admin layout), account pages, Causes and donation flow, NGO and Programme pages, the dashboard, Admin modules, then Home sections and the remaining content pages.
2. Components used in several places are built once as partials: NGO Card, Cause Card, Programme tile and card, Story card, Query Form, CTA Band, filter bar, pagination, status badge, empty state, modal, toast, and breadcrumb.
3. Every dynamic list, count, and amount comes from the database through ViewModels. Copy shown here is the approved default (seed) copy; Admin-managed content can be edited in the Admin area.
4. All data models, limits, and rules referenced here are defined in `ARCHITECTURE.md` (Sections 24 to 30) and `PRD.md`, and are approved; nothing else may be invented (see `RULES.md`).
5. Verify the responsive behavior of each page at mobile, tablet, and desktop widths, and check contrast, keyboard use, and reduced motion.
