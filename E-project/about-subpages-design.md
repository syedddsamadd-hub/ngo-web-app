# About Us Pages: Separate Designs (Owner-Approved Addendum)

**Status:** Approved by the owner. This file replaces the shared "About sub-pages" template in `DESIGN.md` Section 6.13 and adjusts Section 6.1 (Read About Us). Colors, fonts, sizes, and spacing come only from the tokens in `DESIGN.md` Section 1. Copy written here is approved; use it as written.

**Why:** the pages currently share one template with a row of pills (a filter-like sub-navigation) listing all seven pages. That row is removed. Each page now has its own layout and its own content.

---

## 0. Rules for all seven pages

1. **Remove the About sub-navigation completely** (the pill row that lists What We Do, Our Mission, Our Team, Career With Us, Our Achievements, Our Supporters, Read About Us): the partial, its CSS, its JavaScript, and any query-string handling. Navigation to these pages stays only in the navbar About Us panel and the footer About Us column.
2. Every page keeps: the shared `_Navbar`, a page header (`DESIGN.md` 9.1: breadcrumb "Home > About Us > {page}", `h1`, subtitle), its own sections below, a closing CTA Band, and the shared `_Footer`. The "About Us" breadcrumb item links to Read About Us.
3. `h1` and subtitle come from the page's stored `ContentPage` Title and Summary. The `<title>` is "{Page} | Give-AID".
4. The stored Body is plain text rendered as encoded paragraphs (a blank line starts a new paragraph). All other copy in this file is fixed copy in the view.
5. Section backgrounds alternate between `--color-bg` and `--color-surface`; section padding is `--section-py`; content sits in the page container (`--container-max`).
6. No new tables, columns, migrations, packages, images, or routes. Use the existing data: `ContentPage`, `TeamMember`, `JobPosition`, `Milestone`, `Partner`, `Testimonial`, `GalleryItem`, `NgoProgram`, and the live counts already used by Read About Us.
7. Every list hides itself or shows its empty state when there is no data; nothing is ever shown blank.
8. Responsive: desktop (992px and above), tablet (768px to 991px), mobile (below 768px); no horizontal scrolling; tap targets at least `--size-touch`. One `h1`, headings in order, icons `aria-hidden`, visible focus, contrast 4.5:1.

### Stored content to set (owner-approved content change)
Update these `ContentPage` rows in the local database **and** in the root file `give-aid-seed-data.json` (`sampleContent.contentPages`), keeping the same slugs. Do not overwrite anything else.

| Slug | Title | Summary | Body |
|---|---|---|---|
| what-we-do | What We Do | Welfare programmes from our partner NGOs, designed to meet real needs across communities. | Give-AID connects donors with welfare programmes run by partner NGOs. You can browse causes by theme, read about each NGO, follow its programmes and events, and donate in a few simple steps.\n\nThe programmes cover children's welfare, education, health care, women's empowerment, elderly care and youth development. |
| our-mission | Our Mission | Making giving simple, transparent and meaningful. | Give-AID exists to make giving simple, transparent and meaningful. Everything on this site is built around three ideas: you should know where your help goes, you should be able to follow what it achieves, and you should be able to give in a few simple steps. |
| our-team | Our Team | The people behind Give-AID. | Give-AID is run by a small team of coordinators and volunteers who work with our partner NGOs, supporters and communities every day. |
| career-with-us | Career With Us | Join a team that cares about social good. | We welcome volunteers and team members who care about social good. Areas of interest include community outreach, content writing, fundraising support and event coordination. |
| our-achievements | Our Achievements | Milestones and impact so far. | Here is a look at what Give-AID and its partner NGOs have achieved together. The figures come from our live data, and the timeline shows the main milestones along the way. |
| our-supporters | Our Supporters | People and partners who help. | Our work is possible because of donors, volunteers and partner companies who believe in a fairer society. We are grateful to every supporter, big or small. |
| read-about-us | About Give-AID | One place to discover partner NGOs, support the causes you care about, and see the difference your giving makes. | Give-AID brings multiple NGOs together on a single, transparent platform. Visitors can explore each organisation, follow its programmes and donate to the cause that matters most to them.\n\nOur partner NGOs run welfare programmes in health care, education, food and shelter, women's empowerment and elderly care. Every cause shows its target and progress, so supporters can see where their help goes. |

