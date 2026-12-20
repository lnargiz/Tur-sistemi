using Service.DTOs.User;

namespace Service.Services.IServices;

public interface IAuthService
{
    string AvailableEmail(string email);
    void Register(RegisterDto dto);
    UserDto Login(LoginDto dto);
}