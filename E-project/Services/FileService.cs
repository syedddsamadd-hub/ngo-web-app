using E_project.Services.Files;

namespace E_project.Services;

/// <summary>
/// Validates, stores, and removes Admin-uploaded images under <c>wwwroot/uploads/</c>
/// (RULES Section 14; ARCHITECTURE Sections 13 and 29).
/// </summary>
public sealed class FileService : IFileService
{
    /// <summary>
    /// The approved image limit: "maximum size is 2 MB per image" read as 2 MiB
    /// (RULES Section 14; ARCHITECTURE Section 29; owner-confirmed 14 Oct 2026).
    /// </summary>
    public const long MaxImageBytes = 2L * 1024 * 1024;

    private const string UploadsFolderName = "uploads";
    private const string UploadsRelativePrefix = "/uploads/";
    private const int CopyBufferSize = 81920;

    private const string AllowedTypesMessage = "Only JPG, PNG, and WebP images are allowed.";
    private const string TooLargeMessage = "The image is larger than 2 MB. Choose a smaller file.";
    private const string InvalidContentMessage = "The file is not a valid JPG, PNG, or WebP image.";
    private const string MissingFileMessage = "Choose an image file to upload.";
    private const string StorageFailureMessage = "The image could not be saved. Please try again.";
    private const string StorageFailureLogMessage = "Refused to save an upload outside the uploads folder.";

    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<FileService> _logger;

    public FileService(IWebHostEnvironment environment, ILogger<FileService> logger)
    {
        _environment = environment;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<FileUploadResult> SaveImageAsync(
        IFormFile file,
        UploadFolder folder,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(file);

        if (file.Length <= 0)
        {
            return FileUploadResult.Rejected(FileUploadError.MissingFile, MissingFileMessage);
        }

        // A fast rejection using the client-reported size; the real byte count is checked while reading.
        if (file.Length > MaxImageBytes)
        {
            return FileUploadResult.Rejected(FileUploadError.TooLarge, TooLargeMessage);
        }

        // Only the extension of the original name is used, and only to confirm that it describes an
        // allowed image; the name itself is never trusted or stored (RULES Section 14).
        var expectedKind = AllowedKindForExtension(file.FileName);
        if (expectedKind is null)
        {
            return FileUploadResult.Rejected(FileUploadError.InvalidExtension, AllowedTypesMessage);
        }

        if (!string.IsNullOrWhiteSpace(file.ContentType) &&
            !file.ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
        {
            return FileUploadResult.Rejected(FileUploadError.InvalidContentType, AllowedTypesMessage);
        }

        byte[] content;
        try
        {
            var read = await ReadWithLimitAsync(file, cancellationToken);
            if (read is null)
            {
                return FileUploadResult.Rejected(FileUploadError.TooLarge, TooLargeMessage);
            }

            content = read;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            _logger.LogWarning("Upload failed while reading the request stream: {ErrorType}", exception.GetType().Name);
            return FileUploadResult.Rejected(FileUploadError.StorageFailure, StorageFailureMessage);
        }

        if (content.Length == 0)
        {
            return FileUploadResult.Rejected(FileUploadError.MissingFile, MissingFileMessage);
        }

        // The real content decides: the signature must be an allowed image and must match the extension.
        var kind = DetectImageKind(content);
        if (kind == ImageKind.Unknown || kind != expectedKind.Value)
        {
            return FileUploadResult.Rejected(FileUploadError.InvalidContent, InvalidContentMessage);
        }

        // The stored name is generated from the detected type, so a `.jpeg` upload is stored as `.jpg`.
        var fileName = $"{Guid.NewGuid():N}{ExtensionFor(kind)}";
        var relativePath = $"{UploadsRelativePrefix}{folder.ToFolderName()}/{fileName}";

        try
        {
            var folderPath = Path.Combine(GetUploadsRoot(), folder.ToFolderName());
            Directory.CreateDirectory(folderPath);

            var fullPath = Path.Combine(folderPath, fileName);
            if (!IsInsideUploadsRoot(fullPath))
            {
                _logger.LogWarning(StorageFailureLogMessage);
                return FileUploadResult.Rejected(FileUploadError.StorageFailure, StorageFailureMessage);
            }

            await File.WriteAllBytesAsync(fullPath, content, cancellationToken);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            _logger.LogWarning("Upload of {Bytes} bytes could not be saved: {ErrorType}",
                content.Length, exception.GetType().Name);
            return FileUploadResult.Rejected(FileUploadError.StorageFailure, StorageFailureMessage);
        }

        _logger.LogInformation("Image saved as {RelativePath} ({Bytes} bytes).", relativePath, content.Length);
        return FileUploadResult.Success(relativePath);
    }

    /// <inheritdoc />
    public bool DeleteImage(string? relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath))
        {
            // Nothing was stored for this field, so there is nothing to remove.
            return true;
        }

        var normalized = relativePath.Replace('\\', '/').Trim();
        if (!normalized.StartsWith(UploadsRelativePrefix, StringComparison.Ordinal))
        {
            // Owner-supplied assets (/images/…) and any other path are never touched.
            _logger.LogWarning("Refused to delete {Path}: only files under /uploads can be removed.", normalized);
            return false;
        }

        var relative = normalized[UploadsRelativePrefix.Length..];
        string fullPath;
        try
        {
            fullPath = Path.GetFullPath(Path.Combine(GetUploadsRoot(), relative));
        }
        catch (Exception exception) when (exception is ArgumentException or NotSupportedException)
        {
            _logger.LogWarning("Refused to delete {Path}: it is not a valid stored path.", normalized);
            return false;
        }

        if (!IsInsideUploadsRoot(fullPath))
        {
            _logger.LogWarning("Refused to delete {Path}: it resolves outside the uploads folder.", normalized);
            return false;
        }

        try
        {
            if (!File.Exists(fullPath))
            {
                _logger.LogDebug("Upload {Path} was already gone.", normalized);
                return true;
            }

            File.Delete(fullPath);
            _logger.LogInformation("Upload removed: {Path}.", normalized);
            return true;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            _logger.LogWarning("Upload {Path} could not be removed: {ErrorType}", normalized, exception.GetType().Name);
            return false;
        }
    }

