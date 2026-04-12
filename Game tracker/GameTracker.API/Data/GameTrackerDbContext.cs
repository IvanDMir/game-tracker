using Microsoft.EntityFrameworkCore;
using GameTracker.API.Models;

namespace GameTracker.API.Data; 

public class GameTrackerDbContext : DbContext
{
    public GameTrackerDbContext(DbContextOptions<GameTrackerDbContext> options) : base(options)
    {
    }

    public DbSet<Game> Games { get; set; } = null!;
    public DbSet<Achievement> Achievements { get; set; } = null!;
    public DbSet<User> Users { get; set; } = null!;
    public DbSet<UserAchievement> UserAchievement { get; set; } = null!;

    public DbSet<UserGame> UserGames { get; set; } = null!;
    
}