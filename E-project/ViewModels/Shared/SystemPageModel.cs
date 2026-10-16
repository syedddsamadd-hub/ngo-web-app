namespace E_project.ViewModels.Shared;

/// <summary>
/// One system page (DESIGN 6.15): a large status number, a friendly heading, and the two approved
/// actions. The design gives one approved sentence per status, used here as the heading; nothing else
/// is invented. No technical detail (a request id, an exception message, or a stack trace) is exposed.
/// </summary>
/// <param name="StatusCode">The status code shown large, for example 404.</param>
/// <param name="Heading">The approved friendly sentence for that status.</param>
/// <param name="DocumentTitle">The text after the page title in the document head (DESIGN 6.15).</param>
public sealed record SystemPageModel(int StatusCode, string Heading, string DocumentTitle)
{
    /// <summary>The page for a status code; anything unrecognised falls back to the 404 page.</summary>
    public static SystemPageModel ForStatus(int statusCode) => statusCode switch
    {
        403 => new SystemPageModel(403, "You do not have access to this page", "Access denied"),
        500 => new SystemPageModel(500, "Something went wrong on our side", "Something went wrong"),
        503 => new SystemPageModel(503, "We are making improvements. Please check back soon.", "Maintenance"),
        _ => new SystemPageModel(404, "We could not find that page", "Page not found")
    };
}
