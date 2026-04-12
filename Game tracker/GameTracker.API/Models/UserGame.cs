namespace GameTracker.API.Models;

public class UserGame
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int GameId { get; set; }
    public Game Game { get; set; } = null!;

    public string Status { get; set; } = string.Empty;
    public decimal? HoursPlayed { get; set; }
    public decimal? PersonalRating { get; set; }
    public string? Notes { get; set; }
    public DateTime? LastPlayedAt { get; set; }

    public DateTime CreatedAt { get; set; }
}