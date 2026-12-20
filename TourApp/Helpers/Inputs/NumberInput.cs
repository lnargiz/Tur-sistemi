using System.Globalization;
using Service.Helpers.Constants;
using Service.Helpers.Exceptions;
using Service.Helpers.Validators;

namespace TourApp.Helpers.Inputs;

public static class NumberInput
{
    public static int Positive(string input)
    {
        if (input.Length == 0 ||
            input[0] == '0' ||
            input.Any(c => c < '0' || c > '9') ||
            !int.TryParse(input, NumberStyles.None,
                CultureInfo.InvariantCulture, out int value))
        {
            throw new ValidationException(
                Messages.Number + " Əvvələ sıfır əlavə etməyin.");
        }

        return value;
    }

    public static T Find<T>(
        string label,
        Func<int, T> lookup)
    {
        return InputHelper.Ask(
            label, value => lookup(Positive(value)));
    }

    public static int Seats(int available, int? old = null)
    {
        return InputHelper.Ask(
            $"Yer sayı (maksimum {available})",
            value => BookingValidator.Seats(
                Positive(value), available),
            old?.ToString());
    }
}