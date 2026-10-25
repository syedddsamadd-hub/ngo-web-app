using System.ComponentModel.DataAnnotations;
using E_project.ViewModels.Shared;

namespace E_project.ViewModels.Admin;

/// <summary>
/// One row of the Admin Content list (DESIGN 8.9): the page's name, its slug, the last-edited date, and its
/// two actions - edit the text or open the public page.
/// </summary>
/// <param name="Slug">The stored slug.</param>
/// <param name="PageName">The fixed page name DESIGN 8.9 lists (What We Do, Read About Us, and so on).</param>
/// <param name="Title">The stored page title the public header shows.</param>
/// <param name="SlugText">The slug as it appears in the public URL.</param>
/// <param name="LastEditedText">The last save, formatted as 24 Oct 2026, 3:45 PM.</param>
/// <param name="EditUrl">The editor destination.</param>
/// <param name="PreviewUrl">The public page the editor's text appears on.</param>
public sealed record ContentPageRowModel(
    string Slug,
    string PageName,
    string Title,
    string SlugText,
    string LastEditedText,
    string EditUrl,
    string PreviewUrl);

/// <summary>The contact record shown beside the page list (DESIGN 8.9).</summary>
/// <param name="Address">The office address.</param>
/// <param name="Email">The contact email.</param>
/// <param name="Phone">The contact phone number.</param>
/// <param name="OfficeHours">The office hours line.</param>
/// <param name="LastEditedText">The last save, or a note that the record has never been saved.</param>
/// <param name="EditUrl">The contact form destination.</param>
/// <param name="PreviewUrl">The Contact Us page the values appear on.</param>
public sealed record SiteContactSummaryModel(
    string Address,
    string Email,
    string Phone,
    string OfficeHours,
    string LastEditedText,
    string EditUrl,
    string PreviewUrl);

/// <summary>
/// The Admin Content page (DESIGN 8.9): the seven editable About pages and the single contact record, both
/// built by the controller from one service read.
/// </summary>
public sealed class ContentListViewModel
{
    /// <summary>The seven pages in the About navigation order.</summary>
    public required IReadOnlyList<ContentPageRowModel> Pages { get; init; }

    /// <summary>The contact record the navbar, footer, and Contact Us page share.</summary>
    public required SiteContactSummaryModel Contact { get; init; }
}

/// <summary>
/// The repeating-items editor DESIGN 8.9 puts under the body of a structured page: the team members of Our
/// Team, the open positions of Career With Us, or the milestones of Our Achievements. The rows link to the
/// module that owns the item, so adding and editing stays on that module's own forms.
/// </summary>
/// <param name="Heading">The section heading, for example "Team members".</param>
/// <param name="Description">One line explaining where the items appear on the public page.</param>
/// <param name="AddLabel">The text of the add button, for example "Add team member".</param>
/// <param name="AddUrl">The create form of the matching module.</param>
/// <param name="ManageUrl">The module's list page.</param>
/// <param name="Items">The stored items in the order the public page follows.</param>
public sealed record StructuredItemsPanelModel(
    string Heading,
    string Description,
    string AddLabel,
    string AddUrl,
    string ManageUrl,
    IReadOnlyList<ContentItemRowModel> Items);

/// <summary>One row of the repeating-items editor (DESIGN 8.9).</summary>
/// <param name="Id">The item key.</param>
/// <param name="Primary">The item's main text: the member's name, the position title, or the milestone title.</param>
/// <param name="Secondary">The supporting text, or empty.</param>
/// <param name="Meta">The order and grouping line, or empty.</param>
/// <param name="Status">The Active or Inactive badge (DESIGN 9.4).</param>
/// <param name="EditUrl">The item's edit form.</param>
/// <param name="DeleteUrl">The POST destination of the item's permanent delete.</param>
public sealed record ContentItemRowModel(
    int Id,
    string Primary,
    string Secondary,
    string Meta,
    StatusBadgeModel Status,
    string EditUrl,
    string DeleteUrl);

