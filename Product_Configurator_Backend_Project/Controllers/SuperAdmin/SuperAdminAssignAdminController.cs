using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Product_Configurator_Backend.Interfaces.SuperAdmin;
using Product_Configurator_Backend.Models.SuperAdmin;
using System;
using System.Threading.Tasks;

namespace Product_Configurator_Backend.Controllers.SuperAdmin
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "SuperAdmin")]
    public class SuperAdminAssignAdminController : ControllerBase
    {
        private readonly ISuperAdminAssignAdminService _assignAdminService;
        private readonly ISuperAdminLogService _logService;

        public SuperAdminAssignAdminController(
            ISuperAdminAssignAdminService assignAdminService,
            ISuperAdminLogService logService)
        {
            _assignAdminService = assignAdminService;
            _logService = logService;
        }

        [HttpGet("get-assigned-admins")]
        public async Task<IActionResult> GetAssignedAdmins()
        {
            var result = await _assignAdminService.GetAssignedAdminsAsync();

            // ✅ Log retrieval
            /*await _logService.AddLogAsync(new LogCreateRequest
            {
                UserEmail = User.Identity?.Name ?? "Unknown",
                Action = "View Assigned Admins",
                Details = "Fetched the list of all assigned admins.",
                Category = "AdminAssignment"
            });*/

            return Ok(result);
        }

        [HttpPost("assign-admin")]
        public async Task<IActionResult> AssignAdmin([FromBody] AssignAdminRequest request)
        {
            var result = await _assignAdminService.AssignAdminAsync(request);
            var userEmail = User.Identity?.Name ?? "Unknown";

            if (!result.Success)
            {
                // ❌ Log failure
                await _logService.AddLogAsync(new LogCreateRequest
                {
                    UserEmail = userEmail,
                    Action = "Assign Admin Failed",
                    Details = $"Failed to assign '{request.AdminEmail}' to domain '{request.DomainName}'. Reason: {result.Message}",
                    Category = "AdminAssignment"
                });

                return BadRequest(new { message = result.Message });
            }

            // ✅ Log success
            await _logService.AddLogAsync(new LogCreateRequest
            {
                UserEmail = userEmail,
                Action = "Assign Admin",
                Details = $"Assigned admin '{request.AdminEmail}' to domain '{request.DomainName}'.",
                Category = "AdminAssignment"
            });

            return Ok(new { message = "Admin assigned successfully." });
        }

        [HttpDelete("remove-admin/{adminId}")]
        public async Task<IActionResult> RemoveAdmin(string adminId)
        {
            var result = await _assignAdminService.RemoveAdminAsync(adminId);
            var userEmail = User.Identity?.Name ?? "Unknown";

            if (!result.Success)
            {
                // ❌ Log failure
                await _logService.AddLogAsync(new LogCreateRequest
                {
                    UserEmail = userEmail,
                    Action = "Remove Admin Failed",
                    Details = $"Failed to remove admin ID '{adminId}'. Reason: {result.Message}",
                    Category = "AdminAssignment"
                });

                return BadRequest(new { message = result.Message });
            }

            // ✅ Log success
            await _logService.AddLogAsync(new LogCreateRequest
            {
                UserEmail = userEmail,
                Action = "Remove Admin",
                Details = $"Removed admin with ID '{adminId}'.",
                Category = "AdminAssignment"
            });

            return Ok(new { message = "Admin removed successfully." });
        }
    }
}
