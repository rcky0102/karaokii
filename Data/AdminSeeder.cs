using System.Security.Claims;
using karaoke.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace karaoke.Data;

public class AdminSeeder
{
    private readonly KaraOkiiDbContext _context;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IConfiguration _configuration;
    private readonly ILogger<AdminSeeder> _logger;

    public AdminSeeder(
        KaraOkiiDbContext context,
        RoleManager<IdentityRole> roleManager,
        UserManager<ApplicationUser> userManager,
        IConfiguration configuration,
        ILogger<AdminSeeder> logger)
    {
        _context = context;
        _roleManager = roleManager;
        _userManager = userManager;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task SeedAsync()
    {
        await _context.Database.MigrateAsync();

        foreach (var role in new[] { "admin", "singer" })
        {
            if (!await _roleManager.RoleExistsAsync(role))
            {
                await _roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        var userName = _configuration["Seed:Admin:UserName"] ?? "admin";
        var email = _configuration["Seed:Admin:Email"] ?? "admin@karaokii.local";
        var password = _configuration["Seed:Admin:Password"] ?? "Admin@123";
        var displayName = _configuration["Seed:Admin:DisplayName"] ?? "Admin";

        var admin = await _userManager.FindByNameAsync(userName)
            ?? await _userManager.FindByEmailAsync(email);

        if (admin is null)
        {
            admin = new ApplicationUser
            {
                UserName = userName,
                Email = email,
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(admin, password);
            if (!result.Succeeded)
            {
                _logger.LogError("Admin seed failed: {Errors}", string.Join("; ", result.Errors.Select(e => e.Description)));
                return;
            }

            await _userManager.AddClaimAsync(admin, new Claim("DisplayName", displayName));
        }

        if (!await _userManager.IsInRoleAsync(admin, "admin"))
        {
            await _userManager.AddToRoleAsync(admin, "admin");
        }
    }
}
