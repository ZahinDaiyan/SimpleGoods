using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SimpleGoodsBAL.DTOs.Auth;
using SimpleGoodsBAL.DTOs.Users;
using SimpleGoodsDAL.Data;
using SimpleGoodsDAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleGoodsBAL.Repository
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _dbContext;
        private readonly PasswordHasher<User> _passwordHasher = new PasswordHasher<User>();

        public UserService(AppDbContext context)
        {
            _dbContext = context;
        }

        public List<UserResponseDto> GetAllUsers()
        {
            return _dbContext.Users
                .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.Role)
                .Select(u => new UserResponseDto
                {
                    UserId = u.UserId,
                    UserName = u.UserName,
                    EmailAddress = u.EmailAddress,
                    Roles = u.UserRoles.Select(ur => ur.Role.RoleName).ToList()
                })
                .ToList();
        }

        public UserResponseDto? GetUserById(int id)
        {
            var user = _dbContext.Users
                .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.Role)
                .FirstOrDefault(u => u.UserId == id);

            if (user == null)
                return null;

            return new UserResponseDto
            {
                UserId = user.UserId,
                UserName = user.UserName,
                EmailAddress = user.EmailAddress,
                Roles = user.UserRoles.Select(ur => ur.Role.RoleName).ToList()
            };
        }

        public bool UpdateProfile(int userId, EditUserDto dto)
        {
            var user = _dbContext.Users.FirstOrDefault(u => u.UserId == userId);
            if (user == null)
                return false;

            var emailTaken = _dbContext.Users
                .Any(u => u.UserId != userId && u.EmailAddress == dto.EmailAddress);
            if (emailTaken)
                return false;

            user.UserName = dto.UserName;
            user.EmailAddress = dto.EmailAddress;
            _dbContext.SaveChanges();
            return true;
        }

        public bool ChangePassword(int userId, ChangePasswordDto dto)
        {
            var user = _dbContext.Users.FirstOrDefault(u => u.UserId == userId);
            if (user == null)
                return false;

            var check = _passwordHasher.VerifyHashedPassword(user, user.Password, dto.CurrentPassword);
            if (check == PasswordVerificationResult.Failed)
                return false;

            user.Password = _passwordHasher.HashPassword(user, dto.NewPassword);
            _dbContext.SaveChanges();
            return true;
        }
        
    }
}
