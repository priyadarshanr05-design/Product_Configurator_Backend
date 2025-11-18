using Product_Configurator_Backend.Data;
using Product_Configurator_Backend.Models;

namespace Product_Configurator_Backend.Services
{
    public class LoginAuditService : ILoginAuditService
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public LoginAuditService(ApplicationDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task LogLoginAsync(ApplicationUser? user, bool success, string? reason = null)
        {
            var httpContext = _httpContextAccessor.HttpContext;

            var audit = new UserLoginAudit
            {
                UserId = user?.Id,
                UserName = user?.UserName,
                Email = user?.Email,
                IpAddress = httpContext?.Connection?.RemoteIpAddress?.ToString(),
                UserAgent = httpContext?.Request?.Headers["User-Agent"].ToString(),
                LoginTimeUtc = DateTime.UtcNow,
                IsSuccessful = success,
                FailureReason = reason
            };

            _context.LoginAudits.Add(audit);
            await _context.SaveChangesAsync();
        }
    }
}
