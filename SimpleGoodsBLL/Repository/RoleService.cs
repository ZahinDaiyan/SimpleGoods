using AutoMapper;
using SimpleGoodsBLL.DTOs.Roles;
using SimpleGoodsDAL.Data;
using SimpleGoodsDAL.Models;

namespace SimpleGoodsBLL.Repository
{
    public class RoleService : IRoleService
    {
        private readonly AppDbContext _dbContext;
        private readonly IMapper _mapper;

        public RoleService(AppDbContext context, IMapper mapper)
        {
            _dbContext = context;
            _mapper = mapper;
        }

        public List<RoleDto> GetAllRoles()
        {
            var roles = _dbContext.Roles.ToList();
            return _mapper.Map<List<RoleDto>>(roles);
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

            var userRole = _mapper.Map<UserRole>(dto);
            _dbContext.UserRoles.Add(userRole);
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