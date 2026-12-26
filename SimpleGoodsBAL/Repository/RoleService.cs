using SimpleGoodsBAL.DTOs.Roles;
using SimpleGoodsDAL.Data;
using SimpleGoodsDAL.Models;

namespace SimpleGoodsBAL.Repository
{
    public class RoleService : IRoleService
    {
        private readonly AppDbContext _dbContext;

        public RoleService(AppDbContext context)
        {
            _dbContext = context;
        }

        public List<RoleDto> GetAllRoles()
        {
            return _dbContext.Roles
                .Select(x => new RoleDto
                {
                    RoleId = x.RoleId,
                    RoleName = x.RoleName
                })
                .ToList();
        }

        public bool AssignRoleToUser(AssignRoleDto dto)
        {
            var user = _dbContext.Users.FirstOrDefault(x => x.UserId == dto.UserId);
            var role = _dbContext.Roles.FirstOrDefault(x => x.RoleId == dto.RoleId);
            if (user == null || role == null)
                return false;

            var existingLink = _dbContext.UserRoles
                .FirstOrDefault(x => x.UserId == dto.UserId && x.RoleId == dto.RoleId);
            if (existingLink != null)
                return true;

            _dbContext.UserRoles.Add(new UserRole
            {
                UserId = dto.UserId,
                RoleId = dto.RoleId
            });
            _dbContext.SaveChanges();
            return true;
        }

        public bool RemoveRoleFromUser(AssignRoleDto dto)
        {
            var link = _dbContext.UserRoles
                .FirstOrDefault(x => x.UserId == dto.UserId && x.RoleId == dto.RoleId);
            if (link == null)
                return false;

            _dbContext.UserRoles.Remove(link);
            _dbContext.SaveChanges();
            return true;
        }
    }
}
