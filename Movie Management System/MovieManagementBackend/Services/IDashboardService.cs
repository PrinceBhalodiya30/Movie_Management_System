using MovieManagementBackend.DTOs;

namespace MovieManagementBackend.Services;

public interface IDashboardService
{
    Task<DashboardDto> GetDashboardStatsAsync();
}
