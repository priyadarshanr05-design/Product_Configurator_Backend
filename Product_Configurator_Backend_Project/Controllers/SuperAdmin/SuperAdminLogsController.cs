using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Product_Configurator_Backend.Interfaces.SuperAdmin;
using Product_Configurator_Backend.Models.SuperAdmin;

namespace Product_Configurator_Backend.Controllers.SuperAdmin
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "SuperAdmin")]
    public class SuperAdminLogsController : ControllerBase
    {
        private readonly ISuperAdminLogService _logService;

        public SuperAdminLogsController(ISuperAdminLogService logService)
        {
            _logService = logService;
        }

        [HttpGet("list")]
        public async Task<IActionResult> GetLogs([FromQuery] string? category, [FromQuery] string? userEmail)
        {
            var logs = await _logService.GetLogsAsync(category, userEmail);
            return Ok(logs);
        }

        [HttpPost("add")]
        public async Task<IActionResult> AddLog([FromBody] LogCreateRequest request)
        {
            var result = await _logService.AddLogAsync(request);
            if (!result.Success)
                return BadRequest(new { message = result.Message });

            return Ok(new { message = "Log entry added successfully" });
        }

        [HttpDelete("clear")]
        public async Task<IActionResult> ClearAllLogs()
        {
            var result = await _logService.ClearLogsAsync();
            if (!result.Success)
                return BadRequest(new { message = result.Message });

            return Ok(new { message = "All logs cleared successfully" });
        }
    }
}
