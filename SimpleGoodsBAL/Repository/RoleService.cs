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
            var data = _dbContext.Roles
                .Select(x => new RoleDto
                {
                    RoleId = x.RoleId,
                    RoleName = x.RoleName
                })
                .ToList();

            if (data == null)
                return null;

            return data;
        }

        public RoleDto? GetRoleById(int id)
        {
            var role = _dbContext.Roles.FirstOrDefault(x => x.RoleId == id);
            if (role == null)
                return null;

            return new RoleDto
            {
                RoleId = role.RoleId,
                RoleName = role.RoleName
            };
        }

        public RoleDto? CreateRole(CreateRoleDto dto)
        {
            var existing = _dbContext.Roles.FirstOrDefault(x => x.RoleName == dto.RoleName);
            if (existing != null)
                return null;

            var role = new Role
            {
                RoleName = dto.RoleName
            };

            _dbContext.Add(role);
            _dbContext.SaveChanges();

            return new RoleDto
            {
                RoleId = role.RoleId,
                RoleName = role.RoleName
            };
        }

        public bool UpdateRole(int id, CreateRoleDto dto)
        {
            var role = _dbContext.Roles.FirstOrDefault(x => x.RoleId == id);
            if (role == null)
                return false;

            var nameTaken = _dbContext.Roles.Any(x => x.RoleId != id && x.RoleName == dto.RoleName);
            if (nameTaken)
                return false;

            role.RoleName = dto.RoleName;
            _dbContext.SaveChanges();
            return true;
        }

        public bool DeleteRole(int id)
        {
            var role = _dbContext.Roles.FirstOrDefault(x => x.RoleId == id);
            if (role == null)
                return false;

            var inUse = _dbContext.UserRoles.Any(x => x.RoleId == id);
            if (inUse)
                return false;

            _dbContext.Roles.Remove(role);
            _dbContext.SaveChanges();
            return true;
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

            var userRole = new UserRole
            {
                UserId = dto.UserId,
                RoleId = dto.RoleId
            };

            _dbContext.Add(userRole);
            _dbContext.SaveChanges();
            return true;
        }

        public bool RemoveRoleFromUser(AssignRoleDto dto)
        {
            var link = _dbContext.UserRoles
                .FirstOrDefault(x => x.UserId == dto.UserId && x.RoleId == dto.RoleId);
            if (link == null)
                return false;

            _dbContext.Remove(link);
            _dbContext.SaveChanges();
            return true;
        }
    }
}