(`\n\n` means a blank line between paragraphs.)

### Closing CTA Band (all pages)
Same component as the Home Closing CTA (`--color-surface-dark`, centered). Each page uses the heading, line, and buttons given in its section below. "Donate Now" always uses `ga-btn--donate` and opens the Causes page; other buttons use `ga-btn--light`.

---

## 1. What We Do

**Idea:** explain how Give-AID works and show the focus areas, then point to live programmes.

1. **Page header** (9.1).
2. **Intro and "How it works"** (`--color-surface`): two columns on desktop (about 7/12 and 5/12). Left: the stored Body as paragraphs (`--fs-md`, `--color-text`). Right: a bordered card (`--color-bg`, `--radius-lg`) titled "How Give-AID works" with three numbered steps (numbers in `--color-primary-soft` circles):
   1. **Choose a cause**: Browse causes by theme and see each target and progress.
   2. **Donate in a few steps**: Give through our demo payment flow and see the result straight away.
   3. **Follow the impact**: Read stories, join programmes, and see your donation history.
3. **Our focus areas** (`--color-bg`): centered `h2` "Our focus areas" with the underline bar (`--size-accent-bar`, `--color-primary`) and the stored Summary under it. Six cards, two columns on desktop and tablet, one on mobile, equal height. Each card: top accent bar, icon tile, `h3`, description (up to three lines), tag pills, and a text link "View causes" with a double chevron that opens the Causes page filtered to that category.

| Card | Description | Tags |
|---|---|---|
| Children Welfare | Food, shelter and care for children who need it most, delivered through our partner NGOs. | Food and shelter; Back-to-school drive; Special education support |
| Education | Scholarships, school supplies and skills training that help students stay in school and find work. | Scholarships; School supplies; Digital skills bootcamp |
| Health Care | Free medical camps and treatment support for families who cannot afford care. | Medical camps; Mobility aids; Eye care |
| Women Empowerment | Skills training and starter grants that help women earn and support their families. | Skills training; Starter grants; Skills fair |
| Elderly Care | Care-home support, health checkups and warm essentials for elderly citizens. | Care homes; Winter warmth; Eye care for seniors |
| Youth Development | Digital skills and recognition programmes that prepare young people for work. | Digital skills bootcamp; Scholarship awards |

4. **Programmes you can join** (`--color-surface`): `h2` "Programmes you can join"; up to three upcoming programmes (soonest first) as compact programme cards; a "View all programmes" outline button. Hidden when there are none.
5. **CTA Band:** "Ready to make a difference?" / "Pick a cause and donate in a few simple steps." / **Donate Now** and **Explore causes**.

---

## 2. Our Mission

**Idea:** a calm, statement-led page about purpose, values, and promises.

1. **Page header** (9.1).
2. **Mission and Vision** (`--color-surface`): the stored Body as a short intro paragraph (centered, max width about `--container-max` divided by 2). Below it two blocks side by side on desktop (7/12 and 5/12), stacked on mobile:
   - **Mission** block: a vertical accent line (`--size-accent-bar` wide, `--color-primary`) beside the label "Our mission" (`--fs-small`, `--color-primary`, uppercase with `--ls-caps`) and the statement in `--font-heading`, `--fs-xl`: "To make giving simple, transparent and meaningful by connecting donors with welfare programmes."
   - **Vision** card (`--color-primary-soft`, `--radius-lg`): icon tile, label "Our vision", and "A compassionate world with equal opportunities for all." (`--fs-lg`).