    /// <summary>
    /// Copies the upload into memory, refusing anything past <see cref="MaxImageBytes"/>.
    /// The declared length comes from the request and cannot be trusted, so the real byte count decides;
    /// the cap also keeps a large body from being buffered.
    /// </summary>
    /// <returns>The file bytes, or <c>null</c> when the file is larger than the limit.</returns>
    private static async Task<byte[]?> ReadWithLimitAsync(IFormFile file, CancellationToken cancellationToken)
    {
        using var buffer = new MemoryStream();
        await using var source = file.OpenReadStream();

        var chunk = new byte[CopyBufferSize];
        int read;
        while ((read = await source.ReadAsync(chunk.AsMemory(0, chunk.Length), cancellationToken)) > 0)
        {
            if (buffer.Length + read > MaxImageBytes)
            {
                return null;
            }

            await buffer.WriteAsync(chunk.AsMemory(0, read), cancellationToken);
        }

        return buffer.ToArray();
    }

    /// <summary>
    /// Reads the file signature, so the stored type is decided by the content and never by the name or
    /// the client-reported type (RULES Section 14: content signature checked, SVG not allowed).
    /// </summary>
    private static ImageKind DetectImageKind(ReadOnlySpan<byte> content)
    {
        // JPEG: FF D8 FF
        if (content.Length >= 3 && content[0] == 0xFF && content[1] == 0xD8 && content[2] == 0xFF)
        {
            return ImageKind.Jpeg;
        }

        // PNG: 89 50 4E 47 0D 0A 1A 0A
        if (content.Length >= 8 &&
            content[0] == 0x89 && content[1] == 0x50 && content[2] == 0x4E && content[3] == 0x47 &&
            content[4] == 0x0D && content[5] == 0x0A && content[6] == 0x1A && content[7] == 0x0A)
        {
            return ImageKind.Png;
        }

        // WebP: "RIFF" + 4 length bytes + "WEBP"
        if (content.Length >= 12 &&
            content[0] == (byte)'R' && content[1] == (byte)'I' && content[2] == (byte)'F' && content[3] == (byte)'F' &&
            content[8] == (byte)'W' && content[9] == (byte)'E' && content[10] == (byte)'B' && content[11] == (byte)'P')
        {
            return ImageKind.WebP;
        }

        return ImageKind.Unknown;
    }

    /// <summary>
    /// Maps a file name's extension to the image kind its content must be, or <c>null</c> when the
    /// extension is not an allowed image extension.
    /// </summary>
    private static ImageKind? AllowedKindForExtension(string? fileName) =>
        Path.GetExtension(fileName ?? string.Empty).ToLowerInvariant() switch
        {
            ".jpg" or ".jpeg" => ImageKind.Jpeg,
            ".png" => ImageKind.Png,
            ".webp" => ImageKind.WebP,
            _ => null,
        };

    /// <summary>The stored extension for a detected image kind.</summary>
    private static string ExtensionFor(ImageKind kind) => kind switch
    {
        ImageKind.Jpeg => ".jpg",
        ImageKind.Png => ".png",
        ImageKind.WebP => ".webp",
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown image kind."),
    };

    private string GetUploadsRoot()
    {
        var webRoot = string.IsNullOrWhiteSpace(_environment.WebRootPath)
            ? Path.Combine(_environment.ContentRootPath, "wwwroot")
            : _environment.WebRootPath;

        return Path.Combine(webRoot, UploadsFolderName);
    }

    /// <summary>Guards every file operation so it can only ever touch the uploads folder.</summary>
    private bool IsInsideUploadsRoot(string fullPath)
    {
        var root = Path.GetFullPath(GetUploadsRoot());
        var comparison = OperatingSystem.IsWindows()
            ? StringComparison.OrdinalIgnoreCase
            : StringComparison.Ordinal;

        return fullPath.StartsWith(root + Path.DirectorySeparatorChar, comparison) ||
               string.Equals(fullPath, root, comparison);
    }

    /// <summary>An image format identified from the file's real content.</summary>
    private enum ImageKind
    {
        Unknown = 0,
        Jpeg,
        Png,
        WebP,
    }
}
