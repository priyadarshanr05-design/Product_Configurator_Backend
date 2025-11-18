using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Product_Configurator_Backend.Models;

namespace Product_Configurator_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public class AdminController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AdminController(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        // 1. Fetch all users with their roles
        [HttpGet("users")]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _userManager.Users.ToListAsync();
            var result = new List<object>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                bool isActive = user.LockoutEnd == null || user.LockoutEnd <= DateTimeOffset.UtcNow;

                result.Add(new
                {
                    id = user.Id,
                    email = user.Email,
                    fullName = user.FullName,
                    userType = user.UserType,
                    roles = roles.ToArray(),
                    isActive
                });
            }

            return Ok(result);
        }

        // 2. Assign a role to a user (replaces existing roles)
        [HttpPost("assign-role")]
        public async Task<IActionResult> AssignRole([FromBody] RoleAssignmentRequest model)
        {
            if (model == null || string.IsNullOrWhiteSpace(model.Email) || string.IsNullOrWhiteSpace(model.Role))
                return BadRequest(new { message = "Invalid payload" });

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null) return NotFound(new { message = "User not found" });

            if (!await _roleManager.RoleExistsAsync(model.Role))
                return BadRequest(new { message = "Role does not exist" });

            var existingRoles = await _userManager.GetRolesAsync(user);
            if (existingRoles.Any())
            {
                var removeResult = await _userManager.RemoveFromRolesAsync(user, existingRoles);
                if (!removeResult.Succeeded)
                    return StatusCode(500, new { message = "Failed to remove existing roles" });
            }

            var addResult = await _userManager.AddToRoleAsync(user, model.Role);
            if (!addResult.Succeeded)
                return StatusCode(500, new { message = "Failed to assign role" });

            return Ok(new { message = $"User {model.Email} assigned to role {model.Role}" });
        }

        // 3. Remove role from a user (specific role)
        [HttpPost("remove-role")]
        public async Task<IActionResult> RemoveRole([FromBody] RoleAssignmentRequest model)
        {
            if (model == null || string.IsNullOrWhiteSpace(model.Email) || string.IsNullOrWhiteSpace(model.Role))
                return BadRequest(new { message = "Invalid payload" });

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null) return NotFound(new { message = "User not found" });

            var result = await _userManager.RemoveFromRoleAsync(user, model.Role);
            if (!result.Succeeded)
                return StatusCode(500, new { message = "Failed to remove role" });

            return Ok(new { message = $"Role {model.Role} removed from {model.Email}" });
        }

        // 4. Deactivate user (soft lock)
        [HttpPost("deactivate-user")]
        public async Task<IActionResult> DeactivateUser([FromBody] EmailRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Email))
                return BadRequest(new { message = "Invalid payload" });

            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user == null) return NotFound(new { message = "User not found" });

            user.LockoutEnd = DateTimeOffset.MaxValue;
            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded) return StatusCode(500, new { message = "Failed to deactivate user" });

            return Ok(new { message = $"User {request.Email} deactivated" });
        }

        // 5. Reactivate user (remove lock)
        [HttpPost("reactivate-user")]
        public async Task<IActionResult> ReactivateUser([FromBody] EmailRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Email))
                return BadRequest(new { message = "Invalid payload" });

            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user == null) return NotFound(new { message = "User not found" });

            user.LockoutEnd = null;
            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded) return StatusCode(500, new { message = "Failed to reactivate user" });

            return Ok(new { message = $"User {request.Email} reactivated" });
        }

        // 6. Check active/inactive user status
        [HttpGet("status/{email}")]
        public async Task<IActionResult> GetUserStatus(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return BadRequest(new { message = "Email required" });

            var user = await _userManager.FindByEmailAsync(email);
            if (user == null) return NotFound(new { message = "User not found" });

            bool isActive = user.LockoutEnd == null || user.LockoutEnd <= DateTimeOffset.UtcNow;
            return Ok(new { email = user.Email, isActive });
        }

        // Dashboard stats
        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboardStats()
        {
            var users = await _userManager.Users.ToListAsync();

            int totalUsers = users.Count;
            int activeUsers = users.Count(u => u.LockoutEnd == null || u.LockoutEnd <= DateTimeOffset.UtcNow);
            int inactiveUsers = users.Count(u => u.LockoutEnd != null && u.LockoutEnd > DateTimeOffset.UtcNow);

            var rolesCount = new Dictionary<string, int>();
            var roles = await _roleManager.Roles.ToListAsync();
            foreach (var role in roles)
            {
                int count = 0;
                foreach (var u in users)
                {
                    if (await _userManager.IsInRoleAsync(u, role.Name))
                        count++;
                }
                rolesCount[role.Name] = count;
            }

            return Ok(new
            {
                totalUsers,
                activeUsers,
                inactiveUsers,
                rolesCount
            });
        }
    }

    // Request Models
    public class RoleAssignmentRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }

    public class EmailRequest
    {
        public string Email { get; set; } = string.Empty;
    }
}