3. **What we stand for** (`--color-bg`): centered `h2` "What we stand for"; four value cards in a row on desktop (two by two on tablet, one column on mobile): icon tile, `h3`, one line.
   - **Transparency**: We show where help goes, with every cause's target and progress in plain sight.
   - **Compassion**: We put people first in every programme we list and every story we share.
   - **Accountability**: We keep records of donations and report on what our partner NGOs do.
   - **Inclusion**: Every person deserves support, whatever their age, ability or background.
4. **How we keep our promise** (`--color-surface`): `h2` "How we keep our promise"; three columns with large numbers (`--fs-3xl`, `--font-heading`, `--color-primary-soft` on a `--color-primary` tile or text in `--color-primary`):
   1. **Clear goals**: Every cause shows its target and how much has been raised.
   2. **Known organisations**: Every NGO shows its contact details and, where available, its registration number.
   3. **A record you can see**: Every donation appears in your history with a reference number.
5. **CTA Band:** "Share our mission" / "Support a cause or invite a friend to join Give-AID." / **Donate Now** and **Meet our team** (opens Our Team).

---

## 3. Our Team

**Idea:** people first, with leaders featured and everyone else in a grid.

1. **Page header** (9.1).
2. **Intro** (`--color-surface`): the stored Body, centered, max width about `--container-max` divided by 2.
3. **Leadership** (`--color-surface`): `h2` "Leadership". Members whose group is "Leadership", in display order, as wide horizontal cards, two columns on desktop and one on tablet and mobile. Each card: square photo (about 40% width, `--radius-lg`, initials tile on `--color-primary-soft` when there is no photo), name (`h3`, `--fs-lg`), role (a pill: `--color-primary-soft`, `--color-primary-dark`), and the biography (`--fs-body`, `--color-text-muted`).
4. **The team** (`--color-bg`): `h2` for each other group name (for example "Team"), groups ordered by their first display order. Members as vertical cards in a grid: three columns on desktop, two on tablet, one on mobile. Each card: photo (4:5, `--radius-lg`, initials fallback), name (`--fs-md`, semibold), role (muted), biography (up to four lines).
5. **Join band** (`--color-primary-soft`, `--radius-lg`): "Want to work with us?" / "See our open positions and tell us how you would like to help." / outline button **Career With Us**.
6. **Empty state:** "Our team will appear here soon."
7. No CTA Band on this page (the join band is the closing element).

---

## 4. Career With Us

**Idea:** practical and warm: why join, open roles, how to apply.

1. **Page header** (9.1).
2. **Intro and "Why join us"** (`--color-surface`): the stored Body as a paragraph, then three cards in a row (stacked on mobile): icon tile, `h3`, one line.
   - **Meaningful work**: Help partner NGOs reach people who need support.
   - **A friendly team**: Work with people who care about the same goals.
   - **Room to grow**: Learn new skills through real projects.
3. **Open positions** (`--color-bg`): `h2` "Open positions". One row card per active position in display order (`--color-surface`, border, `--radius-lg`): on the left the title (`h3`), a type pill (`--color-primary-soft`), a location line with a map-pin icon, and the summary; on the right an outline button **Apply** that opens the Contact page (the existing Apply behavior). Rows stack with the button below the text on mobile.
4. **How to apply** (`--color-surface`): `h2` "How to apply"; three steps in a row (stacked on mobile) with numbered circles:
   1. **Pick a role**: Choose the position that suits you, or tell us what you would like to do.
   2. **Send us a message**: Use the Contact page and mention the role.
   3. **We reply within 24 hours**: Our team will get back to you by email.
5. **Empty state** (replaces the list when there are no positions): "No open positions right now" / "You can still introduce yourself through the Contact page." / button **Contact us**.
6. **CTA Band:** "Not seeing the right role?" / "Introduce yourself. We would love to hear from you." / **Contact us** (`ga-btn--light`).

---

## 5. Our Achievements

**Idea:** proof: live numbers, a timeline, and recent stories.

