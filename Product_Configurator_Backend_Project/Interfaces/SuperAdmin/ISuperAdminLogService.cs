using Product_Configurator_Backend.Models.SuperAdmin;

namespace Product_Configurator_Backend.Interfaces.SuperAdmin
{
    public interface ISuperAdminLogService
    {
        Task<List<AuditLogResponse>> GetLogsAsync(string? category, string? userEmail);
        Task<OperationResult> AddLogAsync(LogCreateRequest request);
        Task<OperationResult> ClearLogsAsync();
    }
}
