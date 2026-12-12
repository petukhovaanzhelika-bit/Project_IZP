using Microsoft.EntityFrameworkCore;

namespace Project_IZP.ApiService;

public class UserProfile
{
    public int Id { get; set; }
    public string Username { get; set; } = "";
    public string Password { get; set; } = "";
    public int CoinsBalance { get; set; } = 0;
    public string ActiveShip { get; set; } = "🚀";
    public string OwnedShips { get; set; } = "🚀";
}

public class FocusSession
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public DateTime StartTime { get; set; } = DateTime.Now;
    public int DurationMinutes { get; set; }
    public bool IsSuccess { get; set; }
}

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<UserProfile> Users { get; set; }
    public DbSet<FocusSession> Sessions { get; set; }
}