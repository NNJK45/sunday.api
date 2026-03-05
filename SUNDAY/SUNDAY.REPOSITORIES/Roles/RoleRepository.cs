using Google.Cloud.Firestore;
using Hangfire;
using SUNDAY.DAL.Context;
using SUNDAY.DAL.Models.Roles;
using SUNDAY.REPOSITORIES.Roles.Interfaces;

namespace SUNDAY.REPOSITORIES.Roles
{
    public class RoleRepository : IRoleRepository
    {
        private readonly FireStoreDBContext _context;
        public RoleRepository(FireStoreDBContext context)
        {
            _context = context;
        }

        public async Task<bool> Create(RoleDocument manager)
        {
            return await _context.CreateAsync("Roles", manager) != null;
        }

        public async Task<RoleDocument?> GetRoleByCode(string code)
        {
            List<RoleDocument>? results = await _context.GetByKeywordAsync<RoleDocument>("Roles", "Code", code);
            return results != null && results.Count > 0 ? results.FirstOrDefault() : null;
        }
        public async Task<RoleDocument?> GetRoleByUser(string userId)
        {
            List<RoleDocument>? results = await _context.GetByKeywordAsync<RoleDocument>("Roles", "UserId", userId);
            return results != null && results.Count > 0 ? results.FirstOrDefault() : null;
        }

        public async Task<string?> GetUserRole(string userId)
        {
            List<RoleDocument>? results = await _context.GetByKeywordAsync<RoleDocument>("Roles", "UserId", userId);

            string? existingRole = (results != null && results.Count > 0 &&
                 results.FirstOrDefault() != null &&
                 results.FirstOrDefault()?.UserId?.Length > 0) ? results.FirstOrDefault()?.Role : null;
            if (existingRole != null)
            {
                return existingRole;
            }
            else
            {
                BackgroundJob.Enqueue(() => UpdateUserRole(userId));
                return "Manager";
            }
        }

        public async Task UpdateUserRole(string userId)
        {
            List<RoleDocument>? results = await _context.GetByKeywordAsync<RoleDocument>("Roles", "UserId", userId);
            if (results is not null && results.Count > 0)
            {
                RoleDocument? role = results.FirstOrDefault();
                if (role is not null && role.Role is not null && role.Role.ToLower().Trim().Equals("user"))
                {
                    await _context.UpdateFieldsAsync<RoleDocument>("Roles", role.Id!, new Dictionary<FieldPath, object>()
                                            {
                                                { new FieldPath("Role"), "Manager" }
                                            });
                }
            }
        }
    }
}
