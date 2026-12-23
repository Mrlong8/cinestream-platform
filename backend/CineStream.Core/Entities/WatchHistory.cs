namespace CineStream.Core.Entities;

public class WatchHistory
{
    public long Id { get; set; }
    public int UserId { get; set; }
    public int EpisodeId { get; set; }
    public int ProgressSeconds { get; set; }
    public bool IsCompleted { get; set; }
    public DateTime LastWatchedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null!;
    public Episode Episode { get; set; } = null!;
}
