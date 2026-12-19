using Repository.Data;
using Domain.Models;
using Domain.Enums;
using Domain.Filters;
using Repository.Repositories.IRepositories;

namespace Repository.Repositories;

public class BookingRepository : BaseRepository<Booking>, IBookingRepository
{
    public BookingRepository(AppDbContext context) : base(context)
    {
    }

    public Dictionary<int, int> ActiveTotals()
    {
        return Items
            .Where(b => b.Status == BookingStatus.Active)
            .GroupBy(b => b.TourId)
            .Select(g => new
            {
                TourId = g.Key,
                Seats = g.Sum(b => b.SeatCount)
            })
            .ToDictionary(x => x.TourId, x => x.Seats);
    }

    public bool ExistsForTour(int tourId)
    {
        return Items.Any(b => b.TourId == tourId);
    }

    public int ActiveSeats(int tourId, int exceptId = 0)
    {
        return Items
            .Where(b => b.TourId == tourId &&
                        b.Id != exceptId &&
                        b.Status == BookingStatus.Active)
            .Sum(b => b.SeatCount);
    }

    public List<Booking> GetBookingsByTour(int tourId)
    {
        return Items
            .Where(b => b.TourId == tourId)
            .OrderBy(b => b.Id)
            .ToList();
    }

    public List<Booking> SearchBookings(string name)
    {
        return Items
            .Where(b => b.CustomerName.Contains(name))
            .OrderBy(b => b.Id)
            .ToList();
    }

    public List<Booking> FilterBookings(BookingFilter f)
    {
        var query = Items.AsQueryable();

        if (f.Status != null)
            query = query.Where(b => b.Status == f.Status);

        if (f.From != null)
            query = query.Where(b => b.CreatedAt >= f.From);

        if (f.To != null)
            query = query.Where(b => b.CreatedAt <= f.To);

        if (f.Order == SortOrder.Asc)
            return query.OrderBy(b => b.SeatCount)
                        .ThenBy(b => b.Id)
                        .ToList();

        return query.OrderByDescending(b => b.SeatCount)
                    .ThenBy(b => b.Id)
                    .ToList();
    }
}