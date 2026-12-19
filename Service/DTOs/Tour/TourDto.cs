namespace Service.DTOs.Tour;

public class TourDto
{
    public int AvailableSeats { get; set; }
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Destination { get; set; } = string.Empty;
    public DateOnly StartDate { get; set; }
    public decimal Price { get; set; }
    public int Capacity { get; set; }
}