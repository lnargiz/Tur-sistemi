namespace Service.DTOs.Booking;

public class BookingUpdateDto
{
    public string CustomerName { get; set; } = string.Empty;
    public int SeatCount { get; set; }
}