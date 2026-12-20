using Service.Helpers.Exceptions;
using Service.Helpers.Constants;
using System.Text.RegularExpressions;

namespace Service.Helpers.Validators;

public static class UserValidator
{
    public static string CheckName(string name)
    {
        name = TourValidator.Clean(name);

        if (string.IsNullOrWhiteSpace(name))
            throw new ValidationException("Ad və soyad boş ola bilməz.");

        if (name.Length > 100 ||
            !Regex.IsMatch(name, @"\A\p{L}+([-’']\p{L}+)*( +\p{L}+([-’']\p{L}+)*)+\z"))
            throw new ValidationException(
                "Ad və soyadı hərflərlə yazın (ən çox 100 simvol).");

        return name;
    }

    public static string CheckEmail(string email)
    {
        email = email.Trim().ToLowerInvariant();

        if (string.IsNullOrWhiteSpace(email))
            throw new ValidationException("E-poçt boş ola bilməz.");

        if (email.Length > 100 || email.Contains("..") ||
            !Regex.IsMatch(email, @"\A(?!\.)[a-zA-Z0-9._%+\-]{1,64}(?<!\.)@([a-zA-Z0-9]([a-zA-Z0-9-]{0,61}[a-zA-Z0-9])?\.)+[a-zA-Z]{2,63}\z"))
            throw new ValidationException(
                "E-poçt formatı yanlışdır. Məsələn, ad@example.com");

        return email;
    }

    public static string Password(string password)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(password))
            errors.Add("Şifrə boş ola bilməz.");

        if (password.Length < 8 || password.Length > 64)
            errors.Add("8–64 simvol yazın.");

        if (!password.Any(char.IsUpper))
            errors.Add("Böyük hərf əlavə edin.");

        if (!password.Any(char.IsLower))
            errors.Add("Kiçik hərf əlavə edin.");

        if (!password.Any(char.IsDigit))
            errors.Add("Rəqəm əlavə edin.");

        if (!password.Any(c => !char.IsLetterOrDigit(c) &&
            !char.IsWhiteSpace(c) && !char.IsControl(c)))
            errors.Add("Xüsusi simvol əlavə edin.");

        if (password.Any(c => char.IsWhiteSpace(c) ||
            char.IsControl(c)))
            errors.Add("Boşluq və idarəetmə simvolu işlətməyin.");

        if (errors.Count > 0)
            throw new ValidationException(
                string.Join(Environment.NewLine, errors));

        return password;
    }

    public static string Confirm(string password, string confirm)
    {
        if (string.IsNullOrWhiteSpace(confirm))
            throw new ValidationException(
                "Şifrə təsdiqi boş ola bilməz.");

        if (password != confirm)
            throw new ValidationException(
                "Şifrələr uyğun gəlmir.");

        return confirm;
    }
}