using Domain.Enums;

namespace Domain.Filters;

public class TourFilter
{
    public string? Destination { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public DateOnly? From { get; set; }
    public DateOnly? To { get; set; }
    public SortOrder Order { get; set; }

}