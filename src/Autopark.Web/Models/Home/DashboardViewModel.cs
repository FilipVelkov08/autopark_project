using Autopark.Services.Dashboard;

namespace Autopark.Web.Models.Home;

/// <summary>Всичко, което изгледът на началната страница показва.</summary>
public class DashboardViewModel
{
    public string FullName { get; set; } = string.Empty;
    public string RoleName { get; set; } = string.Empty;
    public DashboardSummary Summary { get; set; } = new();
}
