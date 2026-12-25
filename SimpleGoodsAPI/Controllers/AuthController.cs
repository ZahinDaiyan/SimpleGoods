using Microsoft.AspNetCore.Mvc;
using SimpleGoodsBAL.DTOs.Auth;
using SimpleGoodsBAL.Repository;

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

        private bool IsLoggedIn()
        {
            return HttpContext.Session.GetString("IsLoggedIn") == "true";
        }

        [HttpPost("register")]
        public IActionResult Register(RegisterUserDto dto)
        {
            var created = _authService.Register(dto);
            if (created == null)
                return BadRequest("Could not register user (email may already exist or Customer role is missing).");

            return Ok(created);
        }

        [HttpPost("login")]
        public IActionResult Login(LoginDto dto)
        {
            var user = _authService.Login(dto);
            if (user == null)
                return Unauthorized("Invalid email or password.");

            HttpContext.Session.SetString("IsLoggedIn", "true");
            HttpContext.Session.SetInt32("UserId", user.UserId);
            HttpContext.Session.SetString("UserRoles", string.Join(",", user.Roles));

            return Ok(user);
        }

        [HttpPost("logout")]
        public IActionResult Logout()
        {
            if (!IsLoggedIn())
                return Ok("Already logged out.");

            HttpContext.Session.Clear();
            return Ok("Logged out");
        }
    }
}
