using System.Diagnostics;
using System.Security.Claims;
using Autopark.Data.Constants;
using Autopark.Data.Entities;
using Autopark.Services.Dashboard;
using Autopark.Web.Models;
using Autopark.Web.Models.Home;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Autopark.Web.Controllers;

/// <summary>
/// Началната страница (табло). Достъпна е само за влезли потребители.
/// Взима данните от IDashboardService (слоя Services), а не директно от базата.
/// </summary>
[Authorize]
public class HomeController : Controller
{
    private readonly IDashboardService dashboardService;
    private readonly UserManager<ApplicationUser> userManager;

    public HomeController(IDashboardService dashboardService, UserManager<ApplicationUser> userManager)
    {
        this.dashboardService = dashboardService;
        this.userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var user = await userManager.FindByIdAsync(userId);
        var roles = user != null ? await userManager.GetRolesAsync(user) : new List<string>();

        var model = new DashboardViewModel
        {
            FullName = user != null ? $"{user.FirstName} {user.LastName}" : User.Identity?.Name ?? string.Empty,
            RoleName = string.Join(", ", roles.Select(RoleNames.ToBulgarian)),
            Summary = await dashboardService.GetSummaryAsync(userId)
        };

        return View(model);
    }

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
