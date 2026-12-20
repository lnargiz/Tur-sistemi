using Service.Helpers.Exceptions;
using Service.Helpers.Constants;
using Service.Helpers.Validators;
using Repository.UnitOfWork;
using Domain.Models;
using Service.DTOs.User;
using Service.Services.IServices;

namespace Service.Services;

public class AuthService : IAuthService
{
    private readonly IUnitOfWork _work;

    public AuthService(IUnitOfWork work)
    {
        _work = work;
    }

    public string AvailableEmail(string email)
    {
        email = UserValidator.CheckEmail(email);

        if (_work.Users.FindByEmail(email) != null)
            throw new AlreadyExistException(Messages.DuplicateEmail);

        return email;
    }

    public void Register(RegisterDto dto)
    {
        string name = UserValidator.CheckName(dto.FullName);

        UserValidator.Password(dto.Password);

        UserValidator.Confirm(dto.Password, dto.ConfirmPassword);

        string email = AvailableEmail(dto.Email);

        _work.Users.Create(new User
        {
            FullName = name,
            Email = email,
            Password = dto.Password
        });

        _work.SaveChanges();
    }

    public UserDto Login(LoginDto dto)
    {
        var user = _work.Users.FindByEmail(
            dto.Email.Trim().ToLowerInvariant());

        if (user == null ||
            !string.Equals(user.Password, dto.Password,
                StringComparison.Ordinal))
            throw new ValidationException(Messages.LoginError);

        return new UserDto
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email
        };
    }
}