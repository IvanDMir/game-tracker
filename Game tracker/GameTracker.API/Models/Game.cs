namespace GameTracker.API.Models;

public class Game
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? CoverImageUrl { get; set; }
    public DateTime? ReleaseDate { get; set; }
    public int IgdbId  { get; set; }
    
    public decimal? IgdbRating { get; set; }
}