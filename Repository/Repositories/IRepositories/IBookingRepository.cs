using Domain.Models;
using Domain.Filters;

namespace Repository.Repositories.IRepositories;

public interface IBookingRepository : IBaseRepository<Booking>
{
    Dictionary<int, int> ActiveTotals();
    bool ExistsForTour(int tourId);
    int ActiveSeats(int tourId, int exceptId = 0);
    List<Booking> GetBookingsByTour(int tourId);
    List<Booking> SearchBookings(string name);
    List<Booking> FilterBookings(BookingFilter f);
}