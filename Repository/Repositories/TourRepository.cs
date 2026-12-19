using Repository.Data;
using Domain.Models;
using Domain.Enums;
using Domain.Filters;
using Domain.Results;
using Repository.Repositories.IRepositories;

namespace Repository.Repositories;

public class TourRepository : BaseRepository<Tour>, ITourRepository
{
    public TourRepository(AppDbContext context) : base(context)
    {
    }

    public bool Duplicate(Tour tour)
    {
        return Items.Any(t =>
            t.Id != tour.Id &&
            t.Name == tour.Name &&
            t.Destination == tour.Destination &&
            t.StartDate == tour.StartDate &&
            t.Price == tour.Price &&
            t.Capacity == tour.Capacity);
    }

    public List<Tour> SearchTours(string word)
    {
        return Items
            .Where(t => t.Name.Contains(word) ||
                        t.Destination.Contains(word))
            .OrderBy(t => t.Id)
            .ToList();
    }

    public List<Tour> FilterTours(TourFilter f)
    {
        var query = Items.AsQueryable();

        if (f.Destination != null)
            query = query.Where(t => t.Destination == f.Destination);

        if (f.MinPrice != null)
            query = query.Where(t => t.Price >= f.MinPrice);

        if (f.MaxPrice != null)
            query = query.Where(t => t.Price <= f.MaxPrice);

        if (f.From != null)
            query = query.Where(t => t.StartDate >= f.From);

        if (f.To != null)
            query = query.Where(t => t.StartDate <= f.To);

        if (f.Order == SortOrder.Asc)
            return query.OrderBy(t => t.Price)
                        .ThenBy(t => t.Id)
                        .ToList();

        return query.OrderByDescending(t => t.Price)
                    .ThenBy(t => t.Id)
                    .ToList();
    }

    public List<MostBookedTourResult> GetMostBookedTours(int topCount)
    {
        return Items
            .Where(t => t.Bookings.Any(b =>
                b.Status == BookingStatus.Active))
            .Select(t => new
            {
                t.Id,
                t.Name,
                t.StartDate,
                Seats = t.Bookings
                    .Where(b => b.Status == BookingStatus.Active)
                    .Sum(b => b.SeatCount)
            })
            .OrderByDescending(x => x.Seats)
            .ThenBy(x => x.Id)
            .Take(topCount)
            .Select(x => new MostBookedTourResult
            {
                Id = x.Id,
                StartDate = x.StartDate,
                TourName = x.Name,
                TotalSeats = x.Seats
            })
            .ToList();
    }
}