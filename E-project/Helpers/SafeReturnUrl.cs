using Microsoft.AspNetCore.Mvc;

namespace E_project.Helpers;

/// <summary>
/// The one place a return URL is accepted (ARCHITECTURE Section 30: every return URL must pass
/// <c>Url.IsLocalUrl</c>, otherwise a fallback is used). Used by login, Google sign-in, registration,
/// and the guest donation flow.
/// </summary>
public static class SafeReturnUrl
{
    /// <summary>The approved fallback: the Home page.</summary>
    public const string Fallback = "/";

    /// <summary>
    /// Returns the candidate only when it is a local URL for this application; otherwise the fallback.
    /// An empty or whitespace candidate also returns the fallback, so callers never need a null check.
    /// </summary>
    /// <param name="urlHelper">The controller's <c>Url</c> helper, which supplies <c>IsLocalUrl</c>.</param>
    /// <param name="candidate">The untrusted return URL, normally from the query string or a form field.</param>
    /// <param name="fallback">Where to go when the candidate is not local; Home by default.</param>
    public static string LocalOrFallback(
        this IUrlHelper urlHelper,
        string? candidate,
        string fallback = Fallback)
    {
        ArgumentNullException.ThrowIfNull(urlHelper);

        return !string.IsNullOrWhiteSpace(candidate) && urlHelper.IsLocalUrl(candidate)
            ? candidate
            : fallback;
    }
}
