namespace E_project.Services.Content;

/// <summary>
/// One row of the Admin Content list (DESIGN 8.9): the page's name, its slug, and when it was last edited.
/// </summary>
/// <param name="Slug">The stored slug, used to build the edit action and the public preview link.</param>
/// <param name="Title">The page title the public header shows.</param>
/// <param name="UpdatedAtUtc">When the page was last saved.</param>
public sealed record AdminContentPageRow(
    string Slug,
    string Title,
    DateTimeOffset UpdatedAtUtc);

/// <summary>
/// One editable About page as its editor needs it (DESIGN 8.9): title, summary line, and the plain-text
/// body. The slug is fixed for each page, so the editor never changes which public page is written.
/// </summary>
/// <param name="Slug">The page slug.</param>
/// <param name="Title">The page title.</param>
/// <param name="Summary">The subtitle line under the title.</param>
/// <param name="Body">The plain-text body; blank lines separate paragraphs.</param>
/// <param name="UpdatedAtUtc">When the page was last saved.</param>
public sealed record AdminContentPageEditor(
    string Slug,
    string Title,
    string Summary,
    string Body,
    DateTimeOffset UpdatedAtUtc);

/// <summary>
/// The values one page editor submission carries (DESIGN 8.9). The service trims them and stores plain text.
/// </summary>
/// <param name="Title">The page title.</param>
/// <param name="Summary">The subtitle line.</param>
/// <param name="Body">The plain-text body.</param>
public sealed record AdminContentPageInput(
    string Title,
    string Summary,
    string Body);

/// <summary>
/// The single contact record as its form needs it (DESIGN 8.9): address, email, phone, and office hours.
/// These four values feed the navbar, the footer, and the Contact Us page.
/// </summary>
/// <param name="Address">The office address.</param>
/// <param name="Email">The contact email.</param>
/// <param name="Phone">The contact phone number.</param>
/// <param name="OfficeHours">The office hours line.</param>
/// <param name="UpdatedAtUtc">When the record was last saved, or <c>null</c> when it does not exist yet.</param>
public sealed record AdminSiteContactEditor(
    string Address,
    string Email,
    string Phone,
    string OfficeHours,
    DateTimeOffset? UpdatedAtUtc);

/// <summary>The values one contact-details submission carries (DESIGN 8.9).</summary>
/// <param name="Address">The office address.</param>
/// <param name="Email">The contact email.</param>
/// <param name="Phone">The contact phone number.</param>
/// <param name="OfficeHours">The office hours line.</param>
public sealed record AdminSiteContactInput(
    string Address,
    string Email,
    string Phone,
    string OfficeHours);
