namespace EmployeeManagement.Application.DTOs.Dashboard;

public class DashboardStatsDto
{
    public int TotalEmployees { get; set; }
    public int ActiveEmployees { get; set; }
    public int TotalDepartments { get; set; }
    public int RecentActivityCount { get; set; }
    public IEnumerable<object> RecentEmployees { get; set; } = new List<object>();
}
