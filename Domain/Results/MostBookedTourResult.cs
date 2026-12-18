namespace Domain.Results;

public class MostBookedTourResult
{
    public int Id { get; set; }
    public DateOnly StartDate { get; set; }
    public string TourName { get; set; } = string.Empty;
    public int TotalSeats { get; set; }
}