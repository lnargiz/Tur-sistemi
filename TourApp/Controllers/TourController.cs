// TourApp/Controllers/TourController.cs

using Domain.Enums;
using Domain.Filters;
using Service.DTOs.Tour;
using Service.Helpers.Validators;
using Service.Services.IServices;
using TourApp.Helpers.Enums;
using TourApp.Helpers.Extensions;
using TourApp.Helpers.Inputs;
using static TourApp.Helpers.Inputs.InputHelper;

namespace TourApp.Controllers;

public class TourController
{
    private readonly ITourService _service;

    public TourController(ITourService service)
    {
        _service = service;
    }

    private TourDto SelectTour()
    {
        return NumberInput.Find(
            "Turun ID-si", _service.GetById);
    }

    public void Execute(TourMenu choice)
    {
        switch (choice)
        {
            case TourMenu.Create:
                int id = _service.Create(ReadFields());

                Console.WriteLine($"Tur yaradıldı. ID: {id}");
                break;

            case TourMenu.All:
                _service.GetAll()
                    .Show(Print, "Tur siyahısı boşdur.");
                break;

            case TourMenu.Find:
                Print(SelectTour());
                break;

            case TourMenu.Update:
                Update();
                break;

            case TourMenu.Delete:
                Delete();
                break;

            case TourMenu.Search:
                _service.SearchTours(TextInput.Keyword())
                    .Show(Print);
                break;

            case TourMenu.Filter:
                Filter();
                break;

            case TourMenu.Available:
                int seats = NumberInput.Find(
                    "Turun ID-si", _service.GetAvailableSeats);

                Console.WriteLine($"Boş yer sayı: {seats}");
                break;

            case TourMenu.Top:
                int count = Ask(
                    "Tur sayı", NumberInput.Positive);

                _service.GetMostBookedTours(count).Show(x =>
                    Console.WriteLine(
                        $"#{x.Id} | {x.TourName} | {x.StartDate:dd.MM.yyyy} | {x.TotalSeats} yer"),
                    "Aktiv rezervasiyası olan tur yoxdur.");
                break;
        }
    }

    public static void Print(TourDto x)
    {
        Console.WriteLine(
            $"#{x.Id} | {x.Name} | {x.Destination} | {x.StartDate:dd.MM.yyyy} | {x.Price:F2} AZN");

        Console.WriteLine(
            $"Tutum: {x.Capacity} | Tutulub: {x.Capacity - x.AvailableSeats} | Boş yer: {x.AvailableSeats}");
    }

    private TourCreateDto ReadFields(TourDto? old = null)
    {
        var dto = new TourCreateDto();

        int occupied = old == null
            ? 0
            : old.Capacity - old.AvailableSeats;

        dto.Name = Ask(
            "Turun adı",
            s => TourValidator.Text(s, "Turun adı", 150),
            old?.Name);

        if (old != null && occupied > 0)
        {
            Console.WriteLine(
                "Aktiv rezervasiya var. Tarix və istiqamət dəyişmir.");

            dto.StartDate = old.StartDate;
            dto.Destination = old.Destination;
        }
        else
        {
            if (old != null &&
                old.StartDate < DateOnly.FromDateTime(DateTime.Today))
            {
                Console.WriteLine(
                    "Turun tarixi keçib. Tarix dəyişmir.");

                dto.StartDate = old.StartDate;
            }
            else
            {
                dto.StartDate = DateInput.Start(old?.StartDate);
            }

            dto.Destination = Ask(
                "İstiqamət",
                s => TourValidator.Text(s, "İstiqamət"),
                old?.Destination);
        }

        dto.Price = PriceInput.Read(old?.Price);

        dto.Capacity = Ask("Tutum (1–500)", s =>
        {
            dto.Capacity = TourValidator.Capacity(
                NumberInput.Positive(s), occupied);

            _service.CheckDuplicate(old?.Id ?? 0, dto);

            return dto.Capacity;

        }, old?.Capacity.ToString());

        return dto;
    }

    private void Update()
    {
        var old = SelectTour();

        Print(old);

        Console.WriteLine(
            "Əvvəlki dəyəri saxlamaq üçün Enter basın.");

        var data = ReadFields(old);

        if (old.Name == data.Name &&
            old.StartDate == data.StartDate &&
            old.Destination == data.Destination &&
            old.Capacity == data.Capacity &&
            old.Price == data.Price)
        {
            Console.WriteLine("Heç bir dəyişiklik edilmədi.");
            return;
        }

        _service.Update(old.Id, new TourUpdateDto
        {
            Name = data.Name,
            StartDate = data.StartDate,
            Destination = data.Destination,
            Price = data.Price,
            Capacity = data.Capacity
        });

        Console.WriteLine("Tur yeniləndi.");
    }

    private void Delete()
    {
        var old = NumberInput.Find("Turun ID-si", id =>
        {
            var selected = _service.GetById(id);

            _service.CheckDelete(id);

            return selected;
        });

        Print(old);

        if (!ConfirmDelete())
        {
            Console.WriteLine("Tur silinmədi.");
            return;
        }

        _service.Delete(old.Id);

        Console.WriteLine("Tur silindi.");
    }

    private void Filter()
    {
        Console.WriteLine(
            "İstəyə bağlı meyarları Enter ilə keçin.");

        var filter = new TourFilter();

        filter.Destination = Ask(
            "İstiqamət",
            s => s == ""
                ? null
                : TourValidator.Text(s, "İstiqamət"));

        filter.MinPrice = PriceInput.Filter("Minimum qiymət");

        filter.MaxPrice = PriceInput.Filter(
            "Maksimum qiymət", filter.MinPrice);

        filter.From = DateInput.Filter("İlk tarix");

        filter.To = DateInput.Filter(
            "Son tarix", filter.From);

        filter.Order = (SortOrder)Choice(
            "Qiymət üzrə 1 artan (ASC), 2 azalan (DESC)", 1, 2);

        _service.FilterTours(filter).Show(Print);
    }
}