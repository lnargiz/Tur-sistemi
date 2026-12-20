using System.Globalization;
using System.Text.RegularExpressions;
using Service.Helpers.Exceptions;
using Service.Helpers.Validators;

namespace TourApp.Helpers.Inputs;

public static class PriceInput
{
    private static decimal Parse(string input, bool filter)
    {
        if (!Regex.IsMatch(input,
            @"\A(0|[1-9][0-9]{0,5})([.,][0-9]{1,2})?\z") ||
            !decimal.TryParse(
                input.Replace(',', '.'),
                NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture,
                out decimal value))
        {
            throw new ValidationException(
                "Qiymət formatı yanlışdır. Məsələn, 65.50 və ya 65,50 yazın.");
        }

        return TourValidator.Price(value, filter);
    }

    public static decimal Read(decimal? old = null)
    {
        return InputHelper.Ask(
            "Adambaşına qiymət (AZN)",
            s => Parse(s, false),
            old?.ToString("F2"));
    }

    public static decimal? Filter(
        string label,
        decimal? minimum = null)
    {
        return InputHelper.Ask<decimal?>(label, s =>
        {
            if (s == "")
                return null;

            decimal value = Parse(s, true);

            if (value < minimum)
                throw new ValidationException(
                    "Maksimum qiymət minimumdan az ola bilməz.");

            return value;
        });
    }
}