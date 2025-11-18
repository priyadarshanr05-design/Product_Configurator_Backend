namespace Product_Configurator_Backend.Models.SuperAdmin
{
    public class AssignRoleRequest
    {
        public string UserId { get; set; }   // The ID of the user
        public string RoleName { get; set; } // The role to assign (e.g., "Admin", "App-User")
    }
}
