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

            var data = _roleService.GetAllRoles();
            if (data == null)
                return NotFound("Roles not found");

            return Ok(data);
        }

        [HttpGet("{id}")]
        public IActionResult GetRole(int id)
        {
            if (!IsLoggedIn())
                return Unauthorized("Please log in first.");

            var data = _roleService.GetRoleById(id);
            if (data == null)
                return NotFound("Role not found");

            return Ok(data);
        }

        [HttpPost]
        public IActionResult CreateRole(CreateRoleDto dto)
        {
            if (!IsLoggedIn())
                return Unauthorized("Please log in first.");

            if (!IsAdmin())
                return Forbid();

            var created = _roleService.CreateRole(dto);
            if (created == null)
                return BadRequest("Role already exists.");

            return Ok(created);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateRole(int id, CreateRoleDto dto)
        {
            if (!IsLoggedIn())
                return Unauthorized("Please log in first.");

            if (!IsAdmin())
                return Forbid();

            var updated = _roleService.UpdateRole(id, dto);
            if (!updated)
                return NotFound("Role not found");

            return Ok("Role Updated");
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteRole(int id)
        {
            if (!IsLoggedIn())
                return Unauthorized("Please log in first.");

            if (!IsAdmin())
                return Forbid();

            var deleted = _roleService.DeleteRole(id);
            if (!deleted)
                return NotFound("Role not found");

            return Ok("Role Deleted");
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
