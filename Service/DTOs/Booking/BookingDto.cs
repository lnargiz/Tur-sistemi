using Domain.Enums;

namespace Service.DTOs.Booking;

public class BookingDto
{
    public int Id { get; set; }

    public int TourId { get; set; }

    public string CustomerName { get; set; } = string.Empty;

    public int SeatCount { get; set; }

    public decimal? TotalPrice { get; set; }

    public BookingStatus Status { get; set; }

    public DateOnly CreatedAt { get; set; }
}