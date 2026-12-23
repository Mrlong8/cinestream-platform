namespace CineStream.Core.Entities;

public class Review
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int MovieId { get; set; }
    public int? ParentId { get; set; }
    public int? Rating { get; set; }
    public string Content { get; set; } = null!;
    public string Status { get; set; } = null!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null!;
    public Movie Movie { get; set; } = null!;
    public Review? Parent { get; set; }
    public ICollection<Review> Replies { get; set; } = new List<Review>();
}
