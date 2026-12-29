using Microsoft.AspNetCore.Mvc;
using SimpleGoodsAPI.Attributes;
using SimpleGoodsBLL.DTOs.Roles;
using SimpleGoodsBLL.Repository;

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

        [HttpGet]
        [Role]
        public IActionResult GetRoles()
        {
            return Ok(_roleService.GetAllRoles());
        }

        [HttpPost("assign")]
        [Role("Admin")]
        public IActionResult AssignRole(AssignRoleDto dto)
        {
            var assigned = _roleService.AssignRoleToUser(dto);
            if (!assigned)
                return BadRequest("Invalid user or role.");

            return Ok("Role Assigned");
        }

        [HttpPost("remove")]
        [Role("Admin")]
        public IActionResult RemoveRole(AssignRoleDto dto)
        {
            var removed = _roleService.RemoveRoleFromUser(dto);
            if (!removed)
                return NotFound("User role assignment not found.");

            return Ok("Role Removed");
        }
    }
}