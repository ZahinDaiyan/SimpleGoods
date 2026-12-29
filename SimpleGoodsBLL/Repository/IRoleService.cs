using SimpleGoodsBAL.DTOs.Roles;

namespace SimpleGoodsBAL.Repository
{
    public interface IRoleService
    {
        List<RoleDto> GetAllRoles();
        bool AssignRoleToUser(AssignRoleDto dto);
        bool RemoveRoleFromUser(AssignRoleDto dto);
    }
}