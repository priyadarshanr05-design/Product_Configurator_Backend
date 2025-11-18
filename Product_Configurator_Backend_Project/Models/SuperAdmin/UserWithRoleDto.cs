namespace Product_Configurator_Backend.Models.SuperAdmin
{
    public class UserWithRoleDto
    {
        public string Id { get; set; }
        public string Email { get; set; }
        public string FullName { get; set; }
        public string Role { get; set; }
        public string UserType { get; set; }
        public bool IsActive { get; set; }
    }
}
