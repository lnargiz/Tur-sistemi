namespace Service.DTOs.Booking;

public class BookingCreateDto
{
    public int TourId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public int SeatCount { get; set; }
}