using karaoke.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace karaoke.Data;

public class KaraOkiiDbContext : IdentityDbContext<ApplicationUser>
{
    public KaraOkiiDbContext(DbContextOptions<KaraOkiiDbContext> options)
        : base(options)
    {
    }
}
