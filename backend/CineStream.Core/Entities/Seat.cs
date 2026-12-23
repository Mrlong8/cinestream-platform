namespace CineStream.Core.Entities;

public class Seat
{
    public int Id { get; set; }
    public int RoomId { get; set; }
    public string RowLabel { get; set; } = null!;
    public int SeatNumber { get; set; }
    public string SeatType { get; set; } = null!;
    public bool IsActive { get; set; } = true;

    public Room Room { get; set; } = null!;
    public ICollection<BookingSeat> BookingSeats { get; set; } = new List<BookingSeat>();
}
