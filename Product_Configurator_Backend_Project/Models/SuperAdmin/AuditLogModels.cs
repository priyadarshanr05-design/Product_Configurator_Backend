namespace Product_Configurator_Backend.Models.SuperAdmin
{
    public class AuditLog
    {
        public int Id { get; set; }
        public string UserEmail { get; set; }
        public string Action { get; set; }
        public string Category { get; set; }  // e.g. "User", "Domain", "Settings"
        public string Details { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    public class LogCreateRequest
    {
        public string UserEmail { get; set; }
        public string Action { get; set; }
        public string Category { get; set; }
        public string Details { get; set; }
    }

    public class AuditLogResponse
    {
        public int Id { get; set; }
        public string UserEmail { get; set; }
        public string Action { get; set; }
        public string Category { get; set; }
        public string Details { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class SuperAdminOperationResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
    }

    public class OperationResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
    }
}
