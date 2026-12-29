using SimpleGoodsBLL.DTOs.Roles;

namespace SimpleGoodsBLL.Repository
{
    public interface IRoleService
    {
        List<RoleDto> GetAllRoles();
        bool AssignRoleToUser(AssignRoleDto dto);
        bool RemoveRoleFromUser(AssignRoleDto dto);
    }
}