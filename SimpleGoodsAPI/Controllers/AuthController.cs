using Microsoft.AspNetCore.Mvc;
using SimpleGoodsBLL.DTOs.Auth;
using SimpleGoodsBLL.Repository;

namespace SimpleGoodsAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public IActionResult Register(RegisterUserDto dto)
        {
            var created = _authService.Register(dto);
            if (created == null)
                return BadRequest("Could not register user (Email already exist).");

            return Ok(created);
        }

        [HttpPost("login")]
        public IActionResult Login(LoginDto dto)
        {
            var user = _authService.Login(dto);
            if (user == null)
                return Unauthorized("Invalid email or password.");

            return Ok(user);
        }

        [HttpPost("logout")]
        public IActionResult Logout()
        {
            var authHeader = Request.Headers.Authorization.FirstOrDefault();
            string? token = null;

            if (!string.IsNullOrWhiteSpace(authHeader) &&
                authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            {
                token = authHeader["Bearer ".Length..].Trim();
            }
            else if (Request.Cookies.TryGetValue("AuthToken", out var cookieToken))
            {
                token = cookieToken;
            }

            if (string.IsNullOrWhiteSpace(token))
                return Ok("Already logged out.");

            _authService.Logout(token);
            return Ok("Logged out");
        }
    }
}