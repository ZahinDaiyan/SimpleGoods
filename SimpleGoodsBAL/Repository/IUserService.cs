using SimpleGoodsBAL.DTOs.Auth;
using SimpleGoodsBAL.DTOs.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleGoodsBAL.Repository
{
    public interface IUserService
    {
        List<UserResponseDto> GetAllUsers();
        UserResponseDto? GetUserById(int id);
        bool UpdateProfile(int userId, EditUserDto dto);
        bool ChangePassword(int userId, ChangePasswordDto dto);
    }
}