1. **Page header** (9.1).
2. **Intro and numbers** (`--color-surface`): the stored Body (centered, max width about `--container-max` divided by 2), then four separate stat cards in a row (two by two on mobile): Partner NGOs, Active causes, Programmes, Members. Number in `--fs-2xl` (`--font-heading`, `--color-primary`), label in `--fs-caption` (uppercase, `--ls-caps`, muted). Use the same live counts as Read About Us.
3. **Our journey** (`--color-bg`): centered `h2` "Our journey". A vertical timeline: a thin line (`--color-border`) with round markers (`--color-primary`). Milestones in order, grouped by year: the year as a label (`--fs-xl`, `--font-heading`, `--color-primary`) and each milestone as a card (`--color-surface`, border, `--radius-md`) with the title (`h3`) and one-line description. Desktop: year label on the left, cards on the right; mobile: year above its cards, line on the left edge. Only active milestones.
4. **Moments we are proud of** (`--color-surface`): `h2` "Moments we are proud of"; the three newest gallery stories as Story cards (existing component) and a "View gallery" link. Hidden when there are no stories.
5. **CTA Band:** "Be part of the next milestone" / "Every contribution helps us reach more people." / **Donate Now** and **Explore programmes**.
6. **Empty state** for the timeline: "Our milestones will appear here soon."

---

## 6. Our Supporters

**Idea:** gratitude: thank you, voices, partners, and ways to help.

1. **Page header** (9.1).
2. **Thank you** (`--color-surface`): centered. A large icon tile (`--size-icon-tile` doubled visually using `--size-avatar`, heart outline, `--color-primary-soft`), then the stored Body as a large paragraph (`--fs-lg`, max width about `--container-max` divided by 2).
3. **Words from our supporters** (`--color-bg`): `h2` "Words from our supporters"; the first three active testimonials by display order as Testimonial cards in a static row (three columns on desktop, stacked on mobile; no carousel). Hidden when there are none.
4. **Companies that stand with us** (`--color-surface`): `h2` "Companies that stand with us"; active partners as logo tiles (logo, or the initials fallback, plus the name), four columns on desktop, three on tablet, two on mobile; each tile links to the Our Partners page; an outline button **View all partners**. Hidden when there are none.
5. **Ways to support** (`--color-bg`): `h2` "Ways to support"; three cards: icon tile, `h3`, one line, and a link.
   - **Donate**: Choose a cause and give in a few simple steps. Link: Browse causes.
   - **Join a programme**: Show interest in an upcoming programme near you. Link: View programmes.
   - **Spread the word**: Invite a friend to join Give-AID. Link: Invite a friend (Invite Friends when signed in; Register when not).
6. **CTA Band:** "Thank you for standing with us" / "Your support helps our partner NGOs reach more people." / **Donate Now**.

---

## 7. Read About Us (overview)

**Idea:** the story page and the hub. Keep `DESIGN.md` 6.1 sections 1 to 2 (intro header with the stats card, then Who We Are with the Vision and Mission cards and the Our Impact Areas panel) and change the rest:

1. Remove the About sub-navigation (Section 0).
2. **Replace** the "What We Do" six-card section (it now has its own page) with **Explore more about Give-AID** (`--color-bg`): centered `h2`, then three cards in a row (stacked on mobile): icon tile, `h3`, one line, and a "Learn more" link.
   - **What We Do**: See our focus areas and how Give-AID works.
   - **Our Mission**: Read what we stand for and the promises we keep.
   - **Our Team**: Meet the people behind Give-AID.
3. Keep the closing **Join Our Mission** CTA Band from 6.1.
4. Every other detail (copy, impact areas, stats) stays as in `DESIGN.md` 6.1.

---

## Done when (every page)
- The pill row is gone from all seven pages and no leftover partial, CSS, or JavaScript for it remains.
- The page matches its layout above at 375, 768, and 1280 pixel widths, with no horizontal scrolling.
- Stored content matches the table in Section 0; dynamic lists show real data or their empty state.
- `dotnet build` succeeds; no migration was created; only tokens are used for styling.
