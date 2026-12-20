using Service.DTOs.User;
using Service.Helpers.Validators;
using Service.Services.IServices;
using TourApp.Helpers.Inputs;
using static TourApp.Helpers.Inputs.InputHelper;

namespace TourApp.Controllers;

public class AuthController
{
    private readonly IAuthService _service;

    public AuthController(IAuthService service)
    {
        _service = service;
    }

    public void Register()
    {
        var dto = new RegisterDto();

        dto.FullName = Ask(
            "Ad və soyad",
            UserValidator.CheckName);

        dto.Email = Ask(
            "E-poçt",
            _service.AvailableEmail);

        dto.Password = Ask(
            "Şifrə",
            UserValidator.Password);

        dto.ConfirmPassword = Ask(
            "Şifrə təsdiqi",
            s => UserValidator.Confirm(dto.Password, s));

        _service.Register(dto);

        Console.WriteLine("Hesab yaradıldı. İndi daxil olun.");
    }

    public UserDto Login()
    {
        string email = ReadEmail();

        bool repeatEmail = false;

        return Ask("Şifrə", password =>
        {
            TextInput.Required(password, "Şifrə");

            repeatEmail = true;

            return _service.Login(new LoginDto
            {
                Email = email,
                Password = password
            });

        }, beforeRetry: () =>
        {
            if (repeatEmail)
                email = ReadEmail();

            repeatEmail = false;
        });
    }

    private static string ReadEmail()
    {
        return Ask("E-poçt",
            s => TextInput.Required(s.Trim(), "E-poçt"));
    }
}