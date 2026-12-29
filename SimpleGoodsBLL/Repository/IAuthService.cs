using SimpleGoodsBLL.DTOs.Auth;

namespace SimpleGoodsBLL.Repository
{
    public interface IAuthService
    {
        UserResponseDto? Register(RegisterUserDto dto);
        UserResponseDto? Login(LoginDto dto);
        UserResponseDto? GetUserByToken(string token);
        bool Logout(string token);
    }
}