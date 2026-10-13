using E_project.Services.Files;

namespace E_project.Services;

/// <summary>
/// The only way the application stores or removes uploaded images (RULES Section 14; ARCHITECTURE
/// Section 13). Files live under <c>wwwroot/uploads/&lt;folder&gt;/</c> and callers store the returned
/// relative path (never an absolute path or a blob).
/// </summary>
public interface IFileService
{
    /// <summary>
    /// Validates and saves one Admin-uploaded image.
    /// <para>
    /// Validation follows RULES Section 14: the extension must be JPG, JPEG, PNG, or WebP; a declared
    /// content type must be an image type; the real content signature must be an allowed image; the
    /// signature must match the extension; and the file must not exceed 2 MB. The original file name is
    /// never trusted or stored — the saved name is generated.
    /// </para>
    /// </summary>
    /// <returns>
    /// A successful result with the relative path (for example <c>/uploads/gallery/….png</c>), or a
    /// rejected result with a reason and a short message. Expected validation failures are reported as
    /// results, so an Admin form can show the reason instead of failing the request.
    /// </returns>
    Task<FileUploadResult> SaveImageAsync(
        IFormFile file,
        UploadFolder folder,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes a previously saved upload.
    /// <para>
    /// Only paths under <c>/uploads/</c> are removed, so owner-supplied assets such as
    /// <c>/images/…</c> and anything outside the uploads folder are refused.
    /// </para>
    /// </summary>
    /// <param name="relativePath">The stored relative path, or <c>null</c> when no image is stored.</param>
    /// <returns>
    /// <c>true</c> when the file is not present afterwards (removed, or already gone, or nothing was
    /// stored); <c>false</c> when the path was refused or the delete failed.
    /// </returns>
    bool DeleteImage(string? relativePath);
}
