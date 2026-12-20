// Service/Services/TourService.cs

using Service.Helpers.Exceptions;
using Service.Helpers.Constants;
using Service.Helpers.Validators;
using Repository.UnitOfWork;
using Domain.Models;
using Domain.Filters;
using Domain.Results;
using Service.DTOs.Tour;
using Service.Services.IServices;

namespace Service.Services;

public class TourService : ITourService
{
    private readonly IUnitOfWork _work;

    public TourService(IUnitOfWork work)
    {
        _work = work;
    }

    private Tour Find(int id)
    {
        return _work.Tours.GetById(id)
            ?? throw new NotFoundException(Messages.TourMissing(id));
    }

    private static TourDto Map(Tour item, int taken)
    {
        return new TourDto
        {
            AvailableSeats = item.Capacity - taken,
            Id = item.Id,
            Name = item.Name,
            Destination = item.Destination,
            StartDate = item.StartDate,
            Price = item.Price,
            Capacity = item.Capacity
        };
    }

    private List<TourDto> MapList(List<Tour> tours)
    {
        var totals = _work.Bookings.ActiveTotals();

        return tours.Select(t =>
            Map(t, totals.GetValueOrDefault(t.Id))).ToList();
    }

    private void SetFields(
        Tour tour,
        string name,
        string destination,
        DateOnly date,
        decimal price,
        int capacity)
    {
        bool editing = tour.Id > 0;

        bool past = editing &&
            tour.StartDate < DateOnly.FromDateTime(DateTime.Today);

        int occupied = editing
            ? _work.Bookings.ActiveSeats(tour.Id)
            : 0;

        destination = TourValidator.Text(
            destination, "İstiqamət");

        if (past && date != tour.StartDate)
        {
            throw new OperationNotAllowedException(
                "Keçmiş turun tarixini dəyişmək olmaz.");
        }

        if (occupied > 0 &&
            (date != tour.StartDate ||
             destination != tour.Destination))
        {
            throw new OperationNotAllowedException(
                "Aktiv rezervasiya varsa, turun tarixini və istiqamətini dəyişmək olmaz.");
        }

        if (!past)
        {
            tour.StartDate = TourValidator.Date(date);
        }

        tour.Name = TourValidator.Text(name, "Turun adı", 150);

        tour.Destination = destination;

        tour.Price = TourValidator.Price(price);

        tour.Capacity = TourValidator.Capacity(
            capacity, occupied);

        if (_work.Tours.Duplicate(tour))
        {
            throw new AlreadyExistException(
                Messages.DuplicateTour);
        }
    }

    public TourDto GetById(int id)
    {
        return Map(
            Find(id),
            _work.Bookings.ActiveSeats(id));
    }

    public List<TourDto> GetAll()
    {
        return MapList(_work.Tours.GetAll());
    }

    public List<TourDto> SearchTours(string word)
    {
        return MapList(_work.Tours.SearchTours(
            TourValidator.Keyword(word)));
    }

    public List<TourDto> FilterTours(TourFilter filter)
    {
        if (filter.Destination != null)
        {
            filter.Destination = TourValidator.Text(
                filter.Destination, "İstiqamət");
        }

        if (filter.MinPrice.HasValue)
            TourValidator.Price(filter.MinPrice.Value, true);

        if (filter.MaxPrice.HasValue)
            TourValidator.Price(filter.MaxPrice.Value, true);

        if (filter.From.HasValue)
            TourValidator.Date(filter.From.Value, true);

        if (filter.To.HasValue)
            TourValidator.Date(filter.To.Value, true);

        if (!Enum.IsDefined(filter.Order))
            throw new ValidationException(Messages.Invalid);

        if (filter.From > filter.To)
            throw new ValidationException(Messages.Range);

        if (filter.MinPrice > filter.MaxPrice)
        {
            throw new ValidationException(
                "Minimum qiymət maksimumu keçə bilməz.");
        }

        return MapList(_work.Tours.FilterTours(filter));
    }

    public void CheckDuplicate(int id, TourCreateDto dto)
    {
        var tour = id == 0 ? new Tour() : Find(id);

        SetFields(
            tour,
            dto.Name,
            dto.Destination,
            dto.StartDate,
            dto.Price,
            dto.Capacity);
    }

    public int Create(TourCreateDto dto)
    {
        var tour = new Tour();

        SetFields(
            tour,
            dto.Name,
            dto.Destination,
            dto.StartDate,
            dto.Price,
            dto.Capacity);

        _work.Tours.Create(tour);

        _work.SaveChanges();

        return tour.Id;
    }

    public void Update(int id, TourUpdateDto dto)
    {
        _work.RunTransaction(() =>
        {
            var tour = Find(id);

            SetFields(
                tour,
                dto.Name,
                dto.Destination,
                dto.StartDate,
                dto.Price,
                dto.Capacity);

            _work.Tours.Update(tour);
        });
    }

    public void CheckDelete(int id)
    {
        if (_work.Bookings.ExistsForTour(id))
        {
            throw new OperationNotAllowedException(
                "Rezervasiyası olan tur silinə bilməz.");
        }
    }

    public void Delete(int id)
    {
        _work.RunTransaction(() =>
        {
            var tour = Find(id);

            CheckDelete(id);

            _work.Tours.Delete(tour);
        });
    }

    public int GetAvailableSeats(int tourId)
    {
        return Find(tourId).Capacity -
            _work.Bookings.ActiveSeats(tourId);
    }

    public List<MostBookedTourResult> GetMostBookedTours(int topCount)
    {
        if (topCount < 1)
            throw new ValidationException(Messages.Number);

        return _work.Tours.GetMostBookedTours(topCount);
    }
}