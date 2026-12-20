using Service.Helpers.Exceptions;
using Domain.Enums;
using Domain.Filters;
using Service.DTOs.Booking;
using Service.Helpers.Validators;
using Service.Services.IServices;
using TourApp.Helpers.Enums;
using TourApp.Helpers.Extensions;
using TourApp.Helpers.Inputs;
using static TourApp.Helpers.Inputs.InputHelper;

namespace TourApp.Controllers;

public class BookingController
{
    private readonly IBookingService _service;
    private readonly ITourService _tours;

    public BookingController(
        IBookingService service,
        ITourService tours)
    {
        _service = service;
        _tours = tours;
    }

    private BookingDto SelectBooking()
    {
        return NumberInput.Find(
            "Rezervasiyanın ID-si", _service.GetById);
    }

    public void Execute(BookingMenu choice)
    {
        switch (choice)
        {
            case BookingMenu.Create:
                Create();
                break;

            case BookingMenu.All:
                _service.GetAll()
                    .Show(Print, "Rezervasiya siyahısı boşdur.");
                break;

            case BookingMenu.Find:
                Print(SelectBooking());
                break;

            case BookingMenu.Update:
                Update();
                break;

            case BookingMenu.Delete:
                Delete();
                break;

            case BookingMenu.ByTour:
                NumberInput.Find(
                    "Turun ID-si", _service.GetBookingsByTour)
                    .Show(Print, "Bu tur üçün rezervasiya yoxdur.");
                break;

            case BookingMenu.Search:
                _service.SearchBookings(TextInput.Keyword())
                    .Show(Print);
                break;

            case BookingMenu.Filter:
                Filter();
                break;

            case BookingMenu.Cancel:
                bool changed = NumberInput.Find(
                    "Rezervasiyanın ID-si",
                    _service.CancelBooking);

                Console.WriteLine(changed
                    ? "Rezervasiya ləğv edildi."
                    : "Rezervasiya artıq ləğv olunub.");
                break;
        }
    }

    private static void Print(BookingDto x)
    {
        string status = x.Status == BookingStatus.Active
            ? "Aktiv (Active)"
            : "Ləğv edilib (Cancelled)";

        string total = x.TotalPrice.HasValue
            ? $"{x.TotalPrice.Value:F2} AZN"
            : "əvvəlki qiymət məlum deyil";

        Console.WriteLine(
            $"#{x.Id} | Tur #{x.TourId} | {x.CustomerName} | {x.SeatCount} yer | {status} | {x.CreatedAt:dd.MM.yyyy}");

        Console.WriteLine(
            $"Rezervasiya məbləği: {total}");
    }

    private void Create()
    {
        var tour = NumberInput.Find("Turun ID-si", id =>
        {
            var selected = _tours.GetById(id);

            BookingValidator.CheckDate(selected.StartDate);

            if (selected.AvailableSeats <= 0)
            {
                throw new InsufficientSeatsException(
                    "Bu turda boş yer qalmayıb. Boş yer sayı: 0.");
            }

            return selected;
        });

        TourController.Print(tour);

        var dto = new BookingCreateDto
        {
            TourId = tour.Id,

            CustomerName = Ask(
                "Müştərinin adı", BookingValidator.Name),

            SeatCount = NumberInput.Seats(tour.AvailableSeats)
        };

        var result = _service.Create(dto);

        Console.WriteLine(
            $"Rezervasiya yaradıldı. ID: {result.Id}");

        Console.WriteLine(
            $"Adambaşına qiymət: {result.Price:F2} AZN");

        Console.WriteLine(
            $"Yer sayı: {result.Seats}");

        Console.WriteLine(
            $"Ümumi məbləğ: {result.Total:F2} AZN");

        Console.WriteLine(
            $"Qalan boş yer: {result.Remaining}");
    }

    private void Update()
    {
        var old = NumberInput.Find(
            "Rezervasiyanın ID-si", id =>
        {
            var selected = _service.GetById(id);

            if (selected.Status != BookingStatus.Active)
            {
                throw new OperationNotAllowedException(
                    "Ləğv edilmiş rezervasiya yenilənmir.");
            }

            BookingValidator.CheckDate(
                _tours.GetById(selected.TourId).StartDate);

            return selected;
        });

        var tour = _tours.GetById(old.TourId);

        Print(old);

        Console.WriteLine(
            "Əvvəlki dəyəri saxlamaq üçün Enter basın.");

        Console.WriteLine(
            $"Hər əlavə yer üçün qiymət: {tour.Price:F2} AZN");

        var data = new BookingUpdateDto
        {
            CustomerName = Ask(
                "Müştərinin adı",
                BookingValidator.Name,
                old.CustomerName),

            SeatCount = NumberInput.Seats(
                tour.AvailableSeats + old.SeatCount,
                old.SeatCount)
        };

        if (data.CustomerName == old.CustomerName &&
            data.SeatCount == old.SeatCount)
        {
            Console.WriteLine("Heç bir dəyişiklik edilmədi.");
            return;
        }

        _service.Update(old.Id, data);

        Console.WriteLine("Rezervasiya yeniləndi.");

        Print(_service.GetById(old.Id));
    }

    private void Delete()
    {
        var item = SelectBooking();

        Print(item);

        if (!ConfirmDelete())
        {
            Console.WriteLine("Rezervasiya silinmədi.");
            return;
        }

        _service.Delete(item.Id);

        Console.WriteLine("Rezervasiya silindi.");
    }

    private void Filter()
    {
        Console.WriteLine(
            "İstəyə bağlı meyarları Enter ilə keçin. Yaradılma tarixinə görə axtarış.");

        var filter = new BookingFilter();

        filter.Status = TextInput.Status();

        filter.From = DateInput.Filter("İlk tarix");

        filter.To = DateInput.Filter(
            "Son tarix", filter.From);

        filter.Order = (SortOrder)Choice(
            "Yer sayı üzrə 1 artan (ASC), 2 azalan (DESC)", 1, 2);

        _service.FilterBookings(filter).Show(Print);
    }
}