using Microsoft.AspNetCore.Mvc;
using SimpleGoodsBAL.DTOs.Roles;
using SimpleGoodsBAL.Repository;

namespace SimpleGoodsAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolesController : ControllerBase
    {
        private readonly IRoleService _roleService;

        public RolesController(IRoleService roleService)
        {
            _roleService = roleService;
        }

        private bool IsLoggedIn()
        {
            return HttpContext.Session.GetString("IsLoggedIn") == "true";
        }

        private bool IsAdmin()
        {
            var roles = HttpContext.Session.GetString("UserRoles") ?? string.Empty;
            return roles.Split(',', StringSplitOptions.RemoveEmptyEntries).Contains("Admin");
        }

        [HttpGet]
        public IActionResult GetRoles()
        {
            if (!IsLoggedIn())
                return Unauthorized("Please log in first.");

            return Ok(_roleService.GetAllRoles());
        }

        [HttpPost("assign")]
        public IActionResult AssignRole(AssignRoleDto dto)
        {
            if (!IsLoggedIn())
                return Unauthorized("Please log in first.");

            if (!IsAdmin())
                return Forbid();

            var assigned = _roleService.AssignRoleToUser(dto);
            if (!assigned)
                return BadRequest("Invalid user or role.");

            return Ok("Role Assigned");
        }

        [HttpPost("remove")]
        public IActionResult RemoveRole(AssignRoleDto dto)
        {
            if (!IsLoggedIn())
                return Unauthorized("Please log in first.");

            if (!IsAdmin())
                return Forbid();

            var removed = _roleService.RemoveRoleFromUser(dto);
            if (!removed)
                return NotFound("User role assignment not found.");

            return Ok("Role Removed");
        }
    }
}
