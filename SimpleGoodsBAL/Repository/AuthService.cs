using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SimpleGoodsBAL.DTOs.Auth;
using SimpleGoodsDAL.Data;
using SimpleGoodsDAL.Models;

namespace SimpleGoodsBAL.Repository
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _dbContext;
        private readonly PasswordHasher<User> _passwordHasher = new PasswordHasher<User>();

        public AuthService(AppDbContext context)
        {
            _dbContext = context;
        }

        public UserResponseDto? Register(RegisterUserDto dto)
        {
            var existingUser = _dbContext.Users.FirstOrDefault(x => x.EmailAddress == dto.EmailAddress);
            if (existingUser != null)
                return null;

            var customerRole = _dbContext.Roles.FirstOrDefault(x => x.RoleName == "Customer");
            if (customerRole == null)
                return null;

            var user = new User
            {
                UserName = dto.UserName,
                EmailAddress = dto.EmailAddress
            };
            user.Password = _passwordHasher.HashPassword(user, dto.Password);

            _dbContext.Add(user);
            _dbContext.SaveChanges();

            var userRole = new UserRole
            {
                UserId = user.UserId,
                RoleId = customerRole.RoleId
            };

            _dbContext.Add(userRole);
            _dbContext.SaveChanges();

            return new UserResponseDto
            {
                UserId = user.UserId,
                UserName = user.UserName,
                EmailAddress = user.EmailAddress,
                Roles = new List<string> { customerRole.RoleName }
            };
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

            var roles = user.UserRoles
                .Where(x => x.Role != null)
                .Select(x => x.Role.RoleName)
                .ToList();

            return new UserResponseDto
            {
                UserId = user.UserId,
                UserName = user.UserName,
                EmailAddress = user.EmailAddress,
                Roles = roles
            };
        }
    }
}
