using Service.Helpers.Exceptions;
using System.Text.RegularExpressions;

namespace Service.Helpers.Validators;

public static class BookingValidator
{
    public static string Name(string name)
    {
        name = TourValidator.Text(name, "Müştərinin adı");

        if (!Regex.IsMatch(name, @"\A\p{L}+([ ’'-]\p{L}+)*\z"))
            throw new ValidationException(
                "Müştərinin adında yalnız hərf, boşluq, defis və apostrof ola bilər.");

        return name;
    }

    public static int Seats(int seats, int available)
    {
        if (seats < 1)
            throw new ValidationException(
                "Yer sayı müsbət tam ədəd olmalıdır.");

        if (seats > available)
            throw new InsufficientSeatsException(
                $"Kifayət qədər yer yoxdur. Bu rezervasiya üçün boş yer sayı {available}.");

        return seats;
    }

    public static void CheckDate(DateOnly start)
    {
        if (start < DateOnly.FromDateTime(DateTime.Today))
            throw new OperationNotAllowedException(
                "Turun tarixi keçib. Rezervasiya yaratmaq və ya yeniləmək olmaz.");
    }
}