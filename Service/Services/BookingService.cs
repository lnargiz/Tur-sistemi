using Service.Helpers.Exceptions;
using Service.Helpers.Constants;
using Service.Helpers.Validators;
using Repository.UnitOfWork;
using Domain.Models;
using Domain.Filters;
using Domain.Enums;
using Service.DTOs.Booking;
using Service.Services.IServices;

namespace Service.Services;

public class BookingService : IBookingService
{
    private readonly IUnitOfWork _work;

    public BookingService(IUnitOfWork work)
    {
        _work = work;
    }

    private Booking Find(int id)
    {
        return _work.Bookings.GetById(id)
            ?? throw new NotFoundException(Messages.BookingMissing(id));
    }

    private static void SetSeats(
        Booking item,
        int newCount,
        decimal currentPrice)
    {
        var prices = item.SeatPrices
            ?? Enumerable.Repeat<decimal?>(null, item.SeatCount).ToList();

        if (prices.Count != item.SeatCount)
        {
            throw new ValidationException(
                "Yer sayı ilə qiymət siyahısı uyğun gəlmir.");
        }

        while (prices.Count < newCount)
        {
            prices.Add(currentPrice);
        }

        if (prices.Count > newCount)
        {
            prices.RemoveRange(
                newCount, prices.Count - newCount);
        }

        item.SeatPrices = prices;
        item.SeatCount = newCount;
    }

    private static BookingDto Map(Booking item)
    {
        var prices = item.SeatPrices;

        decimal? total = null;

        if (prices != null &&
            prices.Count == item.SeatCount &&
            prices.All(p => p.HasValue))
        {
            total = prices.Sum();
        }

        return new BookingDto
        {
            Id = item.Id,
            TourId = item.TourId,
            CustomerName = item.CustomerName,
            SeatCount = item.SeatCount,
            TotalPrice = total,
            Status = item.Status,
            CreatedAt = item.CreatedAt
        };
    }

    private Tour FindTour(int id)
    {
        return _work.Tours.GetById(id)
            ?? throw new NotFoundException(Messages.TourMissing(id));
    }

    public BookingDto GetById(int id)
    {
        return Map(Find(id));
    }

    public List<BookingDto> GetAll()
    {
        return _work.Bookings.GetAll()
            .Select(Map)
            .ToList();
    }

    public List<BookingDto> SearchBookings(string word)
    {
        return _work.Bookings
            .SearchBookings(TourValidator.Keyword(word))
            .Select(Map)
            .ToList();
    }

    public List<BookingDto> FilterBookings(BookingFilter filter)
    {
        if (filter.Status.HasValue &&
            !Enum.IsDefined(filter.Status.Value))
        {
            throw new ValidationException(
                "Status Active və ya Cancelled olmalıdır.");
        }

        if (filter.From.HasValue)
            TourValidator.Date(filter.From.Value, true);

        if (filter.To.HasValue)
            TourValidator.Date(filter.To.Value, true);

        if (!Enum.IsDefined(filter.Order))
            throw new ValidationException(Messages.Invalid);

        if (filter.From > filter.To)
            throw new ValidationException(Messages.Range);

        return _work.Bookings.FilterBookings(filter)
            .Select(Map)
            .ToList();
    }

    public BookingReceipt Create(BookingCreateDto dto)
    {
        var item = new Booking();

        var receipt = new BookingReceipt();

        _work.RunTransaction(() =>
        {
            var tour = FindTour(dto.TourId);

            BookingValidator.CheckDate(tour.StartDate);

            int available = tour.Capacity -
                _work.Bookings.ActiveSeats(tour.Id);

            item.TourId = tour.Id;

            item.CustomerName =
                BookingValidator.Name(dto.CustomerName);

            int newCount = BookingValidator.Seats(
                dto.SeatCount, available);

            SetSeats(item, newCount, tour.Price);

            item.CreatedAt = DateOnly.FromDateTime(DateTime.Today);

            item.Status = BookingStatus.Active;

            _work.Bookings.Create(item);

            receipt.Price = tour.Price;
            receipt.Seats = item.SeatCount;
            receipt.Remaining = available - item.SeatCount;
        });

        receipt.Id = item.Id;

        return receipt;
    }

    public void Update(int id, BookingUpdateDto dto)
    {
        _work.RunTransaction(() =>
        {
            var item = Find(id);

            if (item.Status != BookingStatus.Active)
            {
                throw new OperationNotAllowedException(
                    "Ləğv edilmiş rezervasiya yenilənmir.");
            }

            var tour = FindTour(item.TourId);

            int available = tour.Capacity -
                _work.Bookings.ActiveSeats(tour.Id, id);

            BookingValidator.CheckDate(tour.StartDate);

            item.CustomerName =
                BookingValidator.Name(dto.CustomerName);

            int newCount = BookingValidator.Seats(
                dto.SeatCount, available);

            SetSeats(item, newCount, tour.Price);

            _work.Bookings.Update(item);
        });
    }

    public void Delete(int id)
    {
        _work.RunTransaction(() =>
        {
            _work.Bookings.Delete(Find(id));
        });
    }

    public bool CancelBooking(int bookingId)
    {
        bool changed = false;

        _work.RunTransaction(() =>
        {
            var item = Find(bookingId);

            if (item.Status == BookingStatus.Cancelled)
                return;

            changed = true;

            item.Status = BookingStatus.Cancelled;

            _work.Bookings.Update(item);
        });

        return changed;
    }

    public List<BookingDto> GetBookingsByTour(int tourId)
    {
        FindTour(tourId);

        return _work.Bookings.GetBookingsByTour(tourId)
            .Select(Map)
            .ToList();
    }
}