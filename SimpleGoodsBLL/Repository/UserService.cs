using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SimpleGoodsBLL.DTOs.Auth;
using SimpleGoodsBLL.DTOs.Users;
using SimpleGoodsDAL.Data;
using SimpleGoodsDAL.Models;

namespace SimpleGoodsBLL.Repository
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _dbContext;
        private readonly IMapper _mapper;
        private readonly PasswordHasher<User> _passwordHasher;

        public UserService(AppDbContext context, IMapper mapper, PasswordHasher<User> passwordHasher)
        {
            _dbContext = context;
            _mapper = mapper;
            _passwordHasher = passwordHasher;
        }

        public List<UserResponseDto> GetAllUsers()
        {
            var users = _dbContext.Users
                .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.Role)
                .ToList();

            return _mapper.Map<List<UserResponseDto>>(users);
        }

        public UserResponseDto? GetUserById(int id)
        {
            var user = _dbContext.Users
                .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.Role)
                .FirstOrDefault(u => u.UserId == id);

            return user == null ? null : _mapper.Map<UserResponseDto>(user);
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

            _mapper.Map(dto, user);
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
