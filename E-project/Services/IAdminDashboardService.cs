using E_project.Services.Admin;

namespace E_project.Services;

/// <summary>
/// The Admin dashboard's read side (DESIGN 8.15; TASKS P5-01). It computes the six stat-card figures, the
/// five most recent donations, and the five most recent queries in one place, so the controller holds no
/// database or business logic (RULES Section 5).
/// </summary>
public interface IAdminDashboardService
{
    /// <summary>Reads the dashboard snapshot from the database.</summary>
    Task<AdminDashboardSnapshot> GetAsync(CancellationToken cancellationToken = default);
}
