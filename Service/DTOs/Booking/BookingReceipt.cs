namespace Service.DTOs.Booking;

public class BookingReceipt
{
    public int Id { get; set; }
    public decimal Price { get; set; }
    public int Seats { get; set; }
    public decimal Total => Price * Seats;
    public int Remaining { get; set; }
}