using Service.Helpers.Exceptions;
using Service.Helpers.Constants;
using System.Text.RegularExpressions;

namespace Service.Helpers.Validators;

public static class TourValidator
{
    public static string Clean(string value)
    {
        return Regex.Replace(value.Trim(), @"\s+", " ").Normalize();
    }

    public static string Text(string value, string field, int limit = 100)
    {
        value = Clean(value);

        if (value.Length == 0)
            throw new ValidationException(field + " boş ola bilməz.");

        if (value.Length > limit)
            throw new ValidationException($"{field} ən çox {limit} simvol ola bilər.");

        if (value.Count(char.IsLetter) < 2)
            throw new ValidationException(field + " ən azı 2 hərfdən ibarət olmalıdır.");

        return value;
    }

    public static string Keyword(string value)
    {
        value = Clean(value);

        if (value.Length == 0 || value.Length > 100)
            throw new ValidationException("1–100 simvolluq axtarış sözü yazın.");

        return value;
    }

    public static DateOnly Date(DateOnly value, bool filter = false)
    {
        if (value.Year < 2000 || value.Year > 2100)
            throw new ValidationException("İl 2000–2100 aralığında olmalıdır.");

        if (!filter && value < DateOnly.FromDateTime(DateTime.Today))
            throw new ValidationException(Messages.Past);

        return value;
    }

    public static decimal Price(decimal value, bool filter = false)
    {
        decimal minimum = filter ? 0m : 0.10m;

        if (value < minimum || value > 999999.99m ||
            decimal.Round(value, 2) != value)
            throw new ValidationException(
                $"Qiymət {minimum:F2}–999999.99 aralığında olmalıdır.");

        return value;
    }

    public static int Capacity(int value, int occupied)
    {
        if (value < 1 || value > 500)
            throw new ValidationException("Tutum 1–500 aralığında olmalıdır.");

        if (value < occupied)
            throw new InsufficientSeatsException(
                $"Artıq {occupied} yer tutulub. Tutum bundan az ola bilməz.");

        return value;
    }
}