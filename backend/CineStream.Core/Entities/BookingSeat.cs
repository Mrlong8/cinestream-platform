namespace CineStream.Core.Entities;

public class BookingSeat
{
    public long Id { get; set; }
    public long BookingId { get; set; }
    public int ShowtimeId { get; set; }
    public int SeatId { get; set; }
    public decimal Price { get; set; }
    public string SeatHoldStatus { get; set; } = null!;

    public Booking Booking { get; set; } = null!;
    public Showtime Showtime { get; set; } = null!;
    public Seat Seat { get; set; } = null!;
}
