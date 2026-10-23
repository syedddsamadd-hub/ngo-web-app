namespace E_project.Services.Files;

/// <summary>
/// The Admin-managed image folders under <c>wwwroot/uploads/</c> (RULES Section 14; DESIGN Section 10).
/// An enum rather than a path string, so a caller can never point an upload outside these folders.
/// </summary>
public enum UploadFolder
{
    /// <summary>NGO logos and cover images.</summary>
    Ngos,

    /// <summary>Cause images.</summary>
    Causes,

    /// <summary>Programme images.</summary>
    Programs,

    /// <summary>Gallery photos.</summary>
    Gallery,

    /// <summary>Corporate partner logos.</summary>
    Partners,

    /// <summary>Testimonial avatars.</summary>
    Testimonials,

    /// <summary>Team member photos.</summary>
    Team,
}

/// <summary>Maps <see cref="UploadFolder"/> to its folder name.</summary>
public static class UploadFolderExtensions
{
    /// <summary>The folder name as it appears under <c>wwwroot/uploads/</c>.</summary>
    public static string ToFolderName(this UploadFolder folder) => folder switch
    {
        UploadFolder.Ngos => "ngos",
        UploadFolder.Causes => "causes",
        UploadFolder.Programs => "programs",
        UploadFolder.Gallery => "gallery",
        UploadFolder.Partners => "partners",
        UploadFolder.Testimonials => "testimonials",
        UploadFolder.Team => "team",
        _ => throw new ArgumentOutOfRangeException(nameof(folder), folder, "Unknown upload folder."),
    };
}
