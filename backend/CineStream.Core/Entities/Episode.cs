namespace CineStream.Core.Entities;

public class Episode
{
    public int Id { get; set; }
    public int MovieId { get; set; }
    public int? SeasonId { get; set; }
    public int EpisodeNumber { get; set; }
    public string Title { get; set; } = null!;
    public int DurationMinutes { get; set; }
    public string VideoSourceType { get; set; } = null!;
    public string VideoUrl { get; set; } = null!;
    public DateTime? AirDate { get; set; }
    public string Status { get; set; } = null!;
    public long ViewCount { get; set; }

    public Movie Movie { get; set; } = null!;
    public Season? Season { get; set; }
    public ICollection<WatchHistory> WatchHistories { get; set; } = new List<WatchHistory>();
}
