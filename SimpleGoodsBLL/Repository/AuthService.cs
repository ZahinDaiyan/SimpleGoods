using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SimpleGoodsBLL.DTOs.Auth;
using SimpleGoodsDAL.Data;
using SimpleGoodsDAL.Models;

namespace SimpleGoodsBLL.Repository
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _dbContext;
        private readonly PasswordHasher<User> _passwordHasher;
        private readonly IMapper _mapper;

        public AuthService(AppDbContext context, PasswordHasher<User> passwordHasher, IMapper mapper)
        {
            _dbContext = context;
            _passwordHasher = passwordHasher;
            _mapper = mapper;
        }

        public UserResponseDto? Register(RegisterUserDto dto)
        {
            var data = _dbContext.Users.FirstOrDefault(x => x.EmailAddress == dto.EmailAddress);
            if (data != null)
                return null;

            var role = _dbContext.Roles.FirstOrDefault(x => x.RoleName == "Customer");
            if (role == null)
                return null;

            var user = _mapper.Map<User>(dto);
            user.Password = _passwordHasher.HashPassword(user, dto.Password);

            _dbContext.Users.Add(user);
            _dbContext.SaveChanges();

            var userRole = new UserRole
            {
                UserId = user.UserId,
                RoleId = role.RoleId
            };

            _dbContext.Add(userRole);
            _dbContext.SaveChanges();

            var response = _mapper.Map<UserResponseDto>(user);
            response.Roles = new List<string> { role.RoleName };
            return response;
        }

        public UserResponseDto? Login(LoginDto dto)
        {
            var user = _dbContext.Users
                .Include(x => x.UserRoles)
                    .ThenInclude(x => x.Role)
                .FirstOrDefault(x => x.EmailAddress == dto.EmailAddress);

            if (user == null)
                return null;

            var check = _passwordHasher.VerifyHashedPassword(user, user.Password, dto.Password);
            if (check == PasswordVerificationResult.Failed)
                return null;

            user.Token = Guid.NewGuid().ToString();
            _dbContext.SaveChanges();

            var response = _mapper.Map<UserResponseDto>(user);
            response.Token = user.Token;
            return response;
        }

        public UserResponseDto? GetUserByToken(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
                return null;

            var user = _dbContext.Users
                .Include(x => x.UserRoles)
                    .ThenInclude(x => x.Role)
                .FirstOrDefault(x => x.Token == token);

            if (user == null)
                return null;

            return _mapper.Map<UserResponseDto>(user);
        }

        public bool Logout(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
                return false;

            var user = _dbContext.Users.FirstOrDefault(x => x.Token == token);
            if (user == null)
                return false;

            user.Token = null;
            _dbContext.SaveChanges();
            return true;
        }
    }
}