/// <summary>
/// The About page editor (DESIGN 8.9): title, summary line, and body as plain text. Rules follow the stored
/// column lengths (ARCHITECTURE Section 28.4). The slug is fixed, so the editor never changes which public
/// page is written, and the form never binds the entity (RULES Section 5).
/// </summary>
public sealed class ContentPageFormViewModel
{
    /// <summary>The page slug; carried in the route, not posted.</summary>
    public string Slug { get; set; } = string.Empty;

    /// <summary>The page's name in the list, used for the heading and breadcrumb.</summary>
    public string PageName { get; set; } = string.Empty;

    /// <summary>Required; the heading on the public page, up to 150 characters.</summary>
    [Required(ErrorMessage = "Enter the page title.")]
    [StringLength(150, ErrorMessage = "The title cannot be longer than 150 characters.")]
    [Display(Name = "Title")]
    public string Title { get; set; } = string.Empty;

    /// <summary>Required; the subtitle under the heading, up to 300 characters.</summary>
    [Required(ErrorMessage = "Enter the summary line.")]
    [StringLength(300, ErrorMessage = "The summary cannot be longer than 300 characters.")]
    [Display(Name = "Summary line")]
    public string Summary { get; set; } = string.Empty;

    /// <summary>Required; the plain-text body, up to 8,000 characters.</summary>
    [Required(ErrorMessage = "Enter the page body.")]
    [StringLength(8000, ErrorMessage = "The body cannot be longer than 8,000 characters.")]
    [Display(Name = "Body")]
    public string Body { get; set; } = string.Empty;

    /// <summary>The last save, shown under the heading.</summary>
    public string LastEditedText { get; set; } = string.Empty;

    /// <summary>The public page this text appears on.</summary>
    public string PreviewUrl { get; set; } = string.Empty;

    /// <summary>
    /// The repeating-items editor for Our Team, Career With Us, and Our Achievements; <c>null</c> on the four
    /// text-only pages.
    /// </summary>
    public StructuredItemsPanelModel? Items { get; set; }
}

/// <summary>
/// The contact details form (DESIGN 8.9). These four values feed the navbar, the footer, and the Contact Us
/// page, so one save changes all three (the P3-14 contract).
/// </summary>
public sealed class SiteContactFormViewModel
{
    /// <summary>Required; up to 250 characters (ARCHITECTURE Section 28.4).</summary>
    [Required(ErrorMessage = "Enter the office address.")]
    [StringLength(250, ErrorMessage = "The address cannot be longer than 250 characters.")]
    [Display(Name = "Address")]
    public string Address { get; set; } = string.Empty;

    /// <summary>Required; a valid address, up to 254 characters.</summary>
    [Required(ErrorMessage = "Enter the contact email.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    [StringLength(254, ErrorMessage = "The email cannot be longer than 254 characters.")]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Required; a phone number the public navbar can turn into a tel: link, up to 30 characters.
    /// </summary>
    [Required(ErrorMessage = "Enter the contact phone number.")]
    [StringLength(30, ErrorMessage = "The phone number cannot be longer than 30 characters.")]
    [RegularExpression(
        @"^[0-9+()\-\s]{6,30}$",
        ErrorMessage = "Enter a valid phone number (digits, spaces, +, -, and brackets only).")]
    [Display(Name = "Phone")]
    public string Phone { get; set; } = string.Empty;

    /// <summary>Required; the office hours line, up to 120 characters.</summary>
    [Required(ErrorMessage = "Enter the office hours.")]
    [StringLength(120, ErrorMessage = "The office hours cannot be longer than 120 characters.")]
    [Display(Name = "Office hours")]
    public string OfficeHours { get; set; } = string.Empty;

    /// <summary>The last save, or a note that the record has never been saved.</summary>
    public string LastEditedText { get; set; } = string.Empty;

    /// <summary>The Contact Us page the values appear on.</summary>
    public string PreviewUrl { get; set; } = string.Empty;
}
