using SimpleGoodsBAL.DTOs.Roles;

namespace SimpleGoodsBAL.Repository
{
    public interface IRoleService
    {
        List<RoleDto> GetAllRoles();
        RoleDto? GetRoleById(int id);
        RoleDto? CreateRole(CreateRoleDto dto);
        bool UpdateRole(int id, CreateRoleDto dto);
        bool DeleteRole(int id);
        bool AssignRoleToUser(AssignRoleDto dto);
        bool RemoveRoleFromUser(AssignRoleDto dto);
    }
}
