using Microsoft.EntityFrameworkCore;
using Product_Configurator_Backend.Data;
using Product_Configurator_Backend.Interfaces.SuperAdmin;
using Product_Configurator_Backend.Models.SuperAdmin;

namespace Product_Configurator_Backend.Services.SuperAdmin
{
    public class SuperAdminLogService : ISuperAdminLogService
    {
        private readonly ApplicationDbContext _context;

        public SuperAdminLogService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<AuditLogResponse>> GetLogsAsync(string? category, string? userEmail)
        {
            var query = _context.AuditLogs.AsQueryable();

            if (!string.IsNullOrEmpty(category))
                query = query.Where(l => l.Category == category);

            if (!string.IsNullOrEmpty(userEmail))
                query = query.Where(l => l.UserEmail == userEmail);

            var logs = await query.OrderByDescending(l => l.CreatedAt).ToListAsync();

            return logs.Select(l => new AuditLogResponse
            {
                Id = l.Id,
                UserEmail = l.UserEmail,
                Action = l.Action,
                Category = l.Category,
                Details = l.Details,
                CreatedAt = l.CreatedAt
            }).ToList();
        }

        public async Task<OperationResult> AddLogAsync(LogCreateRequest request)
        {
            try
            {
                var log = new AuditLog
                {
                    UserEmail = request.UserEmail,
                    Action = request.Action,
                    Category = request.Category,
                    Details = request.Details
                };

                _context.AuditLogs.Add(log);
                await _context.SaveChangesAsync();

                return new OperationResult { Success = true, Message = "Log added successfully" };
            }
            catch (Exception ex)
            {
                return new OperationResult { Success = false, Message = ex.Message };
            }
        }

        public async Task<OperationResult> ClearLogsAsync()
        {
            try
            {
                _context.AuditLogs.RemoveRange(_context.AuditLogs);
                await _context.SaveChangesAsync();

                return new OperationResult { Success = true, Message = "Logs cleared successfully" };
            }
            catch (Exception ex)
            {
                return new OperationResult { Success = false, Message = ex.Message };
            }
        }
    }
}
