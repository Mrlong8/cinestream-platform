namespace CineStream.Core.Entities;

public class Season
{
    public int Id { get; set; }
    public int MovieId { get; set; }
    public int SeasonNumber { get; set; }
    public string Title { get; set; } = null!;
    public DateTime? ReleaseDate { get; set; }

    public Movie Movie { get; set; } = null!;
    public ICollection<Episode> Episodes { get; set; } = new List<Episode>();
}
