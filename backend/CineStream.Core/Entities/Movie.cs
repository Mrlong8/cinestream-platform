namespace CineStream.Core.Entities;

public class Movie
{
    public int Id { get; set; }
    public int CreatedByUserId { get; set; }
    public int? TmdbId { get; set; }
    public string Title { get; set; } = null!;
    public string Slug { get; set; } = null!;
    public string? Description { get; set; }
    public string? PosterUrl { get; set; }
    public string? BackdropUrl { get; set; }
    public string? TrailerUrl { get; set; }
    public string MovieType { get; set; } = null!;
    public string AccessLevel { get; set; } = null!;
    public string ApprovalStatus { get; set; } = null!;
    public bool IsInCinema { get; set; }
    public DateTime? ReleaseDate { get; set; }
    public long TotalViews { get; set; }
    public decimal AverageRating { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User CreatedByUser { get; set; } = null!;
    public ICollection<MovieGenre> MovieGenres { get; set; } = new List<MovieGenre>();
    public ICollection<Season> Seasons { get; set; } = new List<Season>();
    public ICollection<Episode> Episodes { get; set; } = new List<Episode>();
    public ICollection<Watchlist> Watchlists { get; set; } = new List<Watchlist>();
    public ICollection<MovieFollow> MovieFollows { get; set; } = new List<MovieFollow>();
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
    public ICollection<Showtime> Showtimes { get; set; } = new List<Showtime>();
}
