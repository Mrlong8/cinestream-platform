namespace CineStream.Core.Entities;

public class Booking
{
    public long Id { get; set; }
    public string BookingCode { get; set; } = null!;
    public int UserId { get; set; }
    public int ShowtimeId { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = null!;
    public DateTime ExpiresAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null!;
    public Showtime Showtime { get; set; } = null!;
    public ICollection<BookingSeat> BookingSeats { get; set; } = new List<BookingSeat>();
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
