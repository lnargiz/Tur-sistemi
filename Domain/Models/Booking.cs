using Domain.Enums;

namespace Domain.Models;

public class Booking : BaseEntity
{
    public int TourId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public int SeatCount { get; set; }
    public List<decimal?>? SeatPrices { get; set; }
    public BookingStatus Status { get; set; }
    public DateOnly CreatedAt { get; set; }
    public Tour Tour { get; set; } = null!;
}