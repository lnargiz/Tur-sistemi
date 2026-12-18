using Domain.Enums;

namespace Domain.Filters;
public class BookingFilter
{
    public BookingStatus? Status { get; set; }
    public DateOnly? From { get; set; }
    public DateOnly? To { get; set; }
    public SortOrder Order { get; set; }
    
}