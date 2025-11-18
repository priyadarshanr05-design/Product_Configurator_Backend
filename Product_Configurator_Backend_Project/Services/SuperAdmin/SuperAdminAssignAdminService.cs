using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Product_Configurator_Backend.Data;
using Product_Configurator_Backend.Interfaces.SuperAdmin;
using Product_Configurator_Backend.Models;
using Product_Configurator_Backend.Models.SuperAdmin;

namespace Product_Configurator_Backend.Services.SuperAdmin
{
    public class SuperAdminAssignAdminService : ISuperAdminAssignAdminService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;

        public SuperAdminAssignAdminService(UserManager<ApplicationUser> userManager, ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        public async Task<IEnumerable<AssignedAdminResponse>> GetAssignedAdminsAsync()
        {
            return await _context.AdminsByDomain
                .Select(a => new AssignedAdminResponse
                {
                    AdminId = a.UserId,
                    AdminEmail = a.AdminEmail,
                    DomainName = a.DomainName
                })
                .ToListAsync();
        }

        public async Task<AssignAdminResult> AssignAdminAsync(AssignAdminRequest request)
        {
            var user = await _userManager.FindByEmailAsync(request.AdminEmail);
            if (user == null)
                return new AssignAdminResult { Success = false, Message = "User not found." };

            var roles = await _userManager.GetRolesAsync(user);
            if (!roles.Contains("Admin"))
            {
                var addRole = await _userManager.AddToRoleAsync(user, "Admin");
                if (!addRole.Succeeded)
                    return new AssignAdminResult { Success = false, Message = "Failed to assign Admin role." };
            }

            var exists = await _context.AdminsByDomain
                .AnyAsync(x => x.UserId == user.Id && x.DomainName == request.DomainName);

            if (exists)
                return new AssignAdminResult { Success = false, Message = "Admin already assigned to this domain." };

            _context.AdminsByDomain.Add(new AdminsByDomain
            {
                UserId = user.Id,
                AdminEmail = user.Email,
                DomainName = request.DomainName
            });
            await _context.SaveChangesAsync();

            return new AssignAdminResult { Success = true, Message = "Admin assigned successfully." };
        }

        public async Task<AssignAdminResult> RemoveAdminAsync(string adminId)
        {
            var admin = await _context.AdminsByDomain.FirstOrDefaultAsync(x => x.UserId == adminId);
            if (admin == null)
                return new AssignAdminResult { Success = false, Message = "Admin not found." };

            _context.AdminsByDomain.Remove(admin);
            await _context.SaveChangesAsync();

            return new AssignAdminResult { Success = true, Message = "Admin removed successfully." };
        }
    }
}
