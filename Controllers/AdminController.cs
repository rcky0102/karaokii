using karaoke.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace karaoke.Controllers;

[Authorize(Roles = "admin")]
public class AdminController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;

    public AdminController(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var users = _userManager.Users.OrderBy(u => u.UserName).ToList();
        var singers = new List<SingerSummary>();

        foreach (var user in users)
        {
            if (await _userManager.IsInRoleAsync(user, "singer"))
            {
                var claims = await _userManager.GetClaimsAsync(user);
                singers.Add(new SingerSummary
                {
                    UserName = user.UserName ?? string.Empty,
                    Email = user.Email,
                    DisplayName = claims.FirstOrDefault(c => c.Type == "DisplayName")?.Value ?? user.UserName ?? "Singer"
                });
            }
        }

        var model = new AdminDashboardViewModel
        {
            DisplayName = User.FindFirst("DisplayName")?.Value ?? User.Identity?.Name ?? "Admin",
            TotalUsers = users.Count,
            TotalSingers = singers.Count,
            Singers = singers
        };

        return View("~/Views/Users/Admin/Index.cshtml", model);
    }
}
