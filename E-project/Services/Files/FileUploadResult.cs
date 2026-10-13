namespace E_project.Services.Files;

/// <summary>Why an upload was refused (RULES Section 14: validate type, extension, MIME, and size).</summary>
public enum FileUploadError
{
    /// <summary>The upload was accepted.</summary>
    None = 0,

    /// <summary>No file was submitted, or the file was empty.</summary>
    MissingFile,

    /// <summary>The file is larger than the 2 MB limit.</summary>
    TooLarge,

    /// <summary>The file name's extension is not one of the allowed image extensions.</summary>
    InvalidExtension,

    /// <summary>The type reported by the client is not an image type.</summary>
    InvalidContentType,

    /// <summary>The real file content is not an allowed image, or it does not match the extension.</summary>
    InvalidContent,

    /// <summary>The file passed validation but could not be written to disk.</summary>
    StorageFailure,
}

/// <summary>
/// The outcome of one <c>IFileService.SaveImageAsync</c> call. Validation failures are results, not
/// exceptions, because a rejected upload is an expected outcome of an Admin form.
/// </summary>
/// <param name="Succeeded">Whether the file was saved.</param>
/// <param name="RelativePath">The stored path (for example <c>/uploads/gallery/….png</c>) when saved.</param>
/// <param name="Error">The machine-readable reason when not saved.</param>
/// <param name="Message">
/// A short message for the Admin form. These strings are placeholders: no document approves upload
/// error wording (recorded in MEMORY Section 6), so they may be replaced when DESIGN specifies it.
/// </param>
public sealed record FileUploadResult(bool Succeeded, string? RelativePath, FileUploadError Error, string? Message)
{
    public static FileUploadResult Success(string relativePath) =>
        new(true, relativePath, FileUploadError.None, null);

    public static FileUploadResult Rejected(FileUploadError error, string message) =>
        new(false, null, error, message);
}
