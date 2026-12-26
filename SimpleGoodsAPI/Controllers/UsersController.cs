using Microsoft.AspNetCore.Mvc;
using SimpleGoodsBAL.DTOs.Users;
using SimpleGoodsBAL.Repository;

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

        private bool IsLoggedIn()
        {
            return HttpContext.Session.GetString("IsLoggedIn") == "true";
        }

        private int? GetCurrentUserId()
        {
            return HttpContext.Session.GetInt32("UserId");
        }

        private bool IsAdmin()
        {
            var roles = HttpContext.Session.GetString("UserRoles") ?? string.Empty;
            return roles.Split(',', StringSplitOptions.RemoveEmptyEntries).Contains("Admin");
        }

        [HttpGet]
        public IActionResult GetAllUsers()
        {
            if (!IsLoggedIn())
                return Unauthorized("Please log in first.");

            if (!IsAdmin())
                return Forbid();

            return Ok(_userService.GetAllUsers());
        }

        [HttpGet("{id}")]
        public IActionResult GetUserById(int id)
        {
            if (!IsLoggedIn())
                return Unauthorized("Please log in first.");

            if (!IsAdmin() && GetCurrentUserId() != id)
                return Forbid();

            var user = _userService.GetUserById(id);
            if (user == null)
                return NotFound("User not found.");

            return Ok(user);
        }

        [HttpPut("{id}/profile")]
        public IActionResult UpdateProfile(int id, EditUserDto dto)
        {
            if (!IsLoggedIn())
                return Unauthorized("Please log in first.");

            if (GetCurrentUserId() != id)
                return Forbid();

            var updated = _userService.UpdateProfile(id, dto);
            if (!updated)
                return BadRequest("Could not update profile (user not found or email already exists).");

            return Ok("Profile updated.");
        }

        [HttpPut("{id}/password")]
        public IActionResult ChangePassword(int id, ChangePasswordDto dto)
        {
            if (!IsLoggedIn())
                return Unauthorized("Please log in first.");

            if (GetCurrentUserId() != id)
                return Forbid();

            var changed = _userService.ChangePassword(id, dto);
            if (!changed)
                return BadRequest("Could not change password (invalid current password).");

            return Ok("Password changed.");
        }
    }
}