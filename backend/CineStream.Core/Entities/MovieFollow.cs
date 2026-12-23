namespace CineStream.Core.Entities;

public class MovieFollow
{
    public int UserId { get; set; }
    public int MovieId { get; set; }
    public bool NotifyNewEpisode { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null!;
    public Movie Movie { get; set; } = null!;
}
