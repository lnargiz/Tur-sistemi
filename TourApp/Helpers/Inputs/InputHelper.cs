using Service.Helpers.Exceptions;
using Service.Helpers.Constants;
using TourApp.Helpers.Exceptions;

namespace TourApp.Helpers.Inputs;

public static class InputHelper
{
    public static T Ask<T>(
        string label,
        Func<string, T> validate,
        string? old = null,
        bool menu = false,
        Action? beforeRetry = null)
    {
        for (int left = 2; left >= 0; left--)
        {
            if (left < 2)
                beforeRetry?.Invoke();

            Console.Write(old == null
                ? $"{label}: "
                : $"{label} [{old}]: ");

            string input = Console.ReadLine()
                ?? throw new EndOfStreamException();

            if (!menu && input.Trim().Equals(
                "exit", StringComparison.OrdinalIgnoreCase))
            {
                throw new InputCancelledException(
                    "Əməliyyat ləğv edildi.");
            }

            try
            {
                if (input.Length > 4096)
                    throw new ValidationException(
                        "Daxil etdiyiniz məlumat çox uzundur.");

                if (input.Length > 0 &&
                    string.IsNullOrWhiteSpace(input))
                {
                    throw new ValidationException(
                        label + " yalnız boşluqlardan ibarət ola bilməz.");
                }

                if (input.Length == 0 && old != null)
                    input = old;

                return validate(input);
            }
            catch (AppException ex)
            {
                Console.WriteLine(ex.Message);
                Console.WriteLine($"Qalan cəhd sayı: {left}");
            }
        }

        throw new InputCancelledException(
            menu
                ? "Seçim yenidən açıldı."
                : "Əməliyyat ləğv edildi. Heç nə saxlanmadı.");
    }

    public static int Choice(
        string label,
        int min,
        int max,
        bool menu = false)
    {
        return Ask(label, input =>
        {
            input = input.Trim();

            if (input.Length != 1 ||
                !int.TryParse(input, out int number) ||
                number < min || number > max)
            {
                throw new ValidationException(Messages.Invalid);
            }

            return number;

        }, menu: menu);
    }

    public static bool ConfirmDelete()
    {
        return Ask("Qeyd həmişəlik silinsin? (b/bəli, x/xeyr)", input =>
        {
            string answer = input.Trim().ToLower(
                System.Globalization.CultureInfo.GetCultureInfo("az-Latn-AZ"));

            if (answer == "b" || answer == "bəli")
                return true;

            if (answer == "x" || answer == "xeyr")
                return false;

            throw new ValidationException(
                "b, bəli, x və ya xeyr yazın.");
        });
    }
}