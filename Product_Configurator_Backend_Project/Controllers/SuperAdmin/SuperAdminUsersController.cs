using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Product_Configurator_Backend.Models;
using Product_Configurator_Backend.Interfaces.SuperAdmin;
using Product_Configurator_Backend.Models.SuperAdmin;

namespace Product_Configurator_Backend.Controllers.SuperAdmin
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "SuperAdmin")]
    public class SuperAdminUsersController : ControllerBase
    {
        private readonly ISuperAdminUserService _superAdminUserService;

        public SuperAdminUsersController(ISuperAdminUserService superAdminUserService)
        {
            _superAdminUserService = superAdminUserService;
        }

        // GET: api/SuperAdminUsers
        [HttpGet("all-users")]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _superAdminUserService.GetAllUsersAsync();
            return Ok(users);
        }

        // POST: api/SuperAdminUsers/assign-role
        [HttpPost("assign-role")]
        public async Task<IActionResult> AssignRole([FromBody] AssignRoleRequest model)
        {
            var result = await _superAdminUserService.AssignRoleAsync(model.UserId, model.RoleName);
            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return Ok(new { message = "Role assigned successfully!" });
        }

        // PUT: api/SuperAdminUsers/toggle-active/{userId}
        [HttpPut("toggle-active/{userId}")]
        public async Task<IActionResult> ToggleActiveStatus(string userId)
        {
            var success = await _superAdminUserService.ToggleActiveStatusAsync(userId);
            if (!success)
                return NotFound(new { message = "User not found." });

            return Ok(new { message = "User status updated." });
        }

        // DELETE: api/SuperAdminUsers/delete/{userId}
        [HttpDelete("delete/{userId}")]
        public async Task<IActionResult> DeleteUser(string userId)
        {
            var success = await _superAdminUserService.DeleteUserAsync(userId);
            if (!success)
                return NotFound(new { message = "User not found or could not be deleted." });

            return Ok(new { message = "User deleted successfully." });
        }

    }
}
