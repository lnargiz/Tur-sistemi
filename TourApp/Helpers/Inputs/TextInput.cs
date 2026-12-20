using Domain.Enums;
using Service.Helpers.Exceptions;
using Service.Helpers.Validators;

namespace TourApp.Helpers.Inputs;

public static class TextInput
{
    public static string Keyword()
    {
        return InputHelper.Ask(
            "Axtarış sözü", TourValidator.Keyword);
    }

    public static string Required(string value, string field)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ValidationException(
                field + " boş ola bilməz.");

        return value;
    }

    public static BookingStatus? Status()
    {
        return InputHelper.Ask<BookingStatus?>(
            "Status (1 Active, 2 Cancelled)", s =>
        {
            string status = s.Trim().ToLowerInvariant();

            if (status == "")
                return null;

            if (status == "1" || status == "active")
                return BookingStatus.Active;

            if (status == "2" || status == "cancelled")
                return BookingStatus.Cancelled;

            throw new ValidationException(
                "Active, Cancelled, 1 və ya 2 yazın.");
        });
    }
}