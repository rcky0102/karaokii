namespace karaoke.Models;

public class AdminDashboardViewModel
{
    public string DisplayName { get; set; } = string.Empty;
    public int TotalUsers { get; set; }
    public int TotalSingers { get; set; }
    public List<SingerSummary> Singers { get; set; } = new();
}

public class SingerSummary
{
    public string UserName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string DisplayName { get; set; } = string.Empty;
}
