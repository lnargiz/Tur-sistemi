using System.Globalization;
using Service.Helpers.Constants;
using Service.Helpers.Exceptions;
using Service.Helpers.Validators;

namespace TourApp.Helpers.Inputs;

public static class DateInput
{
    private static DateOnly Parse(string input, bool filter)
    {
        if (!DateOnly.TryParseExact(
            input,
            "dd.MM.yyyy",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out DateOnly date))
        {
            throw new ValidationException(
                "Mövcud tarixi gg.aa.iiii formatında yazın. Məsələn, 25.12.2030.");
        }

        return TourValidator.Date(date, filter);
    }

    public static DateOnly Start(DateOnly? old = null)
    {
        if (old < DateOnly.FromDateTime(DateTime.Today))
        {
            Console.WriteLine(
                "Köhnə tarix keçib. Bugünkü və ya gələcək tarixi yazın.");
        }

        return InputHelper.Ask(
            "Başlama tarixi (gg.aa.iiii)",
            s => Parse(s, false),
            old?.ToString("dd.MM.yyyy"));
    }

    public static DateOnly? Filter(
        string label,
        DateOnly? from = null)
    {
        return InputHelper.Ask<DateOnly?>(
            label + " (gg.aa.iiii)", s =>
        {
            if (s == "")
                return null;

            DateOnly date = Parse(s, true);

            if (date < from)
                throw new ValidationException(Messages.Range);

            return date;
        });
    }
}