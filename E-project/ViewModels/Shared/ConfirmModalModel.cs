namespace E_project.ViewModels.Shared;

/// <summary>
/// A confirmation dialog (DESIGN 9.6): title, one sentence describing the consequence, and two buttons.
/// The triggering page renders the partial next to the control that opens it; the POST goes to
/// <see cref="ActionUrl"/>, which the caller builds, so no route is guessed here.
/// </summary>
/// <param name="Id">The dialog id; the trigger refers to it with <c>data-ga-modal-open</c>.</param>
/// <param name="Title">The dialog title, used as its accessible name.</param>
/// <param name="Message">One sentence describing the consequence.</param>
/// <param name="ActionUrl">The POST destination of the confirming action.</param>
/// <param name="ConfirmLabel">The confirming button label.</param>
/// <param name="CancelLabel">The neutral Cancel button label.</param>
/// <param name="Destructive">
/// Marks a destructive action, which the design paints with <c>--color-error</c> (RULES 7).
/// </param>
public sealed record ConfirmModalModel(
    string Id,
    string Title,
    string Message,
    string ActionUrl,
    string ConfirmLabel = "Confirm",
    string CancelLabel = "Cancel",
    bool Destructive = false);
