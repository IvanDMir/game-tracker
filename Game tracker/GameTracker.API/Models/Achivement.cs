namespace GameTracker.API.Models;

public class Achievement
{
    public int Id { get; set; }
    
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }

    public string ? ImageUrl { get; set; }

    public int IgdbId { get; set; } 
    
    public int GameId { get; set; }
    public Game Game { get; set; } = null!;
}