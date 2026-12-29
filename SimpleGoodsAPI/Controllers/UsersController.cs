using Microsoft.AspNetCore.Mvc;
using SimpleGoodsAPI.Attributes;
using SimpleGoodsBLL.DTOs.Auth;
using SimpleGoodsBLL.DTOs.Users;
using SimpleGoodsBLL.Repository;

namespace SimpleGoodsAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        private UserResponseDto? CurrentUser =>
            HttpContext.Items["CurrentUser"] as UserResponseDto;

        private bool IsAdmin =>
            CurrentUser?.Roles.Any(r =>
                string.Equals(r, "Admin", StringComparison.OrdinalIgnoreCase)) == true;

        [HttpGet]
        [Role("Admin")]
        public IActionResult GetAllUsers()
        {
            return Ok(_userService.GetAllUsers());
        }

        [HttpGet("{id}")]
        [Role]
        public IActionResult GetUserById(int id)
        {
            if (!IsAdmin && CurrentUser?.UserId != id)
                return Forbid();

            var user = _userService.GetUserById(id);
            if (user == null)
                return NotFound("User not found.");

            return Ok(user);
        }

        [HttpPut("{id}/profile")]
        [Role]
        public IActionResult UpdateProfile(int id, EditUserDto dto)
        {
            if (CurrentUser?.UserId != id)
                return Forbid();

            var updated = _userService.UpdateProfile(id, dto);
            if (!updated)
                return BadRequest("Could not update profile (user not found or email already exists).");

            return Ok("Profile updated.");
        }

        [HttpPut("{id}/password")]
        [Role]
        public IActionResult ChangePassword(int id, ChangePasswordDto dto)
        {
            if (CurrentUser?.UserId != id)
                return Forbid();

            var changed = _userService.ChangePassword(id, dto);
            if (!changed)
                return BadRequest("Could not change password (invalid current password).");

            return Ok("Password changed.");
        }
    }
}