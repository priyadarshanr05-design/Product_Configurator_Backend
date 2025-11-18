namespace Product_Configurator_Backend.Models.SuperAdmin
{
    public class AssignAdminRequest
    {
        public string AdminEmail { get; set; }
        public string DomainName { get; set; } 
    }

    public class AssignedAdminResponse
    {
        public string AdminId { get; set; }
        public string AdminEmail { get; set; }
        public string DomainName { get; set; }
    }

    public class AssignAdminResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
    }
}
