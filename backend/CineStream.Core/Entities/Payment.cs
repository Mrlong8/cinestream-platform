namespace CineStream.Core.Entities;

public class Payment
{
    public long Id { get; set; }
    public int UserId { get; set; }
    public long? BookingId { get; set; }
    public int? UserSubscriptionId { get; set; }
    public string TargetType { get; set; } = null!;
    public decimal Amount { get; set; }
    public string Provider { get; set; } = null!;
    public string IdempotencyKey { get; set; } = null!;
    public string? ProviderTxnRef { get; set; }
    public string Status { get; set; } = null!;
    public DateTime? PaidAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null!;
    public Booking? Booking { get; set; }
    public UserSubscription? UserSubscription { get; set; }
}
