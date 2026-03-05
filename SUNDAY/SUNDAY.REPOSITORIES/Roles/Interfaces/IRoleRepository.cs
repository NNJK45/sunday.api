using SUNDAY.DAL.Models.Roles;

namespace SUNDAY.REPOSITORIES.Roles.Interfaces
{
    public interface IRoleRepository
    {
        Task<bool> Create(RoleDocument role);
        Task<string?> GetUserRole(string userId);
        Task<RoleDocument?> GetRoleByCode(string code);
        Task<RoleDocument?> GetRoleByUser(string userId);
        Task UpdateUserRole(string userId);
    }
}
