using Microsoft.AspNetCore.Identity;
using Product_Configurator_Backend.Models.SuperAdmin;

namespace Product_Configurator_Backend.Interfaces.SuperAdmin
{
    public interface ISuperAdminUserService
    {
        Task<IEnumerable<UserWithRoleDto>> GetAllUsersAsync();
        Task<IdentityResult> AssignRoleAsync(string userId, string roleName);
        Task<bool> ToggleActiveStatusAsync(string userId);
        Task<bool> DeleteUserAsync(string userId);
    }
}
