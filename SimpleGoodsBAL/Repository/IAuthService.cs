using SimpleGoodsBAL.DTOs.Auth;

namespace SimpleGoodsBAL.Repository
{
    public interface IAuthService
    {
        UserResponseDto? Register(RegisterUserDto dto);
        UserResponseDto? Login(LoginDto dto);
    }
}
